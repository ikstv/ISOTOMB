# OQ-016 Task 1 verification

Base: 1aa723c9a67cdf782dbc0aec8adbd90f71af5032 on remote main. Isolated cloud clone, branch `prototype/oq-016-warehouse`. No GitHub writes.

- TDD RED (.NET 8.0.428): interface-only stub failed all three behavior checks, on the legal approach to NPC, first legal step and radiation recognition respectively.
- TDD GREEN: shared scenarios passed 3/3 under the .NET console runner. The Unity EditMode tests invoke the same scenarios.
- Unity source compatibility: compiled the grid, fixture and scene controller against the Unity 6000.3.30f1 editor's managed assemblies using C# 9 / .NET Standard 2.1 references. This is not a Unity import or build.
- Binding/config checks: scene-to-controller and build-to-scene GUID links verified; JSON parsed; available package versions checked against the editor bundle.
- Unity EditMode: attempted with editor 6000.3.30f1. Unity exited with code 199, unable to connect to the Licensing Client, before producing any test results. Play Mode, Unity captures and Windows executable are not verified. The preview is a separate render from C# start state; it is not a Unity screenshot.
- Ruling: build only the approved warehouse stage; NPC is a static occupied cell. Deliver the unverified Unity scaffold and the independently verified gameplay model instead of changing engine, bypassing licensing or claiming a playable Unity build.
