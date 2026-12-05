## Testing Notes

- A previous redaction test left record 6 with a `CurrentHashMismatch`.
- The verification endpoint correctly reports the first failing record.
- New redactions save the original payload hash and preserve the payload as `[REDACTED]`.

## Scenario C

- Scenario C assumptions and clarifying questions: [SCENARIO_C.md](SCENARIO_C.md)

## How to Run

1. Open `AuditLog.API.sln` in Visual Studio.
2. Configure the SQL Server connection string in `AuditLog.API/appsettings.json`.
3. Apply the database migrations if they have not been applied.
4. Set `AuditLog.API` as the startup project.
5. Run the project. Swagger should open in the browser.