### How Copilot helped

- Generated `Program.cs`, DI setup, and Swagger wiring.  
- Proposed `User` properties with validation attributes.  
- Created `IUserRepository` and thread‑safe in‑memory implementation.  
- Produced CRUD actions with routes and HTTP patterns.  
- Added `ModelState` checks and ID mismatch handling.
- Helped fixing non-nullable property warnings by suggesting the C# `required` modifier for model properties.

#### Debugging

Added a global exception handler middleware and add email validation error message

#### Middleware Integration
  - Suggested replacing custom logging with **ASP.NET Core’s built‑in HTTP Logging Middleware**, configured to capture **HTTP method, request path, and response status code** for auditing.
  - Implemented a **simple token‑based authentication middleware** using a static token (`dev-test-token`) with a custom header (`X-Auth-Token`), returning `401 Unauthorized` for invalid or missing tokens.
  - Guided correct **pipeline ordering**: error handling first, authentication second, logging last — ensuring performance, security, and consistent error capture.
  - Guided integration of Swagger security definition