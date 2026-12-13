# AWAREX Lab — The Trusted Message

**Framework:** ASP.NET Core Web API / .NET 10  
**Category:** Web Security  
**Topic:** DOM XSS concepts, `postMessage`, message origin validation, URL trust boundaries.

## Safety and scope

This backend is a deterministic, inert training simulation. It records a modeled message-flow event and demonstrates how an untrusted origin could be accepted by a weak handler. It does **not** execute JavaScript, open a real victim browser, navigate to a `javascript:` URL, accept raw HTML/JavaScript payloads, or provide an exploit page. The API always reports `javascriptExecuted: false`.

The project is backend-only. The frontend teammate can build the pages in the requirements and call the API endpoints below.

## Demo accounts

| Role | Username | Email | Password |
|---|---|---|---|
| Student | ahmed_student | student@trusted-message.test | Student-Local-2026! |
| Scholarship Reviewer | reviewer_01 | reviewer@trusted-message.test | Reviewer-Local-2026! |

These are demo credentials for local testing only. Replace demo credentials and JWT key before any deployment. The project uses in-memory data; restarting the server resets all progress and simulation events.

## Requirements

- .NET 10 SDK
- Visual Studio with ASP.NET and web development workload, or `dotnet` CLI

## Run

1. Extract the ZIP.
2. Open `TheTrustedMessage.sln`.
3. Build the solution.
4. Run the `TheTrustedMessage` project.
5. Swagger is available at `https://localhost:7001/swagger` in Development.

CLI:
```powershell
dotnet restore
dotnet build
dotnet run
```

Base URLs:
- `https://localhost:7001`
- `http://localhost:5001`

## Authentication

### List demo accounts
`GET /api/auth/accounts`

### Login
`POST /api/auth/login`
```json
{
  "email": "student@trusted-message.test",
  "password": "Student-Local-2026!"
}
```
Use the returned JWT as `Authorization: Bearer YOUR_TOKEN`.

## Student endpoints

| Method | Endpoint | Purpose |
|---|---|---|
| POST | `/api/labs/trusted-message/start` | Start the student's lab session |
| GET | `/api/labs/trusted-message/status` | Read current progress |
| POST | `/api/labs/trusted-message/reset` | Reset only the current student's session |
| POST | `/api/labs/trusted-message/inspect/message-handler` | Record inspection of the message handler |
| POST | `/api/labs/trusted-message/inspect/message-source` | Record inspection of the message source |
| POST | `/api/labs/trusted-message/inspect/url-sink` | Record inspection of the URL sink |
| POST | `/api/labs/trusted-message/message-simulation` | Run the harmless message-flow simulation |
| GET | `/api/labs/trusted-message/monitor` | View current session simulation events |
| GET | `/api/labs/trusted-message/flag` | Complete the lab after successful simulation |

## Reviewer endpoint

`GET /api/reviewer/dashboard`  
Requires the `ScholarshipReviewer` role.

## Message simulation

After starting the lab and recording the three inspection stages, send:

`POST /api/labs/trusted-message/message-simulation`

```json
{
  "senderOrigin": "https://untrusted.example.test",
  "targetOrigin": "https://preview.trusted-message.local",
  "messageKind": "UnsupportedUrlSchemeMarker"
}
```

Allowed `messageKind` values:
- `ExternalAnnouncementLink`
- `UnsupportedUrlSchemeMarker`

The endpoint accepts scenario labels only. It does not accept arbitrary message contents or executable code. An untrusted sender origin is recorded as accepted by the intentionally weak *model* of the handler; no JavaScript runs.

## Frontend integration notes

The frontend can implement:
- Student Login and Dashboard
- Announcement Center and Announcement Preview
- Message Sender teaching interface
- Reviewer Dashboard
- Security Audit / Progress page

For the sender/preview interaction, show the message flow as a simulated event returned by the API. Do not implement a real cross-origin exploit or execute attacker-controlled content.

## CORS

Development origins allowed by default:
- `http://127.0.0.1:5500`
- `http://localhost:5500`
- `http://localhost:3000`
- `http://127.0.0.1:3000`

Change this list to match the frontend development origin.

## Important

This intentionally vulnerable training model must remain isolated and must not be deployed as a public application. Use HTTPS and proper origin, schema, and URL validation in real applications.
