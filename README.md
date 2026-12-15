# LoanFlow

LoanFlow is a controller-based ASP.NET Core Web API for managing loan
applications. I'm building it as a backend engineering portfolio project.

## What works today

| Request | What it does |
| --- | --- |
| `GET /api/loanApplications` | Lists loan applications. |
| `GET /api/loanApplications/{id}` | Returns one loan application. |
| `POST /api/loanApplications` | Creates a loan application. |
| `PUT /api/loanApplications/{id}` | Updates an existing loan application. |
| `DELETE /api/loanApplications/{id}` | Deletes a loan application. |

The API starts with three sample loans. Data is stored in memory and resets
when the app restarts. Swagger UI lets you browse and test the endpoints.

## Run locally

Open `LoanFlow.slnx` in Visual Studio, select the **WSL** launch profile, and
press **F5**. Open [Swagger UI](http://localhost:7777/swagger) to test the API.

## Next milestone

Add a request DTO for creating a loan. Callers will send the amount, and the
API will assign the ID and initial status.
