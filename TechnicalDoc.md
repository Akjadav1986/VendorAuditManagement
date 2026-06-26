# Vendor Audit Management Tool — Explanation

## 1. What is the coding task?

In this coding task, we need to build a Vendor Audit Management tool. Auditors track vendors and record audit findings for each vendor. Then the AI assist feature reads the vendor's findings, provides a summary, and suggests a Low / Medium / High risk rating.

## 2. What solution did I build?

I built an end-to-end working app. The backend is built with ASP.NET Core .NET 8 Web API using the Controller pattern, and the frontend is built with React + Vite. For data, I used an in-memory repository because the coding task is time-boxed to 2 hours. However, I created a repository interface, so SQL Server or SQLite can be added easily in the future.

## 3. What is the main flow?

The user can view the list of vendors on the frontend. Then the user can open a vendor. After opening a vendor, its audit findings are displayed in a table. The user can add a new vendor and add a new audit finding for the selected vendor. When the user clicks the Generate AI Summary button, the backend takes the selected vendor's findings and returns a summary, risk rating, reasoning, key findings, and recommended actions.

## 4. What is the backend architecture?

The backend has Controllers, Models, DTOs, Repository, and Service layers. 

`VendorsController` handles API endpoints. 

The Models contain the `Vendor` and `AuditFinding` classes. 

DTOs are used for API request and response objects. 

`IVendorRepository` is the data access boundary. 

`InMemoryVendorRepository` currently stores data in memory. 

`IAiAuditAssistant` is the AI boundary, and `StubAiAuditAssistant` returns a deterministic AI-style response.

## 5. Explain the Vendor model

The Vendor model contains Id, Name, Category, Owner, CreatedAtUtc, and a Findings list. One vendor can have multiple audit findings. So, there is a one-to-many relationship between Vendor and AuditFinding.

## 6. Explain the AuditFinding model

AuditFinding contains Id, VendorId, Severity, Status, Notes, and FindingDate. Severity can be Low, Medium, High, or Critical. Status can be Open, InProgress, or Closed. The Notes field contains the actual audit observation for the finding.

## 7. What are the API endpoints?

`GET /api/vendors` returns the vendor list. 

`GET /api/vendors/{id}` returns the selected vendor details. 

`POST /api/vendors` adds a new vendor. 

`POST /api/vendors/{id}/findings` adds a finding for the selected vendor. 

`POST /api/vendors/{id}/ai-summary` generates an AI summary for the selected vendor.

## 8. What does the AI summary actually do?

Currently, there is no real OpenAI API call. The coding task allows LLM calls to be stubbed behind an interface if there is no API key. So, I created the `IAiAuditAssistant` interface and the `StubAiAuditAssistant` service. This service calculates a score from the vendor's real findings and returns a risk rating. So the response is not just canned text; it is grounded in the vendor data.

## 9. What is the risk rating logic?

A Critical finding gets 5 points, High gets 4 points, Medium gets 2 points, and Low gets 1 point. An Open finding takes full weight. An InProgress finding takes 70% weight. A Closed finding takes 20% weight. If a finding is older than 45 days and is not closed, extra risk is added. If the score is high or there are multiple unresolved High/Critical findings, the result becomes High risk.

## 10. How are Low / Medium / High decided?

If the total score is 9 or higher, or if there are 2 or more unresolved High/Critical findings, the risk is High. If the score is 4.5 or higher, or if there is 1 unresolved High/Critical finding, the risk is Medium. Otherwise, the risk is Low.

## 11. How does the frontend work?

In the React frontend, the vendor list is on the left side, and vendor details are on the right side. When the user selects a vendor, an API call is made and the findings are loaded. The Generate AI Summary button calls the API. After the response is received, the summary card displays the risk rating, summary, reasoning, key findings, and recommendations.

## 12. Why did I not use SQL Server?

The coding task allows SQL Server, SQLite, or in-memory data if the repository boundary is clear. In a 2-hour window, a smaller working solution is better. Therefore, I selected in-memory data. However, because I used the `IVendorRepository` interface, an EF Core + SQL Server repository can be added later without changing the API endpoints.

## 13. What should I explain about Security/PII awareness?

Audit findings can contain sensitive data. In production, authentication, role-based authorization, vendor-level access control, HTTPS, encryption at rest, audit logs, and PII minimization should be added. Before sending data to an external LLM, sensitive notes may need to be redacted.

## 14. How should I explain this in the interview?

I would say: “In this coding task, I kept the main flow solid: vendor list, vendor details, findings, and AI summary. I created repository and AI service interfaces to keep the architecture clean. I used in-memory data for the time-boxed task, but SQL Server can be easily replaced later. The AI summary is a deterministic stub, but it calculates risk from actual findings, so the output is grounded.”

## 15. Demo script

First, run the backend and open Swagger. Then run the frontend. Show the vendor list. Open the BridgePay Processing vendor. Show its Critical and High open findings. Click Generate AI Summary. The result is High risk because there are unresolved Critical/High findings. Then add a new finding and generate the summary again to show that when the data changes, the AI summary also changes.

## 16. What would I do with another 2 hours?

I would add EF Core + SQL Server persistence. I would add unit tests. I would add the full edit/delete UI. I would add authentication and authorization. I would add real Azure OpenAI/OpenAI integration, but I would keep the same `IAiAuditAssistant` interface.
