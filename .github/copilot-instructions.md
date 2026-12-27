# GitHub Copilot Instructions

## Repository overview
- This repository is an ASP.NET Core MVC application targeting .NET 11 (`net11.0`). The solution contains the `SamplePeteWebApp` web project, `SamplePeteService` data/service project, and `SamplePeteTest` MSTest project.
- Keep web concerns in `SamplePeteWebApp`, data access and CRUD services in `SamplePeteService`, and automated tests in `SamplePeteTest`.
- Employee and Project CRUD are parallel features. When changing shared behavior or a corresponding feature, check both so that date handling, API behavior, and UI conventions remain consistent.
- `SamplePeteSQL` is the Visual Studio SQL Server database project for the sample database. Its `SQL` folder contains setup scripts for `PeteDatabase` and the `tblProjects`, `tblEmployeeInfo`, and `jncProjectEmployees` tables, along with foreign keys and indexes. These files are currently included as `None` items, so treat them as standalone scripts, not SSDT schema objects; update project wiring if you intend SSDT to validate or deploy them.

## Implementation conventions
- Follow the existing C# style: file-scoped behavior is not established; use the surrounding namespace, brace, and naming patterns. Preserve existing project target frameworks and package choices unless the task requires a change.
- Use dependency injection for services and Entity Framework Core for database access. Follow existing asynchronous service methods and use `ConfigureAwait(false)` in service-layer awaits.
- Keep controllers thin: delegate CRUD operations to the relevant service. Reuse existing helpers rather than duplicating normalization or mapping logic.
- Preserve the existing MVC/Razor and jQuery/DataTables patterns for UI work. Use the existing Moment.js integration for parsing and formatting dates; avoid locale-dependent date parsing and keep calendar dates timezone-safe.
- Surface failures through the existing error/notification patterns. Do not silently hide invalid input or turn failed operations into success responses.
- Keep configuration and credentials out of source control. Use the existing configuration system and never add real secrets to `appsettings*.json`.
- For database changes, keep SQL Server schema, `SamplePeteSQL` setup scripts, EF Core entity mappings, and application configuration consistent. The SQL scripts target `PeteDatabase`; verify the active database context before creating or altering objects, and do not leave schema DDL running against `master` unintentionally.
- Keep database setup scripts safe to rerun where practical by checking for existing databases, objects, constraints, or indexes before creating them. Preserve SQL Server batch separators (`GO`) where required.
- Avoid unrelated edits, especially when files already contain uncommitted changes. Preserve their existing formatting and line endings.

## Tests and validation
- Add or update tests in `SamplePeteTest` using MSTest and the existing service-test patterns.
- For C# changes, build the narrowest affected project; run the relevant MSTest tests when behavior changes.
- For JavaScript changes, run a syntax check where available and verify affected browser behavior, including invalid input and date display/save paths.
- For SQL changes, validate the script order and target database; build the SQL project when SSDT tooling is available. Do not deploy or execute schema changes against a live database unless explicitly requested.
- Do not add test projects or dependencies unless the requested work needs them.
