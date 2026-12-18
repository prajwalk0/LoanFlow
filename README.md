# LoanFlow

LoanFlow is a controller-based ASP.NET Core Web API for managing loan
applications. I'm building it as a backend engineering portfolio project.

The API uses .NET 10, Entity Framework Core, and PostgreSQL through Npgsql.
Loan applications are stored in PostgreSQL and survive API restarts. Swagger UI
lets you browse and test the endpoints.

## API endpoints

| Request | What it does |
| --- | --- |
| `GET /api/loanApplications` | Lists loan applications. |
| `GET /api/loanApplications/{id}` | Returns one loan application or `404 Not Found`. |
| `POST /api/loanApplications` | Creates a loan and returns `201 Created` with its URL in the `Location` header. |
| `POST /api/loanApplications/{id}/submit` | Moves a draft loan to Submitted and returns `204 No Content`. Returns `404 Not Found` for an unknown ID or `409 Conflict` if the loan is not a draft. |
| `PUT /api/loanApplications/{id}` | Updates an existing loan's amount and status. |
| `DELETE /api/loanApplications/{id}` | Deletes an existing loan. |

To create a loan, send a positive amount. The API returns `400 Bad Request`
for zero or negative amounts. PostgreSQL generates the ID. The status defaults
to `Draft` when omitted from the request. The create and update endpoints
currently accept a status in the request body.

```json
{ "amount": 26000 }
```

## Run locally

1. Install the .NET 10 SDK and create a PostgreSQL database called `loanflow`.
   The database must be reachable from wherever the API runs.
2. From the solution root, change into the `LoanFlow` API project folder.
   In that environment, set `ConnectionStrings:LoanFlow` using .NET user secrets.
   Use the host, port, database name, username, and password for your PostgreSQL
   instance. If PostgreSQL runs on Windows and the API runs in WSL, use a host
   address reachable from WSL. Store credentials outside the repository.
3. Install the EF Core CLI if it isn't installed, then apply the migration:

   ```bash
   dotnet tool install --global dotnet-ef --version 10.0.15
   dotnet ef database update -- --environment Development
   ```

   The initial migration creates the `LoanApplications` table.
4. Open `LoanFlow.slnx` in Visual Studio, select the **WSL** launch profile, and
   press **F5**. Open [Swagger UI](http://localhost:7777/swagger) to test the API.

To check persistence, create a loan in Swagger, note the ID, and restart the
API. Fetch the same ID and confirm the loan is still there.

## License

[MIT](LICENSE)
