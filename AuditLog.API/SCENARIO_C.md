# Scenario C: Auditing Access to Client Account Data

## Requirement
Regulators need to be able to audit access to client account data.

## Clarifying Questions
- What counts as access: viewing, searching, updating, downloading, or failed attempts?
- Which client account fields must be recorded?
- Which users and services can access the data?
- What retention period and regulatory requirements apply?
- Who is allowed to view or export audit logs?
- Should access events be recorded synchronously or asynchronously?

## Assumptions
- Record successful and failed access attempts.
- Capture the actor, client account resource, action, timestamp, and outcome.
- Do not store sensitive client data in the audit payload.
- Restrict audit-log queries and exports to authorized users.
- Retention and access-control rules require confirmation with the regulator or business owner.

## Scope
This assignment implements the audit-log service and documents these assumptions. It does not claim regulatory compliance without confirmation of the applicable requirements.

## Design and Implementation Status

The audit-log service can record access-related events using the existing audit fields:
- `actorId`: who accessed the data
- `resourceType` and `resourceId`: which client account or resource was accessed
- `eventType`: what action occurred, such as viewing or updating
- `timestamp`: when the action occurred
- `payload`: the outcome, without sensitive client data

The service supports querying and exporting these audit records.

This assignment does not implement the client-account application that generates access events, or define regulatory-specific access controls and retention rules. These details require confirmation from the business owner or regulator.