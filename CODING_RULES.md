# Flight Companion Coding Rules

## Purpose

Flight Companion is a Windows companion application for Microsoft Flight Simulator 2024.

The application is intended to evolve into a reliable flight tracking, logging, and statistics tool while remaining lightweight and easy to use.

---

# General Rules

- Make the smallest change necessary.
- Preserve existing functionality unless instructed otherwise.
- Do not refactor unrelated code.
- Explain all significant code changes.
- Build the project after every modification.
- Report all warnings and errors.
- Wait for approval before making changes.

---

# Architecture

- Keep the application in WinForms unless specifically instructed otherwise.
- Favor clean, readable code over clever code.
- Separate UI, business logic, and persistence whenever practical.
- Avoid unnecessary dependencies.

---

# Git

- One feature or bug fix per commit.
- Use descriptive commit messages.
- Never modify unrelated files.

---

# Dependencies

- Ask before adding NuGet packages.
- Prefer built-in .NET functionality when practical.

---

# Code Style

- Use nullable reference types.
- Use meaningful variable names.
- Keep methods reasonably short.
- Comment complex logic, not obvious code.

---

# Flight Companion Goals

Priority order:

1. Reliability
2. Data integrity
3. Ease of use
4. Performance
5. New features

---

# AI Assistant Behavior

Before making code changes:

1. Explain the plan.
2. Wait for approval.
3. Make only the requested changes.
4. Build the project.
5. Summarize what changed.

Do not perform unrelated cleanup or refactoring unless requested.