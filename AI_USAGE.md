# AI Usage Disclosure

This file documents the use of AI tools in this project.

## Tools used

- **Claude (Opus 4.8)** — chat-based assistance: discussing the game idea,
  planning the project structure, explanations, and generating/refactoring a few
  specific code blocks (detailed below).

## How I used each tool

- **Claude** — used conversationally (chat), not agentically. I used it for:
  - Brainstorming and planning at the start of the project: deciding on the game
    (Queens) and which features to implement (board state, level loading from
    files, solver, win/lose conditions, stats persistence). The planning was done
    with Claude, but the corresponding code was written by me.
  - Rubber-ducking on the class structure.
  - Rewriting a few methods in a more idiomatic style (LINQ and pattern matching).
  - Explaining the generated code so that I can understand and modify it.

## Fully AI-generated blocks

The following regions are AI-generated and marked in the code with the comments
`// AI-generated` and `// end AI-generated`:

- `Validator.cs` — `FindConflicts` method (LINQ implementation of conflict detection).
- `Validator.cs` — `AllQueens` method (enumerating queens with LINQ query syntax).
- `Board.cs` — `Cycle` method (switch expression on the cell state).
- `Game.cs` — `Render` method (switch on the game state).
- `JsonGameStorage.cs` — `Load` method (reading stats with pattern matching).


## Lines tweaked with AI (still attributed to me)

- `Game.cs` — the final-state assignment in `EndGame` was turned into a switch
  expression (a small change; the rest of the method is mine).


