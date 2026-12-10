# ISOTOMB First Playable Implementation Plan

> **For agentic workers:** Use the approved Superpowers execution method. For Codex executing sequentially in its workspace, use superpowers:executing-plans and superpowers:test-driven-development. The owner authorized Task 1 and later Tasks 2–3 on 2026-12-09. The owner later approved publishing the separate prototype branch; no merge into `main` is authorized.

**Goal:** Deliver a Windows prototype that starts on the second raid and lets the player recover the same lost Tech Datapad or evacuate without it.

**Architecture:** Run a deterministic, pure C# raid model behind a single Unity scene. The scene displays a projected view, not the hidden world state. The in-memory session owns the sector across departures and returns.

**Tech stack:** [Unity 6.3 LTS 6000.3.30f1](https://unity.com/releases/editor/whats-new/6000.3.30f1), C#, Windows x64. Proposed prototype defaults for review: Built-in Render Pipeline (2D template), Mono scripting backend, Unity Test Framework. Record actual resolved package versions in the lockfile. Do not upgrade the editor or add runtime packages without resolving the change with the owner.

**Spec:** [Owner-approved OQ-016 first playable scope](../specs/2026-12-09-oq-016-first-playable-design.md). Reference [warehouse scenario](https://github.com/ikstv/ISOTOMB/pull/11) and [navigation/perception](https://github.com/ikstv/ISOTOMB/pull/12), both originally reviewed as documentation PRs. Adopt only the rules used below; do not assume open PRs are merged. Record the owner-confirmed cross-raid layout memory in the approved scope before implementation.

## Global constraints

- GitHub is the canonical repository. Work in an authorized cloud/workspace checkout, not the owner's PC. Before implementation reread AGENTS.md, PROJECT_STATE.md and DECISIONS.md at the actual target ref; report overlap or drift.
- One warehouse, one stalker active, one NPC, one Datapad, one fixed active exit. The first stalker's death is a starting condition. Start in the return raid; the approved fixture never plays the first raid.
- Only orthogonal movement; walls and occupied cells block it. Adjacent accessible search and transfer spend no AP and do not advance the phase. NPC actions occur only in the NPC phase. No changes to the approved broader combat system.
- One route crosses a detectable radiation hazard; the other risks meeting the NPC. No balance commitments: fixture values are test constants, not campaign values. No campaign, combat/trauma system, crafting, new art, online features, Steam publication or cross-process saves.
- Preserve discovered layout between raids; do not persist live occupant or item overlays. Do not refresh remembered geometry from hidden state. No map knowledge from an unseen transfer.
- An exit is an explicit, immediate action and can be used empty-handed. A carried Datapad becomes available for learning at base, not on pickup. No second copy.
- Preserve world state within one application session. Restart-from-disk support is deliberately out of scope for this draft.

## Execution status

The prototype branch contains Tasks 1–3. Cloud Windows and WebGL exports and the actual browser playtest are recorded in the [verification record](2026-12-09-oq-016-first-playable-verification.md). Standalone Windows acceptance is still open. The checklist below is the original implementation plan, not the verification log.

## Review focus

- Walls/actors and diagonal moves reject without spending AP or advancing the phase.
- Adjacent but obstructed searches reject; a legal zero-AP search does not trigger an NPC action.
- A remembered cell does not reveal a moving NPC, a prior corpse marker, or a hidden Datapad transfer.
- Simultaneous-looking pickup cannot create two items; serial phase order decides who takes it.
- Boarding the exit empty-handed does not reset loot or unlock tech; exiting with it delivers exactly once.

## Task 1: Playable warehouse grid and turns

**Files:** `Assets/ISOTOMB/Core/Grid.cs`, `Core/RaidSession.cs`, `Core/Isotomb.Core.asmdef` (no engine references); `Assets/ISOTOMB/Prototype/WarehouseFixture.cs`, `Prototype/Warehouse.unity`, `Prototype/WarehouseController.cs`; `Assets/ISOTOMB/Tests/EditMode/GridTests.cs`. Paths abbreviated after the first full prefix are under `Assets/ISOTOMB/`. Unity generates the standard `ProjectSettings/`, `Packages/`, and asset meta files. Add targeted Unity ignore rules; exclude generated Library/Temp/Logs builds.

**Interfaces:** `Cell(int X, int Y)`; `RaidSession.TryMove(Cell destination) -> bool`; `RaidSession.EndPlayerPhase() -> void`. Movement budget and hazard cost are fixture constants; use 2 AP per player phase and 1 AP per step to exercise turn boundaries.

- [ ] Create the pinned cloud project and EditMode test assembly after explicit execution approval. Seed this static layout: rows north to south `#########`, `#..R..E.#`, `#.#####.#`, `#B.C.N..#`, `#S......#`, `#########`. # wall, R radiation, E exit, B body, C emptied container, N NPC, S second stalker. Keep the fixture deterministic.
- [ ] Add failing tests: `RejectsDiagonalWallAndOccupiedWithoutSpendingAp`, `BudgetResetsAfterNpcPhase`, `BothRoutesReachExitAndOnlyShortRouteCrossesRadiation`. Use legal traversable cells and assert the radiation tile is identified before the player steps onto it. Give entering it a visible one-unit prototype exposure penalty; it is not a claim about final radiation rules.
- [ ] Run EditMode tests red, implement the minimal grid, phase and hazard behavior, and rerun green. Open the warehouse scene and verify keyboard movement and the exposure indicator in Play Mode.
- [ ] Commit only the scaffold, warehouse foundation and tests.

## Task 2: One Datapad and fog-of-war

**Files:** `Assets/ISOTOMB/Core/Datapad.cs`, `Core/Visibility.cs`, `Core/RaidSession.cs`, `Prototype/WarehouseController.cs`, `Tests/EditMode/RecoveryTests.cs`.

**Interfaces:** `RaidSession.TryTakeDatapadFrom(Holder source) -> bool`; `RaidSession.GetVisibleView() -> RaidView`. Holders: Body, Npc, Player, Base. Keep only one current holder for the single ID. Visible NPC with Datapad is recoverable via an explicit adjacent scenario-only surrender interaction; it is not a general AI or combat rule. The temporary interaction and its exposure are subject to this plan review.

- [ ] Add failing tests: `PlayerFirstTransfersSameIdFromBody`, `NpcFirstTransfersOnlyDuringNpcPhase`, `BlockedOrOutOfReachSearchHasNoEffect`, `LegalSearchCostsZeroAndDoesNotAdvancePhase`, `RememberedLayoutDoesNotRevealHiddenTransfer`, `NpcRecoveryUsesSameIdAfterVisibleInteraction`. Include failed/repeated transfer attempts.
- [ ] Implement phase-gated NPC approach and looting when it sees the body. Use deterministic shortest orthogonal path with fixed neighbor order; an NPC-first test fixture can place the NPC one tile from the body. Use opaque wall line-of-sight checks and distinct current/remembered/unseen view states. Project only current visible content to the view.
- [ ] Run the tests green, and verify in Play Mode that the hidden transfer produces no live marker and the body is empty when searched.
- [ ] Commit the recovery loop and tests separately.

## Task 3: Extraction, return and Windows acceptance

**Files:** `Assets/ISOTOMB/Core/RaidSession.cs`, `Prototype/WarehouseController.cs`, `Tests/EditMode/ExtractionTests.cs`, `Tests/PlayMode/WarehouseSmokeTests.cs`, `docs/PROJECT_STATE.md`.

**Interfaces:** `RaidSession.TryExtract() -> bool`; `RaidSession.ReturnToWarehouse() -> bool`; `RaidSession.IsTechnologyAvailable -> bool`. Explicit Extract and Return controls. Return reuses existing state and increments no sector time while at base.

- [ ] Add failing tests: `OffExitCannotExtract`, `EmptyExtractionDoesNotUnlockOrResetSector`, `ReturnPreservesHolderAndExploredLayout`, `DeliveryUnlocksOnceOnlyAtBase`. Assert pickup by itself leaves the technology locked; item ID is unchanged and inventory count is one.
- [ ] Implement and run green. Add a PlayMode smoke test that invokes the scene input, verifies extraction state and returns to the same warehouse.
- [ ] Run Unity Test Framework in EditMode and PlayMode (Editor Test Runner or `Unity -batchmode -projectPath "$PWD" -runTests -testPlatform EditMode -testResults editmode.xml`, repeat for PlayMode). Pass requires zero reported failures with tests present. Record fixture set, result counts and editor logs.
- [ ] Build Windows x64. In an authorized Windows environment launch the built executable and check both player-first and NPC-first, exit without item and return, and delivery with item. Do not report executable acceptance based on an Editor-only run. If Windows is unavailable, record the exact outstanding smoke checks.
- [ ] Update project state, then commit with evidence. No merge or Steam publish is part of this plan.

## Handoff

Recommended execution: Codex, sequentially, in an authorized cloud workspace. These tasks share one session contract and benefit from a single executor with separate reviewable commits. The owner approved this plan and the prototype-only NPC recovery placeholder, then authorized Task 1 and later Tasks 2–3. The owner later approved publishing the separate prototype branch; no merge into `main` is authorized.
