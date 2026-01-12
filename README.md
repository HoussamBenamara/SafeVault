## Security Summary

### Vulnerabilities Identified
- SQL Injection via unsafe string concatenation.
- Cross-Site Scripting (XSS) via unsanitized user input.

### Fixes Applied
- Replaced all queries with parameterized SQL statements.
- Added input validation helpers and HTML encoding for user-generated content.
- Implemented authentication with hashed passwords (bcrypt).
- Added role-based authorization (RBAC) for admin vs. user access.

### Copilot Assistance
- Generated secure input validation functions.
- Suggested parameterized query patterns.
- Helped scaffold authentication & authorization code.
- Assisted in writing NUnit tests simulating SQL injection and XSS attacks.
