# OQ-016 first playable verification, Tasks 2–3

- Base: published warehouse branch commit `092d934`. Published continuation: `prototype/oq-016-first-playable`. Both cloud builds below used `ca3568b7233a55a83b3ce8a8ca326131c1e07459`.
- RED: recovery/visibility and extraction/return contracts ran first and failed to compile because the stage-one model did not expose the required features. GREEN: `dotnet run --project Verification/Verification.csproj` passed 11/11 checks in .NET 8.0.428. The EditMode NUnit wrappers use the same cases.
- Passing routes cover rejection and AP, eight-step exposure route, ten-step bypass, item identity, NPC phase and adjacency, zero-cost interaction, hidden transfer, immediate empty extraction, frozen sector, unchanged Datapad on return, and delivery via either initial holder.
- Compiled C# gameplay, scene controller, EditMode tests and the PlayMode smoke-test source against Unity 6000.3.30f1 managed APIs, NUnit / Unity Test Runner and .NET Standard 2.1. Checked scene GUID links. This does not replace an Editor run.
- Historical local attempt: Unity 6000.3.30f1 batch EditMode exited 199 before import because the local Licensing Client could not be reached. The later cloud runs below were successful.
- Fixture-only judgments: sight range 4 cells (Manhattan), deterministic NPC steps toward a visible body, static warehouse hazard, two AP per player phase, return restores phase AP without ticking world time. None is final balance or general AI. Persistence is within the running session only.

## Unity Build Automation and browser playtest (2026-12-09)

| Check | Result |
| --- | --- |
| Windows x64 build #1, Unity 6000.3.30f1 | Build succeeded; 11 EditMode and one PlayMode tests passed. The ZIP passed an integrity check and contained the Windows player and its runtime files. |
| WebGL build #1, same source revision | Build succeeded; ZIP integrity and entry-point assets verified. The game rendered in a separate Chrome for Testing instance using software WebGL 2. |
| Native Windows player | Not launched or accepted. The Unity PlayMode test exercises scene controller methods, not standalone player input or glyphs. |
| Mobile browser | Not tested. |

- Short route: eight moves to the exit, one exposure point, and successful empty extraction. Returning preserved the explored exit and exposure; the NPC still held the Datapad and yielded it through the fixture interaction.
- Long route: searched the body before the NPC took the item, reached the exit in ten moves with zero exposure, and delivered the Datapad to unlock technology at base.
- Also verified: rejection of evacuation away from the exit and of further movement at zero AP. Captured actual game screenshots of the warehouse and base.
- Known browser UI defect: the Ukrainian toggle works, but Cyrillic HUD characters and the four movement-arrow glyphs were not rendered. Keyboard movement worked. Exposure is currently recorded, not a downstream penalty system.

## Outstanding native Windows smoke check

Launch the existing Windows player on an authorized Windows environment. Check keyboard and on-screen input, both recovery paths, empty extraction and return, remembered layout without hidden live markers, and Datapad delivery at base. Do not substitute the browser result for Windows acceptance.
