# Treasure Hunt Mini-Game: Architecture & Implementation Plan

Unity 6 · UniTask · manual constructor injection

> **Status: initial plan, expected to evolve.** It sets the principles, architecture and order of work that guide the implementation. It is not a fixed spec: details can change as we build. When a change affects the architecture or the plan, update this document in the same change.

This document covers the high-level shape of the project: principles, modules and how they depend on each other, plus the order of work. Class names and details are indicative and will change during implementation.

---

## 1. Principles

1. **Clear boundaries, minimal machinery.** Get the boundaries, dependency direction and state ownership right, and build only what this game needs today. Anything else goes to Further Work (§6).
2. **Pure logic, Unity at the edges.** Game rules and state live in plain C# assemblies with `noEngineReferences: true`. Unity is only used for presentation, config authoring and bootstrapping.
3. **State changes in one place.** Models are plain data. Only their *System* (logic) changes them. Everyone else reads them or asks the owning system to change them.
4. **Dependencies flow one way and are passed in.** Constructor injection everywhere, with no singletons, static service locators or `FindObjectOfType`. `App` is the only composition root.
5. **The controller cleans up after itself.** It is `IDisposable`, and disposing it cancels all its async work.
6. **Explicit async and cancellation.** Every async operation takes a `CancellationToken` tied to the lifetime of its owner. Cancelling is a normal outcome, not an error.

---

## 2. High-Level Architecture

### 2.1 Layers (MVC-ish)

| Layer | Responsibility | Unity? |
|---|---|---|
| **Model (State)** | Plain data: wallet amounts, round/chest state | No |
| **Logic (Systems)** | Deterministic, synchronous rules that change the models and return explicit results | No |
| **Controller** | Coordinates logic and view: handles input, owns async flows (timers, cancellation), decides what the view shows | Yes (UniTask) |
| **View** | Passive presentation (MonoBehaviours): shows data, raises input events, contains no rules | Yes |

Controllers are where the client's actual behavior lives. Views know nothing about logic. Logic knows nothing about Unity or async, and never reads the time itself: the current time is passed in as a value.

### 2.2 Modules & Dependencies

Each feature's logic has its own assembly without engine references, `Game.<Feature>.Logic`. `Game` holds the whole Unity side, and `Tests.EditMode` the tests. Code is grouped by feature: `TreasureHunt`, `Rewards` and `Economy` each have their own namespace and folder, and a small `Core` holds the shared services and types, such as `IConfigService`, `ILogger` and `IRandom` (left out of the diagram, since any module can use it).

```mermaid
graph TD
    App[App<br/>composition root]

    subgraph Game
        TH[TreasureHunt<br/>controller · views · config asset]
        EC[Economy<br/>wallet HUD · catalog asset]
    end

    subgraph Logic[Logic: one assembly per feature]
        THL[TreasureHunt<br/>round rules · config]
        RWL[Rewards<br/>reward types · reward table · granting]
        ECL[Economy<br/>wallet · resource catalog]
    end

    App --> TH & EC
    TH --> THL & RWL
    EC --> ECL
    THL --> RWL
    RWL --> ECL
```

Rules:
- The logic assemblies never reference `Game`. The compiler enforces this.
- Features depend one way: `TreasureHunt` → `Rewards` → `Economy`. The minigame gives rewards without knowing about the wallet. `Core` references no feature, and nothing references `App`. For logic, the compiler enforces this too, since each assembly references only the features it needs. It also keeps `internal` setters inside their feature, so only `Economy` can change the wallet. Inside `Game` it holds by convention: the Unity side is thin, so splitting it isn't worth it yet.

### 2.3 Core Services

| Service | Purpose | Implementation |
|---|---|---|
| `IConfigService` | Loads a config by type: `UniTask<T> LoadAsync<T>(CancellationToken)` | `ResourcesConfigService`, which loads `Configs/{typeof(T).Name}` from Unity's `Resources` folders |
| `ILogger` | Debug, info, warning and error messages, through extensions such as `logger.Error(...)` | `UnityLogger`, a thin wrapper over `Debug.Log`. Nothing else calls `Debug.Log` directly |
| `ITime` | Current UTC time for controllers, as a `DateTime` | `SystemTime`, which reads the device clock (`DateTime.UtcNow`). Nothing else reads it directly, so another source, such as server time, only needs a new implementation |

