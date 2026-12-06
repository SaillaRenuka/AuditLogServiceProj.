
# Scenario C: Auditing Access to Client Account Data

## Requirement

Regulators need to be able to audit access to client account data and determine who accessed which resource, what action was performed, when it occurred, and whether the action succeeded or failed.

## Clarifying Questions

- What activities count as access: viewing, searching, updating, downloading, or failed attempts?
- Which client account fields or resource identifiers must be recorded?
- Which users and services are permitted to access client account data?
- What retention period and regulatory requirements apply?
- Who is authorized to view, search, and export audit logs?
- Should access events be recorded synchronously or asynchronously?
- Are there specific requirements for protecting audit records from alteration or unauthorized access?

## Assumptions

- Both successful and failed access attempts should be recorded.
- Each event should capture the actor, resource, action, timestamp, and outcome.
- Sensitive client data should not be stored in the audit payload.
- Audit-log queries and exports should be restricted to authorized users.
- Retention, access-control, and regulatory requirements must be confirmed with the business owner or regulator.

## Scope

This assignment implements an audit-log service and documents the assumptions above. It does not claim regulatory compliance because the applicable regulatory requirements have not been confirmed.

The client-account application that generates access events is outside the scope of this assignment.

## Design and Implementation Status

The audit-log service can store access-related events using the existing audit fields:

- `actorId`: identifies the user or service performing the action.
- `resourceType` and `resourceId`: identify the client account or other resource involved.
- `eventType`: identifies the action, such as viewing or updating.
- `timestamp`: records when the event occurred.
- `payload`: can contain the outcome or other non-sensitive details, but should not contain sensitive client data.

The service supports querying and exporting audit records. The existing audit-log API can therefore be used to store and retrieve access-related events when a calling application submits them.

## Limitations and Follow-up

- The client-account application that detects and submits access events is not implemented in this assignment.
- The service does not independently determine whether a user is authorized to access a client account; authorization must be enforced by the calling application and the service’s access-control configuration.
- Regulatory-specific retention periods, access permissions, and event definitions have not been finalized.
- The implementation does not claim compliance with a specific regulation until those requirements are confirmed and validated.

## Conclusion

The audit-log service provides a foundation for recording and reviewing client-account access events. The business owner or regulator must confirm the required event coverage, retention rules, and access controls before the solution can be assessed for regulatory compliance.
