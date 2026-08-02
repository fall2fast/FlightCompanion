# AI Development Workflow
### Tony's AI-Assisted Development Process
Version 1.0
Last Updated: 2026-08-01

---

# Goal

Use AI as a software developer while I remain the architect and product owner.

The objective is NOT to let AI write random code.

The objective IS to create useful software using a structured development process.

---

# Development Environment

## Hardware

Development VM
- Windows 11 Enterprise
- 32 GB RAM
- Visual Studio 2026
- Git
- GitHub Desktop
- VS Code
- PowerShell 7
- Windows Terminal
- Codex CLI
- ChatGPT Desktop

Development Folder

C:\Development\GitHub

Projects

C:\Development\GitHub\
    FlightCompanion
    Tutorials
    Future Projects

---

# Tool Responsibilities

## ChatGPT

Purpose

Architecture

Use ChatGPT for:

- Brainstorming
- Feature planning
- Software architecture
- UI ideas
- Database design
- Reviewing Codex output
- Writing documentation
- Solving difficult programming problems

ChatGPT decides WHAT to build.

---

## Codex

Purpose

Implementation

Use Codex for:

- Reading repositories
- Editing files
- Creating new files
- Refactoring
- Bug fixes
- Building the project
- Explaining code
- Running tests

Codex decides HOW to implement approved features.

---

## Visual Studio

Purpose

Testing

Use Visual Studio to:

- Run the application
- Debug
- Set breakpoints
- Inspect variables
- Verify functionality

Never assume code works because it builds.

Always test.

---

## GitHub Desktop

Purpose

Version Control

Use GitHub Desktop for:

- Reviewing changes
- Creating commits
- Pushing to GitHub
- Viewing history
- Rolling back changes if necessary

---

# Standard Development Workflow

Step 1

Decide what feature to build.

Discuss it in ChatGPT.

Never begin coding without understanding the feature.

---

Step 2

Design the feature.

Questions:

- What problem are we solving?
- Is this the simplest solution?
- Does it fit the application's architecture?

---

Step 3

Ask Codex to implement ONE feature.

Good Example

Task:
Add crash recovery for active flights.

Requirements:
- Preserve existing behavior.
- Build after completion.
- Explain all changes.
- Wait for approval before editing files.

Bad Example

Make Flight Companion awesome.

---

Step 4

Codex creates a plan.

Read it.

Do NOT approve immediately.

Verify:

- Correct feature
- Small changes
- No unrelated work

---

Step 5

Approve.

Codex edits code.

Codex builds the project.

Codex reports warnings and errors.

---

Step 6

Open Visual Studio.

Run the application.

Test the new feature.

If it does not work:

Do NOT manually edit the code.

Return to Codex with the problem.

---

Step 7

Review the changes.

Questions:

Did Codex:

- Change unrelated files?
- Add unnecessary complexity?
- Introduce new warnings?
- Break existing functionality?

If yes...

Reject or revise.

---

Step 8

Commit.

One feature per commit.

Examples:

Add active flight recovery

Fix duplicate Start button registration

Add flight history database

Avoid:

Misc fixes

Update stuff

---

Step 9

Push to GitHub.

Project is now backed up and versioned.

---

# Codex Rules

Every request should include:

- Smallest practical change
- Preserve existing functionality
- No unrelated refactoring
- Build after completion
- Report warnings
- Explain changes
- Wait for approval

---

# Things NOT To Ask Codex

Don't ask:

Rewrite the project

Clean everything up

Refactor the entire application

Optimize all code

Make it better

Those requests usually create unnecessary work.

---

# Flight Companion Development Order

Phase 1

Foundation

✔ Timer

✔ JSON storage

✔ Duplicate event fix

Next:

- Crash recovery
- Active flight persistence
- Better error handling

---

Phase 2

Flight Logging

- Flight history
- SQLite database
- Aircraft
- Notes
- Search
- Statistics

---

Phase 3

Simulator Integration

- SimConnect
- Engine detection
- Aircraft detection
- Airport detection
- Takeoff/Landing detection

---

Phase 4

Advanced Features

- OBS Integration
- Stream Deck
- Flight summaries
- Reports
- Import / Export

---

# Development Philosophy

Think first.

Code second.

Build often.

Commit often.

Keep changes small.

Never let AI take control of the project.

The AI writes code.

I decide what gets built.

---

# Typical Session

1.
Start Codex

cd C:\Development\GitHub\FlightCompanion

codex

2.
Describe ONE feature.

3.
Review plan.

4.
Approve.

5.
Codex builds.

6.
Test.

7.
Commit.

8.
Push.

Done.

---

# Final Reminder

ChatGPT is my software architect.

Codex is my software developer.

Visual Studio is my testing environment.

GitHub is my safety net.

I remain the project owner.