- **Configs are pure data.** `TreasureHuntConfig` (N, M, T and the reward table) and `ResourceCatalog` are plain C# classes in the logic assemblies. Each has a ScriptableObject that only wraps it for authoring: it has the Inspector fields and their validation attributes, and maps them to the plain class.
- **Each feature owns its config assets.** They sit in the feature's own `Resources/Configs/` folder, each named after its config class. No central object references them, and the service knows no feature types: the config ScriptableObjects only share a small base type in `Core`, `ConfigAsset<T>`, which creates the plain class.
- **Config class names must be unique across features,** because Unity merges all `Resources` folders into one path space. A missing or misnamed file counts as a failed load (§2.7).
- **A failed load throws.** `LoadAsync` never returns null: it throws a `ConfigLoadException` that names the config, its path and the reason. Only `App` catches it. Cancelling is not a failure, and stays silent.
- **Server-driven config later** means a second `IConfigService` implementation that returns the same plain classes. Nothing else changes.
- **The logic can't use these services.** They live in the `Game` assembly, which the logic assemblies don't reference. The logic takes config and `now` as values and returns explicit results. Controllers and `App` do the logging.

### 2.4 Economy and Rewards

- **Resource catalog:** the list of resources in the game, each with an id and a display name. For now: Coins and Gems. The wallet and the HUD both read it.
- **Wallet:** `WalletModel` is a `Dictionary<string, long>` of resource id → amount. It starts with every catalog entry at 0, so the HUD shows both counters before any reward. `WalletSystem` is the only thing that changes it, and raises `Changed` with the resource id when it does. `Add` rejects unknown resources and amounts that aren't positive.
- **Wallet HUD:** `WalletHudController` builds one counter per catalog entry and updates only the changed one on `Changed`.
- **Resource icons:** `ResourceIcons` is a ScriptableObject that maps resource ids to sprites. `App` references it and passes it to `WalletHudController`, so no prefab depends on a shared asset. It is separate from the catalog, which is plain data without Unity types and may come from a server. A resource without an icon shows only its text.
- **Rewards:** `IReward` is anything the player can be given. The only type for now is `ResourceReward`, which holds a `Resource` (id + amount). `RewardSystem.Grant(reward)` gives it to the player, and is the only place that knows where each type ends up. It has no state of its own.
- **Reward table:** a `Rewards` type, used by `TreasureHuntConfig`. Each entry has a resource id and a min and max amount. A roll picks an entry with equal probability, then an amount in its range, and returns an `IReward`.

**To add a new resource as a reward:** add one entry to the catalog and one to the reward table. No code changes.

**To add another kind of reward,** such as an item: add an `IReward` type, a case in `RewardSystem.Grant`, and a way to put it in the reward table. The minigame doesn't change.

### 2.5 Treasure Hunt Minigame

**Logic (pure, deterministic, sync)**
- State: the round phase (Playing / Won / Lost), one `ChestModel` per chest, the index of the chest being opened (if any), attempts left, the round's reward and the round seed. `StartRound` creates a new model for each round, and the system exposes the current one as `Model`, which is null before the first round.
- `ChestModel` holds everything about one chest: its state (Closed / Opening / Opened), whether it has a reward, and its opening's start time (`DateTime`) and duration (`TimeSpan`). It knows nothing about other chests; opening only one at a time is the system's rule.
- System operations: `StartRound(seed)`, `BeginOpening(chest, now)`, `CompleteOpening(chest, now)`, with `now` as a UTC `DateTime`. Each one validates its preconditions and returns a `LogicOperationResult` (success or failure, with an optional error message). A failure changes nothing, and the outcome of a success is read from the model. Checks that change nothing, such as `CanBeginOpening`, return a plain `bool`. The system enforces every rule: only one chest opening at a time, and only a completed opening counts as success or failure.
- Every completed opening uses an attempt, including the winning one. The round is lost when the attempts run out without finding the winning chest.
- **The logic owns cancellation.** If another chest is opening, `BeginOpening` returns it to Closed itself and uses no attempt. The brief's most important rule is therefore covered by logic tests.
- **The logic owns the opening duration.** `CompleteOpening(chest, now)` refuses to complete before the chest's `OpeningEndsAt` (start + T). The rule holds no matter who calls it or when, and it can be tested with plain timestamps.
- At round start, an `IRandom` seeded per round picks the winning chest and rolls the reward, so rounds are reproducible and tests are deterministic.

**Controller (async coordination)**
- Turns view input into logic calls, and updates only the parts of the view that each one changed: starting an opening touches the new chest and the one it cancelled, and completing it touches that chest, the attempts and, if the round ended, the status and Start button. There is no full refresh, so views can animate their own state changes without being reset.
- Only schedules the completion call, using one `CancellationTokenSource` per opening. When the player selects another chest that can be opened, the controller cancels its current token first, then calls `BeginOpening` for the new chest. A cancelled wait never reaches `CompleteOpening`.
- **One clock for everything.** Points in time are always a UTC `DateTime` and durations a `TimeSpan`. Both `now` and the wait use `ITime`. The wait checks that clock each frame (`UniTask.Yield`), moving the progress bar, until the chest's `OpeningEndsAt`. It then calls `CompleteOpening(chest, now)`. `UniTask.Delay` is not used, since it runs on its own timer.
- On a win it calls `RewardSystem.Grant(reward)` once, and logs an error if that fails.
- `Dispose` cancels any pending opening and unsubscribes from view events. The opening is the controller's only async work, so it needs no separate lifetime token.

