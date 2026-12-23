# CodeLens-AI API Specification

Base URL (local development): `http://localhost:5000/api`

## Endpoints

### 1. Health Check
- `GET /api/health`
- **200 OK**: Returns service status and active analyzer language keys.

### 2. List Supported Languages
- `GET /api/languages`
- **200 OK**: Returns all configured languages (`isEnabled: true` for Java in Phase 1; `isEnabled: false` for Phase 2 planned languages).

### 3. Submit Code for Review
- `POST /api/reviews`
- **Request Body**:
```json
{
  "languageKey": "java",
  "fileName": "UserRepository.java",
  "sourceCode": "public class UserRepository { ... }"
}
```
- **201 Created**: Returns full `ReviewReportResponseDto` including `id`, `overallScore`, `summary`, `status`, `warnings`, and `issues[]` (with `ruleId`, `sourceTool`, `category`, `severity`, `title`, `message`, `explanation`, `fixSuggestion`, `improvedCodeExample`, `lineStart`, `lineEnd`, `codeSnippet`).
- **400 Bad Request**: RFC 7807 `ProblemDetails` when language is disabled/unsupported or source code validation fails.

### 4. List Saved Reviews (History)
- `GET /api/reviews?page=1&pageSize=20&languageKey=java&search=User`
- **200 OK**: Returns `PagedReviewsResponseDto` with summary items.

### 5. Retrieve Saved Review Report
- `GET /api/reviews/{id}`
- **200 OK**: Returns `ReviewReportResponseDto`.
- **404 Not Found**: Review ID does not exist.

### 6. Delete Saved Review
- `DELETE /api/reviews/{id}`
- **204 No Content**: Review and its child `ReviewIssues` deleted.
- **404 Not Found**: Review ID does not exist.
