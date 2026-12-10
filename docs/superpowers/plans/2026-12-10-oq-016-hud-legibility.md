# OQ-016 prototype HUD glyph repair

The owner approved a narrow readability repair on the first-playable branch. Retain the existing IMGUI screen, layout, controls and mechanics. Do not redesign the HUD or change radiation balance.

1. Preserve WebGL build #1 as a failing rendering baseline: Ukrainian headlines are absent and the four movement buttons are visually blank. Add a Unity test for the embedded font's character coverage.
2. Package unmodified DejaVu Sans Regular with its redistribution notice; keep font data in the player. Apply the font to this controller's labels and buttons only.
3. Run existing C# contracts and compile Unity-facing source; build WebGL from the exact patch revision. Toggle Ukrainian, check visually for complete labels and four arrows at 960 × 600, click a movement button, and repeat the browser extraction/return checks. Record actual results and keep native Windows acceptance separate.
