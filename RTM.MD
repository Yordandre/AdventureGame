# GDD Requirement Traceability Matrix

GDD version: Lesson 00 — Game Design Document v1.7.0 (Revision 2026.11.30.8)

Status key: **VERIFIED** = implemented, covered by passing automated tests and/or a demo run in `docs/demo/`.

| Requirement ID | Status | Evidence (Component, Artifact, Source File) | Notes |
|---|---|---|---|
| AGB-FR-001 | VERIFIED | `Room.cs` (`Connect`), `Program.Main` world setup; `RoomTests`, `RoomConnectionTests` | 8 rooms: Entrance, Gallery, Archive, Chapel, Courtyard, Storage, Workshop, Inner Hall |
| AGB-FR-002 | VERIFIED | `Program.ShowRoom(Player)`, `GoCommand`, `LookCommand`; `PlayerTests`, `LampTests`; demo run A | Shows description, exits, items, doors, mechanisms, creatures, chest |
| AGB-FR-003 | VERIFIED | `Player.TryMove`, `Room.GetDoor`; `PlayerTests`, `DoorTests` | Closed doors block movement |
| AGB-FR-004 | VERIFIED | `Player.TryMove` failure branches, `GoCommand` "You remain in…"; `PlayerTests`, `DarknessStateTests`; demo run A (`GO UP`, `GO NORTH`) | Location and return direction unchanged on failure |
| AGB-FR-005 | VERIFIED | `Room.IsLit`, `Program.HasLight`, guard in `ShowRoom`; `DarknessStateTests`, `LampTests`, `GoblinTests`; demo run B | Carried or dropped active Lamp lights only its own room |
| AGB-FR-006 | VERIFIED | Grue block in `Program.Main` (after syntax check, before `Execute`); `ICommand.DescribeInterruptedAttempt`; `GrueCommandTests`; demo runs C1–C5 | Safe exceptions: actual retreat, carried off-Lamp reactivation, QUIT |
| AGB-FR-007 | VERIFIED | `Lamp.Toggle`, `Lamp.TryUse`; `LampTests`, `GrueCommandTests`; demo run B | USE does not redisplay the room; LOOK does |
| AGB-FR-008 | VERIFIED | `Room.Items`, `Room.PlaceItem`; `ItemTests` | |
| AGB-FR-009 | VERIFIED | `Player.TryTake`, `TakeCommand`; `TakeTests` | |
| AGB-FR-010 | VERIFIED | `Player.Inventory`, `Program.ShowInventory`; `TakeTests`; demo run A | |
| AGB-FR-011 | VERIFIED | `Player.TryDrop`, `DropCommand`; `TakeTests` | |
| AGB-FR-012 | VERIFIED | `UseCommand`, virtual `Item.TryUse`; `ItemUseTests` | |
| AGB-FR-013 | VERIFIED | `Lamp`, `Potion`, `Weapon` overrides; `Player.TryRecoverWithPotion`; `ItemUseTests`; demo run A | Lamp/Potion reject targets; Weapon requires one |
| AGB-FR-014 | VERIFIED | `Door` (Iron Door locked, Wooden Door unlocked + closed), `TreasureChest`; `DoorTests`, `GrueCommandTests` (Wooden Door test) | Wooden Door added for GDD 1.7.0 |
| AGB-FR-015 | VERIFIED | `Door.TryOpen`, `TreasureChest.TryOpen` (identity match); `DoorTests`, `TreasureChestTests` | Keys are never consumed |
| AGB-FR-016 | VERIFIED | `IOpenable`, `OpenCommand`, `Room.FindOpenable`; `DoorTests`, `TreasureChestTests` | "already open" feedback with no state change |
| AGB-FR-017 | VERIFIED | `IInteractable`, `Lever`, `InteractCommand`; `LeverTests`, `InteractableTests` | Repeat gives "already opened" |
| AGB-FR-018 | VERIFIED | `Room.Goblins`, `Room.PlaceGoblin`; `GoblinTests` | |
| AGB-FR-019 | VERIFIED | `Goblin.GuardedDirection`, `Room.FindGuard`; Grue in `Program.Main`; `GoblinTests` | Goblin and Grue react differently |
| AGB-FR-020 | VERIFIED | `Goblin.TryBlockPassage`, `Player.ReceiveGoblinAttack`, `Weapon.TryUse`, `Room.RemoveGoblin`; `GoblinTests`, `ItemUseTests`; demo runs A and D | |
| AGB-FR-021 | VERIFIED | `TreasureChest`, `Room.PlaceChest`; `TreasureChestTests` | |
| AGB-FR-022 | VERIFIED | `TreasureChest.TryOpen` → `Room.PlaceItem`; `TreasureChestTests`; demo run A | `TAKE TREASURE` fails before OPEN |
| AGB-FR-023 | VERIFIED | `player.Carries(treasure)` check in `Program.Main`; `GrueCommandTests` | Victory is derived, no `HasWon` flag |
| AGB-FR-024 | VERIFIED | `PlayerHealth`, `Player.IsDefeated`, defeat check in `Program.Main`; `GoblinTests`, `GrueCommandTests`; demo runs C1–C5, D | |
| AGB-FR-025 | VERIFIED | QUIT branch in `Program.Main`; `InputTests`; demo runs E1, E2 | Safe in darkness |
| AGB-RULE-001 | VERIFIED | Unique world setup in `Program.Main`; `ItemTests` | Designer-enforced invariant |
| AGB-RULE-002 | VERIFIED | `Player.TryTake` / `TryDrop` move the same reference; `TakeTests` | |
| AGB-RULE-003 | VERIFIED | Door, Lever, Goblin, item state persists; `LeverTests`, `ItemUseTests`; demo run A (revisits) | |
| AGB-RULE-004 | VERIFIED | Base `Item.TryUse`, unknown-object messages; `ItemUseTests`, `LeverTests` | |
| AGB-RULE-005 | VERIFIED | `Item.TryUse` overrides; `IOpenable` (Door vs Chest); `ItemUseTests`, `TreasureChestTests` | |
| AGB-NFR-001 | VERIFIED | Console loop in `Program.Main` | |
| AGB-NFR-002 | VERIFIED | Every command prints a result; `GrueCommandTests` | |
| AGB-NFR-003 | VERIFIED | Syntax checks in each `ICommand.HasValidArguments`; `GrueCommandTests`, `InputTests` | No crashes on bad input |
| AGB-NFR-004 | VERIFIED | `docs/demo/*.txt` repeatable inputs | |
| AGB-NFR-005 | VERIFIED | `README.MD`, `.github/workflows/dotnet.yml` | clone → restore → build → test → run |
| AGB-NFR-006 | VERIFIED | `DescribeInterruptedAttempt` in each command; `GrueCommandTests` | |
| BONUS: MAP | VERIFIED | `MapCommand`, `DungeonMap`, `Player.VisitedRooms`; `DungeonMapTests` | Capstone bonus, not a GDD requirement |
no