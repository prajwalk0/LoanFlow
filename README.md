# LoanFlow

LoanFlow is a controller-based ASP.NET Core Web API for managing loan
applications. I'm building it as a backend engineering portfolio project.

## What works today

- `GET /Controller` returns three sample loan applications as JSON.
- Swagger UI lets you browse and test the API from your browser.
- The sample loans are stored in memory.

## Run locally

Open `LoanFlow.slnx` in Visual Studio, select the WSL launch profile,
and press F5. Open http://localhost:7777/swagger to test the API.

## Next milestone

Add an endpoint that returns one loan application by ID.
