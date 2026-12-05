# Attestation

- Full name: Sailla Renuka
- Email: Saillarenuka1997@gmail.com
- Assignment title: Audit Log Service
- Start date: [2026-12-05]
- Submission date: [2026-12-07]

I, Sailla Renuka, attest that this submission is my own individual work, completed on my own machine and accounts, and that it honestly reflects my development process and use of AI.

I confirm that this submission is my own work.

## AI Assistance
I used ChatGPT for guidance, explanations. I reviewed and tested the code and am responsible for the final implementation.

## Testing
I tested the API using Swagger, including creating audit logs, querying, archiving, redacting, exporting, and verifying the hash chain.

## Known Test-Data Issue
A previous redaction test left record 6 with a CurrentHashMismatch. The verification endpoint reports this failure. New redactions save the payload hash and replace the payload with `[REDACTED]`.