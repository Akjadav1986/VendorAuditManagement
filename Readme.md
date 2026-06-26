# Vendor Audit Management Tool

A small AI-assisted Vendor Audit Management app built.

## What this app does

- Lists seeded vendors.
- Opens a vendor and shows audit findings.
- Adds new vendors.
- Adds new audit findings.
- Generates an AI-style vendor audit summary with a suggested Low / Medium / High risk rating and reasoning.

## Tech stack

- Backend: ASP.NET Core .NET 8 Web API with API Controllers
- Frontend: React + Vite
- Persistence: In-memory repository with a clear `IVendorRepository`
- AI: Stubbed AI assistant behind `IAiAuditAssistant`

## Run instructions

### Backend

```bash
cd backend/VendorAudit.Api
dotnet restore
dotnet run
```

Backend runs on:
Swagger:

```text
http://localhost:5086/swagger
```

### Frontend

```bash
cd frontend
npm install
npm run dev
```

Frontend runs on:

```text
http://localhost:5173
```

## API endpoints

| Method | Endpoint | Purpose |
|---|---|---|
| GET | `/api/vendors` | List vendors |
| GET | `/api/vendors/{vendorId}` | Get vendor details with findings |
| POST | `/api/vendors` | Add vendor |
| PUT | `/api/vendors/{vendorId}` | Update vendor |
| DELETE | `/api/vendors/{vendorId}` | Delete vendor |
| GET | `/api/vendors/{vendorId}/findings` | List vendor findings |
| POST | `/api/vendors/{vendorId}/findings` | Add finding |
| PUT | `/api/vendors/{vendorId}/findings/{findingId}` | Update finding |
| DELETE | `/api/vendors/{vendorId}/findings/{findingId}` | Delete finding |
| POST | `/api/vendors/{vendorId}/ai-summary` | Generate summary and risk rating |

## Risk rating logic

The `StubAiAuditAssistant` uses this simple scoring model:

- Critical = 5 points
- High = 4 points
- Medium = 2 points
- Low = 1 point
- Open findings use full weight
- In-progress findings use 70% weight
- Closed findings use 20% weight
- Unresolved findings older than 45 days get a small extra score

Rules:

- High risk: score >= 9 or at least 2 unresolved High/Critical findings
- Medium risk: score >= 4.5 or at least 1 unresolved High/Critical finding
- Low risk: everything else

## What I verified by hand

- Frontend production build was verified with `npm run build`.
- Backend project structure was manually reviewed; final runtime verification should be done on a machine with .NET 8 SDK installed.

- Vendor list loads from the seeded repository.
- Vendor detail screen opens and shows related findings.
- Adding a vendor updates the vendor list.
- Adding a finding updates the selected vendor.
- AI summary uses only the selected vendor's findings and returns risk rating, summary, reasoning, key findings, and recommended actions.
