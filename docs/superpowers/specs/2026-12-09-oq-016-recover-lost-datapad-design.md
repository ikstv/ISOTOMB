# OQ-016 — Recover the Lost Tech Datapad

Status: Owner-approved paper scenario only. This is not the full first-playable scope, an implementation plan, or approval to begin implementation.

## Design question

Does returning after a failed raid create a new decision because the sector remembers the first raid? The scenario tests recovery and extraction, not combat balance.

## Setup

Use one sector, two stalkers in the base roster (one deployed at a time), one NPC, one container, and one physical Tech Datapad. Treat the first stalker's death as a scripted starting event for this paper exercise, not a new gameplay rule.

## Test Warehouse and Exit

The paper scenario takes place in one warehouse with one fixed extraction point. Two routes lead to it: a shorter route through a radiation hazard the player can notice before entering, and a longer route that bypasses the radiation but can bring the stalker into contact with the NPC. These are rules for this test sector, not a general limit on the number of exits per map.

Evacuation is a deliberate action at the exit and resolves immediately, with no waiting period. The stalker can evacuate without the Tech Datapad. If the player withdraws and later returns before delivering it, the sector does not reset: the same datapad stays with its current holder or at its current location. Delivering it to base ends this paper scenario.

## Walkthrough

1. **First raid:** The first stalker takes the Tech Datapad from the container and dies before extraction. The datapad stays with the fallen stalker. The technology is still locked.
2. **Base:** The player prepares the second stalker. The sector does not advance while the player is at base.
3. **Second raid:** The second stalker enters the same sector. The opened container is still empty. The NPC can approach and loot the body during its own phase if it sees the body; it does not automatically acquire the datapad.
4. **Player choice:** If the second stalker reaches the body before the NPC loots it, the player can recover the datapad there. If the NPC gets there first and the stalker sees the looting, the player can follow that lead. If the player did not see the transfer, the empty body is a clue, not a marker that reveals the NPC through walls. The player decides whether to look further or retreat.
5. **Extraction:** At the fixed exit, the stalker can evacuate immediately, with or without the datapad. The technology becomes available to learn only after the datapad reaches the base. Picking it up is not enough.

## Paper checks

- Walk through both outcomes: the stalker gets to the body first, and the NPC gets there first.
- At each step, account for the same single datapad. It never reappears in the original container or exists in two inventories at once.
- In the NPC-first outcome, distinguish what the player observed from what actually happened. The second raid should offer a decision beyond retracing the first route.
- Walk through evacuation without the datapad and a later return: the item has not reset. Walk through delivery with the datapad: the paper scenario ends at base.

## Boundaries

OQ-016 remains open for the full first-playable scope. This exercise does not set a grid, movement costs, NPC priorities outside this scenario, exact UI cues, radiation tuning, extraction rules outside the example, or behavior when returning after a successful raid. No Unity setup or code changes are authorized by this document.

## Existing decisions

See [DECISIONS.md](../../DECISIONS.md): D-003–D-009 for roster, loss, and shared persistent items; D-013/D-014 for the sector clock; D-018/D-020 for phases and justified knowledge; and D-055/D-056 for Tech Datapads.
