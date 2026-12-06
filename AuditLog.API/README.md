## Testing Notes

- A previous redaction test left record 6 with a `CurrentHashMismatch`.
- The verification endpoint correctly reports the first failing record.
- New redactions save the original payload hash and preserve the payload as `[REDACTED]`.

## Scenario C

- Scenario C assumptions and clarifying questions: [SCENARIO_C.md](SCENARIO_C.md)


## How to Run

### Run the API
1. Open `AuditLog.API.sln` in Visual Studio.
2. Configure the SQL Server connection string in `AuditLog.API/appsettings.json`.
3. Apply the database migrations if they have not been applied.
4. Set `AuditLog.API` as the startup project.
5. Run the API. Swagger should open in the browser.

### Run the Angular UI
1. Open a terminal in the `auditlog-ui` folder.
2. Run `npm install` if the dependencies have not been installed.
3. Run `npm start` or `ng serve`.
4. Open `http://localhost:4200` in the browser.

Ensure the API is running before using the Angular UI.