**View**
- `ITreasureHuntView`: all the controller knows about the screen. It is one flat interface that addresses chests by index, so the controller doesn't depend on how the screen is built, and its tests need only one fake. What to show is an enum the view owns: `TreasureHuntViewStatus` (Ready, Playing, Won, Lost) for the screen and `ChestViewStatus` (Closed, Opening, OpenedEmpty, OpenedWithReward) for a chest. The controller translates the logic's state into them, so the view uses no logic types.
- `TreasureHuntMinigameView`: implements it, passing chest calls on to the `RoundView`. It holds the Start button, the status text (ready, round state, win/loss) and the `RoundView`. It starts with Start hidden; the controller decides when to show it. The texts are set on the prefab. It has no canvas of its own, so the scene provides one.
- `RoundView`: everything that belongs to one round, meaning the chests and the attempts counter ("2 / 3"). `ShowRound(chestCount)` fills it with new, closed `ChestView`s, and `ChestClicked` reports the clicked chest's index. The chests sit in a grid of three columns. They keep a fixed size, so up to 15 fit on screen, and with more the grid scrolls. Each round starts at the top.
- `ChestView`: `ShowStatus(status)`, `SetOpeningProgress(progress)` and a `Clicked` event, nothing more. It is given its index when created and reports it on a click, so the index never depends on its place in a list. It uses no logic types, and its look for each status (colour, icon and label) is set on the prefab. An opening chest keeps the closed icon.
- Built with uGUI and TextMeshPro, in portrait at a 1080×1920 reference size, following the brief's wireframe. The canvas scaler uses Expand, so everything also fits in a landscape window. The top strip is left free for the wallet HUD. Simple placeholder icons on coloured tiles stand in for art.
- **Opening progress bar.** An opening chest shows a bar, drawn with a filled `Image`. The view only draws the progress it is given, from 0 to 1. The controller works it out each frame from the same clock as the wait, so the bar can't drift from the real opening time.

```mermaid
stateDiagram-v2
    [*] --> Closed
    Closed --> Opening: BeginOpening
    Opening --> Closed: BeginOpening on another chest (no attempt used)
    Opening --> Opened: CompleteOpening(now ≥ start + T), attempt used. With a reward → reward added, round Won
    Opened --> [*]
```

### 2.6 Composition

- `App` (a MonoBehaviour in the only scene) is the single entry point. It wires everything by hand in `Awake`/`Start` and disposes the controllers in `OnDestroy`.
- **Startup order:** `App` creates the core services, loads both configs in a single async step while the `LoadScreen` shows, then builds the systems, the wallet HUD and the minigame. The `LoadScreen` hides once everything is built. If any step fails, it shows an error instead (§2.7).
- Pure C# objects receive their dependencies through constructors. MonoBehaviour views receive nothing. Controllers are given their views.

### 2.7 Edge-Case Policy

- **Rewards persist across rounds within a session.** This is how I read the brief's "persist across rounds". Nothing is saved to disk, and the README says so.
- **Input guards:** clicks are ignored on the chest that is already opening, on opened chests and after the round has ended. The controller checks this before it cancels anything, so an ignored click never interrupts the current opening. Start is only offered when no round is active and the config is valid.
- **Config validation:** each config class checks its own values in its constructor and throws if they are invalid, so an invalid config object can't exist, wherever it comes from. `TreasureHuntConfig` needs at least 1 chest, at least 1 attempt and a duration that isn't negative. `RewardTable` can't be empty, every entry has 0 < min ≤ max, and `ResourceCatalog` has no duplicate ids. The one rule that spans both configs, that every reward's resource is in the catalog, is `RewardTable.EnsureResourcesExist`, which `App` calls after loading. `[Min]` attributes on the ScriptableObject only help while editing. M ≥ N is valid and simply means a guaranteed win.
- **Exceptions are only for failed loads.** Gameplay operations, where failing is normal, return a `LogicOperationResult`.
- **A failed load is visible:** the whole load runs in one `try`, so any exception during it, from a broken config to a bug while building the game, ends the same way. `App` removes whatever was already built, the `LoadScreen` replaces its loading text with the `LoadErrorPopup`, and the full exception goes to `ILogger`. The popup's Restart button runs the whole load again from the beginning. The `LoadScreen` belongs to `App`, so the minigame only appears once everything has loaded.

---

## 3. Folder & Assembly Layout

Everything except the scene lives under `Assets/Game/`, grouped by feature. Each feature keeps its code, tests, configs and prefabs together.

