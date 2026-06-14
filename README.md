# Crowns

A logic puzzle game inspired by the "Queens" puzzle, written in C# (.NET 10). 
The board is divided into colored regions, and the player must place one crown on 
each row, each column, and each colored region, such that no two crowns touch — not 
even diagonally. Three mistakes end the game; placing every crown correctly wins it.

## How to play

- The game opens directly on a 7x7 board.
- **Left-click** a cell to cycle its mark: empty → X (your own elimination note) →
  crown → empty.
- A crown that breaks a rule is highlighted in red and counts as a mistake.
- **Win:** one crown per row, column, and region, with none touching.
- **Lose:** 3 mistakes.
- **Esc:** quit.

After the game ends, the screen shows your time, your best time, and your win/loss
record. These stats are saved in `stats.json` and persist between runs.


