# TowerDefence

Projet C# 3BE with Avalonia

# TowerDefence

## 1. Introduction

TowerDefence is a game developed in C# using Avalonia UI as part of an object-oriented programming course.

The objective is to protect a base against successive waves of enemies by strategically building, upgrading and managing defensive towers.

## 2. Game Rules

### Objective

The player must survive all enemy waves while keeping the base alive and limit damage.

- **Victory:** all enemy waves have been spawned, no enemies remain on the map and the base is still alive.
- **Defeat:** the base loses all its health points.

### Towers

The player can build different types of towers on available building tiles.

Each tower can be upgraded to a maximum level of 3. Every upgrade increases its damage by 25% and its attack range by 10%.

Towers can also be sold to recover half of the total gold invested in their construction and upgrades.

Different targeting strategies are available, it can be changed during the game.

### Enemies

There are three different types of enemies:

| Enemy  | Description                                                           |
| ------ | --------------------------------------------------------------------- |
| Fast   | Moves quickly but has relatively low health.                          |
| Tank   | Moves slowly but has high health.                                     |
| Flying | Flies directly towards the base instead of following the ground path. |

Eliminating enemies rewards the player with gold. Enemies reaching the base deal damage according to their type.

### Levels

The game features multiple levels with different maps, enemy waves and starting resources.

The player can select a level before starting a game.