```
Assets/
├── Scenes/                      the only scene (Main.unity)
└── Game/                        Game.asmdef: all Unity-side code below
    ├── App/
    │   ├── Scripts/             composition root (App.cs), load screen and its error popup
    │   └── Prefabs/             load screen prefab
    ├── Core/
    │   ├── Logic/               Game.Core.Logic.asmdef: IRandom
    │   ├── Scripts/             config service, config asset base type, ILogger, ITime
    │   └── Tests/               Tests.EditMode.asmdef
    ├── TreasureHunt/
    │   ├── Logic/               Game.TreasureHunt.Logic.asmdef: round state, system, config
    │   ├── Scripts/             controller, views, config ScriptableObject
    │   ├── Resources/Configs/   TreasureHuntConfig.asset
    │   ├── Prefabs/             minigame, round and chest prefabs
    │   ├── Sprites/             chest icons, and a plain sprite for the progress bar
    │   └── Tests/               → Tests.EditMode: round rules, and the controller with a fake view and clock
    ├── Rewards/
    │   ├── Logic/               Game.Rewards.Logic.asmdef: reward types, reward table, reward system
    │   └── Tests/               → Tests.EditMode: rolling and granting
    └── Economy/
        ├── Logic/               Game.Economy.Logic.asmdef: resource, catalog, wallet
        ├── Scripts/             wallet HUD, catalog and icons ScriptableObjects
        ├── Resources/Configs/   ResourceCatalog.asset
        ├── Prefabs/             HUD and resource counter prefabs
        ├── Sprites/             resource icons, ResourceIcons.asset
        └── Tests/               → Tests.EditMode: wallet rules
```

- **One logic assembly per feature,** in its `Logic/` folder and without engine references.
- **One test assembly.** `Tests.EditMode.asmdef` sits in `Core/Tests`. The other `Tests/` folders join it through an Assembly Definition Reference (`.asmref`), marked `→` above.
- **Everything else belongs to `Game`.** It needs its own assembly, because an assembly definition such as `Tests.EditMode` can't reference Unity's default `Assembly-CSharp`.
- **`App` sits on top.** It has its own folder and namespace, and is part of the `Game` assembly. It references the features to wire them together, and nothing references it.

---

## 4. Implementation Plan

A playable round comes right after the logic, so UI problems show up early. Each step builds on the previous one and leaves the project compiling.

1. **Setup**
   Unity project (6000.7.1f1), UniTask (through UPM, pinned to a release tag), the feature folders and assemblies from §3, `.gitignore`, `AGENTS.md` (architecture and dependency rules, conventions).

2. **Logic and EditMode tests**
   Round and chest state, the system's operations and seeded randomness. Tests cover every chest rule in §2.5, including cancellation and refusing to complete early.

3. **Controller and views: first playable**
   Views, controller with cancellable openings, input guards, `App` wiring, `ILogger` and `IConfigService`. N, M and T come from the config asset through the config service, and a failed load shows an error popup with a Restart button. All chest and round states are on screen and clearly distinguishable.

4. **Catalog, reward table, wallet and HUD**
   The reward is rolled at round start and granted through `RewardSystem` on a win. The startup check for the reward table goes in here and uses the same error popup. After this step, all the gameplay the brief asks for is done.

5. **Edge-case pass by hand**
   Rapid clicks, switching chests mid-opening, clicking an opened chest mid-opening, leaving play mode mid-opening, M ≥ N, T = 0, a missing config file, and a broken reward table (empty, min above max, unknown resource id).

6. **README**
   Architecture overview, decisions and trade-offs (including the reading of "persist"), build and run instructions, AI usage, and further work.

---

## 5. Scope Cuts

The one optional piece, controller tests, is done, but only for the async edge cases: switching chests, ignored clicks, giving the reward once and disposing mid-opening.

**Never cut:**
- the chest rules and cancellation, with their tests
- config-driven N/M/T
- reward types that are easy to add
- every game state on screen
- the README

---

## 6. Further Work

- **Persistence:** save the wallet to disk (`ISerializer`/`IStorage`), with idempotent grants.
- **Remote config:** a second `IConfigService` that fetches from a server.
- **Asset loading:** Addressables behind an asset service, for the view prefabs and icons that `App` references directly today.
- **Lifetimes:** a loader and scope for loading and unloading the minigame at runtime.
- **DI framework:** VContainer scopes replacing the manual wiring in `App`.
- **Reward weights:** a weight per reward table entry, for uneven odds.
- **Non-resource rewards:** items and similar, as new `IReward` types, with reward table entries that can describe them. If `RewardSystem.Grant` grows too big, split it into a granter per type.
- **More tests:** a PlayMode test for the load flow (failure and Restart).
- **Presentation:** richer visuals and HUD flows, such as fly-to animations.
- **Command-based simulation:** turn the logic's operations into commands for replay or server validation.
