# Project memory

## Product intent & audience

- Quizora: C# console application (`.NET`), runs via `dotnet run` from the `AppQuiz` folder; user works in VS Code terminal.
- Core features: user registration/login, quizzes, flashcards, profile management, admin screen (manage users & quizzes).
- Target users include students (quiz attempts record the taker's username and max score) and admins.

## Brand personality & voice

- App branded "Quizora"; console menu presents options like Register, Login, Exit.

## Visual design & UX direction

- Console-only UI: menu-driven text interface; no npm/web assets (npm errors in terminal are from a leftover JS setup step and can be ignored).
- Views are text prompts; registration collects name, username, age, email, and role.

## Decisions, constraints & rationale

- All code lives in the global namespace — no `Quizora` namespace; Program.cs references were removed accordingly (with a missing `MainController` argument fixed).
- Duplicate type definitions were consolidated: a single consistent `QuizStatus` enum and deck/quiz visibility type exist.
- Empty `AccountView.cs` was implemented to satisfy `AccountController` usage.
- Services were extended to match controllers rather than removing callers: `UserService` gained `AddUser`/`DeleteUser`; `QuizService` gained `GetAllQuizzes` and a simpler `DeleteQuiz` overload.
- `QuizAttempt` includes `StudentUsername` and `MaxScore` as services expect.
- Fixed a flashcard-flow bug where a deck object was assigned where a bool was expected, and a `User` construction missing the required role argument.
- Namespace layout: `AppQuiz.Models` doesn't exist directly — enums live in `AppQuiz.Models.Enums`; `AppData` references were corrected.
- Build is currently clean: no errors or warnings.

## Open questions & assumptions

- Assumed admin functionality (user/quiz management) should live in the admin view as controllers expect; confirm intended admin workflow.
- Whether decks/quizzes visibility model (single consolidated type) matches original intent is unverified.
- Leftover JavaScript setup step (npm) may warrant removal from project config.