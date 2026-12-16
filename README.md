# FizzBuzz

A C# implementation of the FizzBuzz kata, developed through test-driven development (TDD).

## Purpose

This project is an exercise in rebuilding fluency with C#, .NET, VS Code, Git, and GitHub through focused, daily 30-minute practice sessions.

The guiding principle is **“Slow is smooth, smooth is fast.”** Precision and deliberate practice come first; speed follows.

## Approach

Development follows the **Red–Green–Refactor** cycle:

1. Write a failing test for the next behavior.
2. Implement the smallest change needed to pass it.
3. Refactor while keeping the tests passing.

The commit history intentionally preserves this progression, including separate RED and GREEN commits and subsequent refactoring.

## Project structure

- `Core/Evaluator.cs` — FizzBuzz implementation
- `Test/EvaluatorTests.cs` — automated tests
- `FizzBuzz.slnx` — .NET solution

## Run the tests

From the repository root, with a compatible .NET SDK installed:

```sh
dotnet test FizzBuzz.slnx
```
