

# Scenario B — Retention, Redaction, and Export

## Requirement

The service must support retention or archiving, redact sensitive payload data while preserving integrity verification, and export audit records in a form that can be independently checked.

## Retention and Archiving

The service uses a configurable retention period (`AuditRetention:RetentionDays`).

- The archive endpoint marks a record as archived and records the archive time.
- The archive-expired endpoint archives records older than the configured cutoff.
- Archiving does not delete the record.
- Archived records remain included in hash-chain verification.

## Redaction

The redaction endpoint replaces the payload with `[REDACTED]` and preserves the original payload hash.

This allows the record to remain in the audit chain without retaining the original payload. The record is marked as redacted, and the service prevents redacting an already-redacted record.

The current test database has a known integrity failure at record 6, so the full chain does not currently verify successfully.

## Export

The export endpoint can filter records, including by actor or resource.

The export bundle contains:
- The matching records.
- Chain records needed to provide chain context.
- Verification information.
- The hash algorithm used.

## Validation

The API was tested using Swagger to archive records, redact payloads, export filtered records, and verify the chain.

The current test database has a known `CurrentHashMismatch` at record 6 from an earlier tampering test. Export verification therefore reports that existing failure.

## Limitations

- The export includes chain records and verification information, but independent verification by a separate recipient has not yet been implemented or tested.
- Archiving marks records as archived; it does not move them to separate storage.
- The current test database contains the documented integrity failure at record 6.

