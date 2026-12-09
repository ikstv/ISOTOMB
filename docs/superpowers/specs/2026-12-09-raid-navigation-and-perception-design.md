# Raid Navigation and Perception

Status: Owner-approved design baseline for ISOTOMB. This document does not approve implementation, set balance values, or limit the layout of other sectors.

## Movement and searching

- Raids use a square grid. Movement is orthogonal: one cell north, south, east, or west; no diagonal steps. Walls and occupied character cells block movement. Movement spends Action Points (AP); exact costs are not set here.
- A stalker or NPC must be on an orthogonally adjacent cell to search a body or container. A wall or closed door between the cells blocks the search. Sight alone does not make an object reachable.
- Reaching the object requires movement as normal. Searching and taking accessible items remain 0 AP and time-neutral under D-017.

## Extraction

- At an active extraction point, the player explicitly chooses to evacuate. Extraction resolves immediately, without a hold timer. The stalker may leave without the objective item.
- The number and location of exits depend on the sector. An exit being active is a precondition for this rule; how a given exit becomes active is not defined here.

## Vision and map memory

- Sight updates automatically; there is no separate action to look. A clear line of sight may be diagonal even though movement is orthogonal. Opaque walls and closed opaque doors block vision; an open passage can allow sight if nothing else obstructs it.
- Use standard base vision. Perks and build choices may extend the visible range under D-019; extra range does not reveal what is behind opaque obstacles.
- Currently visible cells show what is happening now. Previously seen cells outside current sight retain a dimmed map of the known layout, such as walls and door openings. Do not show current positions or movement of enemies or items in those cells. Unseen areas do not reveal their layout through normal vision.

## Hearing and NPC investigation

- Player characters and NPCs can hear footsteps and gunshots, including outside their field of view when a sound is audible to them. Hearing is separate from seeing.
- For the player, a heard sound can indicate its approximate direction but does not reveal an unseen actor's tile or silhouette.
- An NPC that hears a sound can investigate the suspected source during its own phase. Hearing a shot does not tell it where the shooter moved afterward. Knowledge of an exact current position requires sight or another justified information source under D-020.

### Investigation and return

- If an NPC hears a sound without seeing the stalker, it investigates the suspected source. If it loses sight of a stalker it previously saw, it checks the last cell where it actually saw that stalker, not the stalker's current hidden cell.
- If the NPC reaches the investigation location and does not find the stalker, it performs a brief local search and then resumes its previous behavior if there is still no detection.
- While investigating or searching, a new sound redirects the NPC only if it provides a more compelling cue than the one it is following. For example, a heard gunshot can redirect an investigation of footsteps; a weaker sound does not automatically redirect it merely because it is newer. The exact comparison is not defined here.

## Design checks

- If a body is visible in the next room but out of reach, neither side can search it until it reaches an adjacent, accessible cell.
- After leaving a known room, the player can navigate using its dimmed layout but cannot see a hidden NPC transfer a datapad.
- A shot heard around a corner offers a direction or an area to investigate, not a live marker on the shooter. If the NPC reaches the area and finds nothing, it searches briefly and resumes its previous behavior.
- If the stalker breaks line of sight and changes corridors, the NPC checks the last seen cell without following the unseen move. A more compelling sound can redirect the search.
- The player can leave immediately at an active exit without retrieving the objective. The single exit in the warehouse example is not a game-wide maximum.

## Still open

Base sight and hearing ranges, sound propagation through doors and other obstacles, sound strength and falloff, exact sight geometry at corners, exact NPC search duration and sound-priority comparison, and whether explored layout memory carries between raids. No AP costs, gear bonuses, or tuning values are set by this document.

## References

- [Canonical decisions](../../DECISIONS.md): D-014, D-016–D-021 and OQ-008.
- [OQ-016 warehouse paper scenario (PR #11)](https://github.com/ikstv/ISOTOMB/pull/11): a test of these rules, not a separate game-wide ruleset.
- Reference research only: [Quasimorph developer notes](https://steamcommunity.com/app/2059170/allnews/) on investigation of heard sounds in the November 27 open beta. This is not a claim of mechanical parity with Quasimorph.
