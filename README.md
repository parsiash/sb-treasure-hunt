# Treasure Hunt Mini-Game

My solution to Superbloom's Unity take-home assignment.

## Build and run

- **Unity version:** 6000.7.1f1
- **Third-party packages:** [UniTask](https://github.com/Cysharp/UniTask) 2.5.11

**In the Editor**
1. Open the project in Unity.
2. Open `Assets/Scenes/Main.unity`.
3. Set the Game view to a portrait size, such as 1080×1920, and press Play.

**Android build** (needs the Android Build Support module)
1. Open **File > Build Profiles** and switch to the `Android` profile.
2. Press **Build**.

**Tests:** open **Window > General > Test Runner** and run the EditMode tests.

**Configuration:** the game's values are in two assets, and need no code changes:

| Asset | Values |
|---|---|
| `Assets/Game/TreasureHunt/Resources/Configs/TreasureHuntConfig` | Chests per round (N), attempts (M), opening duration (T), possible rewards |
| `Assets/Game/Economy/Resources/Configs/ResourceCatalog` | The resources in the game: Coins and Gems |

## Architecture

The main principle was to give the architecture a shape that can be extended and scaled, without implementing all the complex machinery of a live game. The focus was on separation of concerns and clear boundaries: each part has one responsibility, so it can grow or be replaced later without affecting the others much.

The game uses a variation of MVC, where the rules are in a separate system instead of in the model. The parts are grouped into two layers:

**Logic:** in its own assemblies, which don't reference Unity. This has several upsides: the logic can be tested independently, without a scene or any views, the presentation can change without affecting the rules, and the same code could later be moved to a C# backend, for example to validate the rounds and rewards.
- **Model:** only holds the state.
- **System:** contains the logic and rules, and is the only one that changes the model.

**Presentation:** in the `Game` assembly, which uses the logic.
- **View:** displays the game and raises interaction events. It doesn't know about the logic.
- **Controller:** coordinates between the logic and the view, and handles the interactions and async flow.

The code is also split by feature, even though the project is small. Each feature has its own folder with its code, tests, configs and prefabs:
- **Treasure Hunt:** the minigame itself.
- **Rewards:** the reward types, and how each one is given to the player.
- **Economy:** the resources, such as Coins and Gems, and the player's wallet.

`App` is the entry point and the composition root of the game. It loads the configs, then creates the systems, controllers and views and connects them.

```mermaid
graph TD
    App[App<br/>initialization and composition root]

    subgraph Presentation[Presentation: Game assembly]
        TH[TreasureHunt<br/>controller · views]
        EC[Economy<br/>wallet HUD]
    end

    subgraph Logic[Logic: one assembly per feature, no Unity references]
        THL[TreasureHunt<br/>logic]
        RWL[Rewards<br/>reward types · reward table]
        ECL[Economy<br/>wallet · resource catalog]
    end

    App --> TH & EC
    TH --> THL & RWL
    EC --> ECL
    THL --> RWL
    RWL --> ECL
```

### Dependencies

The project uses constructor injection. The systems and controllers receive their dependencies through their constructors, and `App`, as the composition root, is the only place that creates and connects them. There are no singletons, service locators or `FindObjectOfType` calls. Shared services, such as config loading, time and logging, are behind the `IConfigService`, `ITime` and `ILogger` interfaces, so they can be replaced without changing the classes that use them.

This makes the code ready for a DI framework such as VContainer or Zenject. The composition root would stay, but instead of creating the objects manually, it would register the classes in a container that creates and connects them. In VContainer, for example, a `LifetimeScope` would take over this role from `App`. The systems and controllers wouldn't need to change, because the container can use their existing constructors.

### Treasure Hunt architecture

```mermaid
graph LR
    View["<b>View</b><br/>TreasureHuntMinigameView"]
    Controller["<b>Controller</b><br/>TreasureHuntController"]
    subgraph Logic
        direction TB
        System["<b>System</b><br/>TreasureHuntSystem"]
        Model["<b>Model</b><br/>TreasureHuntModel"]
        System -->|changes| Model
    end

    View -->|events| Controller
    Controller -->|updates| View
    Controller -->|calls| Logic
    Logic -->|state| Controller

    style Controller fill:#3b5bdb,stroke:#3b5bdb,color:#fff
```

Each chest has its own `ChestModel` inside `TreasureHuntModel`. The controller only knows the view through the `ITreasureHuntView` interface, so the tests can use a fake view. When the round is won, the controller gives the reward through `RewardSystem`.

**Cancellation:** each chest opening has its own `CancellationTokenSource`. When the player selects another chest, the controller cancels the current opening, and the system closes that chest without using an attempt. The system also refuses to complete an opening before its time has passed, so the rules don't depend only on the async code.

### Core systems and services

- **Configs:** `IConfigService` loads a config by its type, asynchronously and with cancellation support. Each config is edited as a ScriptableObject, but the game only uses the plain C# class created from it, so the logic doesn't depend on Unity or on where the config comes from. Each config also checks its own values, so the game never runs with an invalid one.
- **Economy:** `ResourceCatalog` defines the resources in the game, and `WalletSystem` is the only one that changes the player's wallet. It raises an event on each change, which the wallet HUD uses to update its counters.
- **Rewards:** `RewardTable` picks a random reward for each round, and `RewardSystem` gives it to the player. Any feature can give a reward without knowing where it goes.
- **Time and logging:** `ITime` provides the current time, so the tests can control it and it could later come from a server. `ILogger` keeps the logging in one place.

[Docs/TECH_PLAN.md](Docs/TECH_PLAN.md) describes the architecture in more detail.

## Key decisions and trade-offs

Many of these decisions were made to keep the scope sensible for the assignment and its time frame. Where I chose a simpler solution, I also mention its limits and what I would do in a larger game.

- **Configs load from Unity's `Resources` folders.** I'm aware that this isn't the preferred way in a production game, and it's only a placeholder here. `IConfigService` is a simple proxy that hides it, so a real config system, such as one that loads from a server, can be added behind it later without changing the game code.
- **`App` references the prefabs and icons directly.** This is simple and works for a game with one scene and a few prefabs, but I know it doesn't scale. Every new feature would add more references to `App`, and all of them would be loaded with the scene. To solve this, I would add an asset service, for example based on Addressables, that loads the assets asynchronously when a feature needs them and releases them afterwards. `App` would then not reference any of them directly.
- **There is no persistence between sessions.** The assignment asks for rewards to persist across rounds, and my understanding was that keeping them between sessions isn't a requirement. So the wallet is kept only while the game is running. Saving it would be easy to add, because the state is in plain C# models that only hold data.
- **Treasure Hunt doesn't have its own entry point.** `App` loads, initializes and disposes it. This is enough while it is the only thing in the game. As the game scales, it should be possible to open and close it at any time, without `App` knowing its details. To solve this, I would move its loading, initialization and cleanup into a separate entry point.
- **`App` creates and connects all the objects manually.** This is simple, and the whole setup can be read in one place. The shortcoming is that `App` has to create everything in the right order and dispose it, which becomes hard to maintain as the game grows. At that point, I would move to VContainer or Zenject, and the code is [ready for it](#dependencies).
- **Invalid configs stop the game from starting.** Each config checks its own values when created. If loading fails, the player sees an error with a Restart button, and the details are logged.
- **The controller updates the opening progress.** It checks the time each frame, so the progress bar always matches the actual opening, and one cancellation stops both. For a more complex animation and visual flow, I would let the chest view animate itself and keep only the timing in the controller.
- **Resource ids are strings.** A new resource needs no code, but the compiler can't catch a typo. A reward that uses an unknown id is caught while loading instead.
- **The UI doesn't handle the safe area.** On phones with a notch or a camera cutout, the resource counters at the top could be partly covered. I left it out because visual polish isn't the focus of the assignment. To solve this, I would add a small component that fits the UI root to `Screen.safeArea`.
- **Tests cover the rules and the async edge cases.** The controller is tested with a fake view and clock. The views and the load screen have no automated tests.

### Adding a reward

- **A new resource,** such as Keys: add it to `ResourceCatalog` and to the rewards in `TreasureHuntConfig`. An icon in `ResourceIcons` is optional. No code changes.
- **A new kind of reward,** such as a skin: add a class that implements `IReward`, handle it in `RewardSystem`, and extend the reward table so it can be rolled. The minigame doesn't change.

## What I would do next

- **Asset service:** load prefabs and icons through a service, for example with Addressables, to replace the direct references in `App`.
- **Treasure Hunt entry point:** move its loading, initialization and cleanup from `App` into its own class.
- **Dependency injection:** use VContainer instead of the manual setup in `App`, with a separate scope for each feature.
- **Config system:** add a full process behind `IConfigService` for creating, editing, validating, building and deploying configs, including loading them from a server.
- **Model persistence:** add a general way to save and load the models between sessions, starting with the wallet.
- **Command-driven gameplay:** turn the player's actions, such as starting a round or opening a chest, into commands that the logic executes. They could then be recorded, replayed, or sent to a server and validated there.

## How I used AI tools

I used Claude Code, connected to the Unity Editor through the Unity CLI. This let it edit scenes and prefabs, compile, run the tests and try the game in Play Mode.

**How I worked with it:** I directed it step by step. We started with a design phase, where we went through the architecture and the implementation plan before writing any game code. The result was [the tech plan](Docs/TECH_PLAN.md), which was the guide for the rest of the project and was updated whenever a decision changed. I kept the working rules in [AGENTS.md](AGENTS.md), such as the architecture rules, code conventions, testing guidelines and Git workflow, so the AI followed the same rules in every session.

**What the AI wrote:** most of the code, tests, prefabs and documentation, based on my directions and feedback.

**What I checked or changed:** I made the design decisions and reviewed everything line by line. The work was split into small steps, such as the logic, the views, the controller, the economy and the config loading, and most of it went through pull requests. I reviewed each step before moving to the next one, and most of them took a lot of back and forth until I was happy with the result. Most of this feedback was given directly in the Claude Code sessions, so the pull request comments only show a small part of it.

**What it got wrong:** the biggest problem was that it often wrote much more than the project needed. For example, it added defensive argument validation, exceptions that weren't necessary, separate result types for the logic operations, and tests that repeated each other or didn't check anything meaningful. It did this even though [AGENTS.md](AGENTS.md) asked for focused tests from the start. Each of these can look reasonable on its own, but together they make a small project hard to read and maintain. So a big part of my reviews was trimming the code and the tests down to what was meaningful.

The structure of the model was also wrong at first. Almost all the state was kept directly in `TreasureHuntModel`, even the state of each chest and the start time of the opening. I had it changed so each chest has its own `ChestModel`, which is clearer and easier to extend.

Some other things I had corrected:
- The minigame added rewards directly to the wallet. Now it uses `RewardSystem`, so it doesn't depend on where a reward goes.
- The same model was reused and reset for every round, so any value missed in the reset would carry over to the next one. Now each round creates a new model through its constructor.
- While loading, every `OperationCanceledException` was ignored, even if it came from a failure such as a timeout. Now only a real cancellation is ignored, and any other failure shows the error popup.
