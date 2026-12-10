---
name: monogame-gameplay
description: Use when adding or changing player
movement, jumping, platforms, collisions or NPC 
behaviour in the Lantern Hollow MonoGame project.
Not for art, sound or menus.
---

# MonoGame gameplay rules

## Procedure

1. Write the test first, from the numbers in the task.
2. Change the fewest files. Numbers go in Source/Tuning.cs.
3. Multiply speeds and gravity by dt. Y axis points down.
4. AI is a pure function in \*Brain.cs: senses in, action out.
5. Run dotnet build -warnaserror, then dotnet test.

## Gotchas

- Reset OnGround to false before the floor check.
- Land only when falling and feet were above the top.

## Done

Report files changed, test output, one thing to check by playing.

## Do not

- Edit a test to make it pass. - Add a package unasked.
