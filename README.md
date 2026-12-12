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

## 6. Running Unit Tests

The project includes a dedicated unit testing project covering the game logic, enemy behaviour, tower mechanics, level loading, targeting strategies, status effects and score persistence.

To execute all unit tests, run the following command from the repository root:

```bash
dotnet test TD.Tests/TD.Tests.csproj
```

The game logic can be tested independently of the graphical user interface.
