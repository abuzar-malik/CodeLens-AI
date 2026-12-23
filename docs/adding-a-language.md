# Adding a New Language Module (Phase 2+)

CodeLens-AI is designed around `ILanguageAnalyzerModule` and `IAnalyzerRegistry` so new languages can be added without modifying `CodeReviewService` or the API controllers.

## Step-by-Step Checklist

1. **Add Static Rules**:
   - Add Semgrep YAML rules under `analyzers/semgrep/<language>/` (e.g., `analyzers/semgrep/python/`).
   - Add any language-specific tool configs under `analyzers/configs/<language>/`.

2. **Implement `ICodeAnalyzer` & `ILanguageAnalyzerModule`**:
   - Create `backend/src/CodeLensAI.Analyzers/<Language>/`:
     - `<Language>SemgrepAnalyzer.cs` (reusing `SemgrepJsonParser`)
     - `<Language>HeuristicStaticAnalyzer.cs` (optional built-in fallback checks)
     - `<Language>LanguageModule.cs` implementing `ILanguageAnalyzerModule` with `LanguageKey => "<language>"`.

3. **Register in DI (`CodeLensAI.Api/Program.cs`)**:
   - Register the analyzers and `builder.Services.AddSingleton<ILanguageAnalyzerModule, <Language>LanguageModule>();`.
   - `AnalyzerRegistry` automatically discovers all `ILanguageAnalyzerModule` registrations.

4. **Enable Language in Seed Data**:
   - Update `IsEnabled = true` and add `SampleCode` in `database/seeds/01_seed_languages.sql` and `LanguageSeedData.cs`.

5. **Add Tests**:
   - Add unit tests under `backend/tests/CodeLensAI.UnitTests/Analyzers/` and integration test cases under `backend/tests/CodeLensAI.IntegrationTests/Api/`.
