# Football Player Stats System

An object-oriented **C# (.NET 10)** console application for managing football teams, player rosters, inter-team transfers, per-match statistics, side-by-side player comparisons, and goal/assist leaderboards.

---

## OOP Architecture & Design Principles

- **Abstraction:** `abstract class Player` defines shared roster fields, match history aggregation (`GetTotalGoals()`, `GetTotalAssists()`, `GetTotalMinutes()`), and requires subclasses to implement `abstract string GetRoleDetails()`.
- **Inheritance & Polymorphism:**
  - `Outfielder : Player` extends `Player` with tactical `Position` (`Defender`, `Midfielder`, `Forward`).
  - `Goalkeeper : Player` extends `Player` with `GetTotalSaves()` and goalkeeper-specific role reporting.
  - `Player.GetSummary()` resolves `GetRoleDetails()` polymorphically at runtime, while match logging prompts for save counts specifically when `player is Goalkeeper`.
- **Encapsulation & Input Validation:**
  - Private backing fields with guarded property setters (`Age` `15–50`, `JerseyNumber` `1–99`, `Minutes` `0–120`, non-negative match metrics).
  - Team-scoped shirt uniqueness checks (`LeagueManager.IsJerseyTaken`) during registration and transfers.
  - Crash-safe console parsing (`InputHelper.ReadText` and `InputHelper.ReadNumber` using `int.TryParse`).
- **Separation of Concerns:** `LeagueManager` owns all roster state, searches, transfers, and selection-sort ranking copies (`GetTopScorers()`, `GetTopAssists()`) without any console I/O, while `ConsoleMenu` drives the interactive CLI loop.

---

## Features (Interactive 11-Option CLI Menu)

1. **Add player** — Register an `Outfielder` or `Goalkeeper` on an existing team with validated age and unique shirt number.
2. **Search player** — Case-insensitive partial name lookup.
3. **Display all** — Print full roster summaries across teams.
4. **Delete player** — Remove a player by ID.
5. **Add team** — Register a new club with duplicate-name protection.
6. **Transfer player** — Move a player to a new club, automatically prompting for a free shirt number on conflict.
7. **Log match stats** — Record opponent, minutes (`0–120`), goals, assists, and goalkeeper saves.
8. **Show player full stats** — View career totals plus match-by-match breakdown.
9. **Compare two players** — Aligned two-column comparison table (team, age, matches, goals, assists, minutes, role details).
10. **Top scorers** — Top-5 goal leaderboard (sorted on a non-mutating roster copy).
11. **Top assists** — Top-5 assist leaderboard.

*(Ships with preloaded `Al Ahly` and `Zamalek` sample players and match records in `LeagueManager.LoadSampleData()` for immediate testing.)*

---

## Project Structure

| File | Responsibility |
| :--- | :--- |
| `Program.cs` | Entry point; initializes `LeagueManager`, loads sample data, and starts `ConsoleMenu` |
| `Player.cs` | Abstract base class encapsulating player identity and aggregated match totals |
| `Outfielder.cs` | `Player` subclass adding outfielder position (`Defender`, `Midfielder`, `Forward`) |
| `Goalkeeper.cs` | `Player` subclass adding save tracking (`GetTotalSaves()`) |
| `Team.cs` | Club entity (`Id`, `Name`) |
| `MatchStats.cs` | Per-match performance record (`Opponent`, `Goals`, `Assists`, `Minutes`, `Saves`) |
| `LeagueManager.cs` | Domain service for team/player CRUD, shirt validation, search, and leaderboards |
| `ConsoleMenu.cs` | Interactive 11-option CLI controller and formatted comparison view |
| `InputHelper.cs` | Static helper enforcing non-empty text and bounded integer input |

---

## Getting Started

### Prerequisites
- [.NET 10 SDK](https://dotnet.microsoft.com/download) (or Visual Studio 2022/2026 with `.slnx` support)

### Run from the CLI
```bash
git clone https://github.com/Muhammad-Mahallawy/Football-Player-Stats.git
cd Football-Player-Stats
dotnet run
```

---

## License

Released under the [MIT License](LICENSE).
