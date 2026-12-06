# Final Engineering Summary

## Plan and Implementation

I implemented an Audit Log Service using a layered .NET solution:
- **Domain:** Audit log entity and domain behavior.
- **Application:** Audit log operations and business logic.
- **Infrastructure:** Database access and persistence.
- **API:** HTTP endpoints for creating, querying, verifying, archiving, redacting, and exporting audit logs.
Angular UI: Added an Angular frontend to create and view audit records, refresh the record list, archive and redact records, export audit logs, and verify the audit chain.
 UI pagination: Added pagination to the audit-record table, with Previous/Next controls.




## Key Decisions

- Audit records are linked using a SHA-256 hash chain.
- The service generates timestamps in UTC.
- Query results support filters and pagination.
- Archiving marks records without deleting them.
- Redaction replaces the payload with `[REDACTED]` and preserves its payload hash.
- Export includes matching records and chain records for verification context.

## Validation

I tested the API using Swagger, including creating, querying, archiving, redacting, exporting, and verifying records.I also tested the Angular UI for creating and displaying audit records and navigating between pages.

The current test database has a known `CurrentHashMismatch` at record 6 from an earlier tampering test. Verification reports this failure; the database has not been reset.

## Assumptions and Limitations

The Angular UI is a demonstration interface for interacting with the API; the API remains responsible for validation and business logic.

- Server-generated UTC timestamps are used.
- The retention period is configurable.
- Archiving marks records in the database; it does not move them to separate archive storage.
- Independent verification of an exported bundle by a separate recipient has not yet been implemented or tested.
- Scenario C is documented with assumptions and scope; regulatory-specific requirements need confirmation.

## AI Assistance

I used ChatGPT for requirement understanding, explanations, and debugging guidance. I reviewed and tested the implementation and am responsible for the submitted work.