(New levels can be added without modifying the C# source code.)

### Score System

The score is calculated using the following formula:

**Score = Remaining Gold + (Remaining Base Health × 100)**

For example, if the player finishes a game with 250 gold and 15 remaining health points, the final score is:

250 + (15 × 100) = 1750 points.

Scores are saved automatically after a victory, together with the player's name and the date.

Each level has its own persistent leaderboard displaying its ten best scores.

### Game Controls

The player can:

- Select a level and enter a player name.
- Select a tower and click on a building tile to construct it.
- Select an existing tower to upgrade, sell or change its targeting strategy.
- Start, pause, resume or restart the game.
- Change the game speed between ×1, ×2 and ×3.

## 3. Prerequisites

Before running the project, make sure the following tools are installed:

| Requirement                        | Description                                                                |
| ---------------------------------- | -------------------------------------------------------------------------- |
| .NET 10 SDK                        | Required to build and run the project.                                     |
| Git                                | Required to clone the repository.                                          |
| Supported desktop operating system | Windows, Linux or macOS with the necessary Avalonia platform dependencies. |

An IDE such as JetBrains Rider, Visual Studio or Visual Studio Code can also be used but is not required.

Download links:

- [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0)
- [Git](https://git-scm.com/downloads)

To check whether .NET and Git are installed, run:

```bash
dotnet --version
git --version
```

## 4. Dependencies

The project uses the following technologies and libraries:

- **C#** — Main programming language.
- **.NET** — Application development platform.
- **Avalonia UI** — Cross-platform graphical user interface framework.
- **System.Text.Json** — JSON configuration loading and score persistence.

NuGet dependencies are automatically downloaded when restoring the project. No manual installation of these packages is required.

## 5. Installation and Execution

### Step 1 — Clone the repository

Open a terminal and run:

```bash
git clone https://github.com/Benoit-Dphn/TowerDefence.git
```

### Step 2 — Open the project directory

```bash
cd TowerDefence
```

### Step 3 — Restore the dependencies

```bash
dotnet restore
```

### Step 4 — Build the project

```bash
dotnet build
```

### Step 5 — Run the game

```bash
dotnet run --project TowerDefence.csproj
```

The game window should open automatically.

Select a level, enter your player name, build your defensive towers and start the game.

## 6. Configuring Levels and Enemy Waves

Levels are defined using JSON configuration files located in the `Data` directory.

Each level can be customized without modifying the C# source code.

### 6.1. Level Configuration

Each JSON file contains four main properties:

| Property | Description |

| `startingGold` | Amount of gold available at the beginning of the game. |
| `baseHealth` | Initial health points of the player's base. |
| `map` | Layout of the level. |
| `waves` | List of enemy groups that will spawn during the game. |

Here is an example of a complete level configuration:

```json
{
  "startingGold": 150,
  "baseHealth": 20,
  "map": ["S####", "....#", "....B"],
  "waves": [
    {
      "type": "fast",
      "count": 5,
      "interval": 2.0
    },
    {
      "type": "tank",
      "count": 3,
      "interval": 1.5
    },
    {
      "type": "flying",
      "count": 10,
      "interval": 1.0
    }
  ]
}
```

### 6.2. Available Enemy Types

The following enemy identifiers can be used in the configuration files:

| Identifier | C# Class | Description |

| `fast` | `FastEnemy` | Fast-moving enemy with relatively low health. |
| `tank` | `TankEnemy` | Slow-moving enemy with high health. |
| `flying` | `FlyingEnemy` | Enemy that flies directly towards the base. |

Enemy identifiers are case-sensitive and must match the identifiers registered in `EnemyRegistry`.

Enemy characteristics, such as health, movement speed, gold reward and damage to the base, are defined in their respective C# classes in the `Models/Enemies` directory.

These characteristics cannot currently be modified directly through JSON configuration files.

### 6.3. Configuring Enemy Waves

Each entry in the `waves` array represents a group of enemies.

```json
{
  "type": "fast",
  "count": 10,
  "interval": 1.5
}
```

| Property   | Description                                 | Valid values                      |
| ---------- | ------------------------------------------- | --------------------------------- |
| `type`     | Type of enemy to spawn.                     | `fast`, `tank`, `flying`          |
| `count`    | Number of enemies in the group.             | Integer greater than 0            |
| `interval` | Time between enemy spawns, in game seconds. | Number greater than or equal to 0 |

In this example, 10 fast enemies will spawn with an interval of 1.5 seconds between each enemy.

Enemy groups are processed in the order in which they appear in the JSON file.

The next group starts spawning after the previous group has finished spawning. It does not wait for all previous enemies to be eliminated. As a result, enemies from different groups can be present on the map simultaneously.

An interval of `0` allows all enemies in a group to spawn during the same game update.

### 6.4. Adjusting the Difficulty

The difficulty of a level can be adjusted by:

- Increasing the number of enemies per group.
- Decreasing the interval between enemy spawns.
- Adding more resistant enemies.
- Adding more enemy groups.
- Reducing the player's starting gold.
- Reducing the initial health of the base.

For example, the following configuration progressively increases the number of enemies while reducing the spawn interval:

```json
"waves": [
    {
        "type": "fast",
        "count": 5,
        "interval": 2.5
    },
    {
        "type": "fast",
        "count": 10,
        "interval": 1.5
    },
    {
        "type": "tank",
        "count": 5,
        "interval": 1.5
    },
    {
        "type": "flying",
        "count": 20,
        "interval": 0.8
    },
    {
        "type": "tank",
        "count": 10,
        "interval": 0.5
    }
]
```

### 6.5. Configuring the Map

Maps are represented using an array of strings, where each character represents a tile.

| Character | Tile type |

| `S` | Enemy spawn point |
| `B` | Player's base |
| `#` | Enemy path |
| `.` | Buildable tile |

A valid map should follow these rules:

- All rows must have the same length.
- There must be exactly one spawn point and one base.
- The path must connect the spawn point to the base.
- Path tiles must be connected horizontally or vertically.
- The path must not contain branches.
- Towers can only be built on buildable tiles.

### 6.6. Adding a New Level

To add a new level:

1. Open the `Data` directory.
2. Create a new JSON file, for example `level4.json`.
3. Define the starting gold, base health, map and enemy waves.
4. Save the file.
5. Rebuild and restart the application.

The new level will automatically appear in the level selection menu.

Level files must follow the `level*.json` naming convention to be detected automatically.

Each level has its own persistent leaderboard.

No changes to the C# source code are required when creating a new level using existing enemy types.

## 7. Running Unit Tests

The project includes a dedicated unit testing project covering the game logic, enemy behaviour, tower mechanics, level loading, targeting strategies, status effects and score persistence.

To execute all unit tests, run the following command from the repository root:

```bash
dotnet test TD.Tests/TD.Tests.csproj
```

The game logic can be tested independently of the graphical user interface.
