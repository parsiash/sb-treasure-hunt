# Project Guide

A small Unity 6 (6000.7.1f1) game project, organized by feature.

[Docs/TECH_PLAN.md](Docs/TECH_PLAN.md) holds the architecture and implementation plan. Read the relevant section before starting a feature. It guides the work but is not a fixed spec: if a better approach means departing from it, say so and update it in the same change.

## Architecture rules

- **Pure logic, Unity at the edges.** Rules and state live in the logic assemblies, `Game.<Feature>.Logic` (`noEngineReferences: true`): synchronous, deterministic, no async, no logging, no clock. Time and config are passed in as values.
- **One-way dependencies.** `Game` → the logic assemblies, never back. Features depend `TreasureHunt` → `Rewards` → `Economy`, never in a cycle: the compiler enforces it for logic, and it is a convention in `Game`. A logic assembly references only the features it needs, `Core` references no feature, and nothing references `App`.
- **One owner per state.** Models are plain data, and only their System changes them.
- **Controllers coordinate, views present.** Controllers own input handling and async flows. Views show data and raise events, and contain no rules.
- **Manual constructor injection.** `App` is the only composition root. No singletons, service locators or `FindObjectOfType`.
- **Explicit async.** Use UniTask. Every async operation takes a `CancellationToken` tied to its owner's lifetime, and cancellation is a normal outcome, not an error. Controllers are `IDisposable` and cancel their work on dispose.

## Conventions

- **Folders are grouped by feature** under `Assets/Game/<Feature>/`, with matching namespaces. Each feature keeps its own code, tests, configs and prefabs together:
  - `Logic/`: pure C#, with its own assembly, `Game.<Feature>.Logic`
  - `Scripts/`: Unity-side code (controllers, views, config ScriptableObjects)
  - `Resources/Configs/`: config assets
  - `Prefabs/`: prefabs
  - `Sprites/`: sprites
  - `Tests/`: EditMode tests, compiled into `Tests.EditMode`. Test controllers with a fake view, as `async Task`, and move a fake `ITime` instead of waiting
- `Core/` holds only what features share, and `App/` the composition root. The scene is `Assets/Scenes/Main.unity`.
- Naming and code style follow `.editorconfig`. Read it before writing code.
- Fields set in the Inspector are `[SerializeField] private` and `camelCase`, without the underscore that other private fields have.
- Keep one `MonoBehaviour` or `ScriptableObject` per file, with the file named after the class.
- Tunable values belong in config assets, not in code.
- **Comments are brief** and make the code easier to understand, without restating it:
  - Every type has at least a one-line `<summary>`, and so do the important methods of its public API.
  - Critical or surprising code gets a one-line comment right above it, saying why or how it behaves that way.
- Commit each asset together with its `.meta` file, and move or rename assets through the Editor so GUIDs survive.

## Working with Unity

- Use the **Unity CLI** (`unity`) as the preferred way to work with Unity: scenes, prefabs, assets, packages, compiling, tests and Play Mode.
- Don't hand-edit `.meta` files or anything in `ProjectSettings/`. Let Unity generate them.
- Don't hand-edit `.unity`, `.prefab` or `.asset` files while an Editor is reachable.

## Workflow

- Work on a branch, one step at a time. Don't build ahead of the current step.
- Logic changes come with EditMode tests. A step is done only when the project compiles and the tests pass.
- Check visible or interactive changes in Play Mode too.
- Keep commits small: at least one per step.
- Commit messages are a single concise line. Add a body only in exceptional cases where it's truly necessary.

## Pull requests

- Reply to every PR comment: with the commit hash if it led to a fix, otherwise with a response or the reasoning for not changing anything.
- When a new commit makes the PR's title or description outdated, update them too.

## Testing

- Focus on what matters: the main functionality, and critical or likely regressions that should be caught early when code changes (rule ordering, boundaries, repeated or stale input).
- Some defensiveness is fine, but don't bloat tests: no duplicates of another test's coverage, no re-checking setup or derived values, no tests for defensive code nothing relies on. Coverage is not a goal.
- Test behavior, not implementation details, with a seeded `IRandom` and plain timestamps.
