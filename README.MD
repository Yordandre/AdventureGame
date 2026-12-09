\# Adventure Game (COMP 2400 Capstone)



A text-based dungeon adventure written in C# / .NET, built incrementally across Lessons 01–10 of the COMP 2400 Adventure Game project. The player explores connected rooms, uses a Lamp to survive the Grue, unlocks doors with keys, pulls a Lever, survives (or defeats) a Goblin, and wins by recovering the Treasure.



\## Requirements



\- \[.NET SDK 10](https://dotnet.microsoft.com/download) (check with `dotnet --version`)

\- Git



\## Clone, restore, build, test, run



```cmd

git clone https://github.com/Yordandre/AdventureGame.git

cd AdventureGame

dotnet restore

dotnet build

dotnet test

dotnet run --project src/AdventureGame

```



Expected: the build finishes with 0 errors, `dotnet test` reports 104 tests passed, and the game starts in the lit \*\*Entrance\*\*.



\## Commands



| Command | Example | Notes |

| --- | --- | --- |

| `GO <direction>` | `GO EAST` | NORTH, SOUTH, EAST, WEST |

| `LOOK` | `LOOK` | Shows the current room, if it is lit |

| `TAKE <item>` | `TAKE IRON KEY` | Multiword names are allowed |

| `DROP <item>` | `DROP OLD COIN` | |

| `USE <item> \[ON <target>]` | `USE WEAPON ON GOBLIN` | `ON` separates the item from the target |

| `OPEN <object>` | `OPEN TREASURE CHEST` | Doors and the chest; needs the matching key if locked |

| `INTERACT <object>` | `INTERACT LEVER` | |

| `INVENTORY` | `INVENTORY` | |

| `MAP` | `MAP` | Bonus: map of the rooms you have visited |

| `QUIT` | `QUIT` | Always safe, even in the dark |



Commands are case-insensitive.



\## Dungeon layout



```text

&#x20;            \[Chapel]---\[Archive\*]          \[Workshop]---(Goblin)---\[Inner Hall: Chest]

&#x20;                           |                    |  (opened by the Lever)

\[Entrance]-------------\[Gallery]---Iron Door---\[Storage: Lever]

&#x20;    |

&#x20;Wooden Door

&#x20;    |

\[Courtyard]                                     \* Archive is dark

```



\## Winning route (spoilers)



```text

GO EAST, TAKE LAMP, USE LAMP, GO NORTH, TAKE IRON KEY, GO SOUTH, OPEN IRON DOOR,

GO EAST, TAKE WEAPON, INTERACT LEVER, GO NORTH, USE WEAPON ON GOBLIN, GO EAST,

TAKE CHEST KEY, OPEN TREASURE CHEST, TAKE TREASURE

```



Repeatable demo inputs for each GDD Baseline Demonstration checklist are in \[`docs/demo/`](docs/demo). Each file can be typed in, or piped in:



```cmd

dotnet run --project src/AdventureGame < docs/demo/run-a-successful-adventure.txt

```



In PowerShell, use: `Get-Content docs/demo/run-a-successful-adventure.txt | dotnet run --project src/AdventureGame`



\## Project structure



```text

AdventureGame/

├── src/AdventureGame/            game source (Program, Room, Player, Item, commands, ...)

├── tests/AdventureGame.Tests/    xUnit tests (unit tests + full-game console tests)

├── docs/demo/                    repeatable demo inputs

├── .github/workflows/dotnet.yml  CI: restore, build, test on every push

├── RTM.MD                        GDD Requirement Traceability Matrix

├── AdventureGame.slnx

└── .gitignore

```



\## OOP concepts at a glance



| Concept | Where to look |

| --- | --- |

| Encapsulation | `Room.Connect` + private neighbor setters; `Player.TryMove`; private `Health` setter |

| Inheritance | `Lamp`, `Potion`, `Weapon` derive from `Item` |

| Polymorphism (virtual/override) | `Item.TryUse` overridden in `Lamp`, `Potion`, `Weapon` |

| Interfaces + polymorphism | `ICommand` (9 commands), `IOpenable` (`Door`, `TreasureChest`), `IInteractable` (`Lever`) |

| Object identity | Keys and the Treasure are matched by reference (`ReferenceEquals`, `Player.Carries`) |

| Derived state | `Lever.IsActivated`, `Player.IsDefeated`, Victory = `player.Carries(treasure)` |



\## Branches and history



Each lesson was developed on its own branch (`lesson-01` … `lesson-10`, then `lesson-11-capstone` and `bonus-map`) and committed when its tests passed. `main` contains the final game.

