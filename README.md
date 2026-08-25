# CRN Technical Assessment - RESTful Product API

## Stack
.NET 8, ASP.NET Core Web API, SQL Server, EF Core, JWT + refresh tokens, Swagger, Docker, xUnit.

## Run locally
1. Open `CRNTechnicalAssessment.sln` in Visual Studio 2022.
2. Restore NuGet packages and build.
3. Run the `API` project.
4. Open `/swagger`.
5. Login with `admin` / `Admin@123`.
6. Copy the `accessToken`, click Swagger **Authorize**, enter `Bearer <token>`.
7. Use Product CRUD endpoints.

Default LocalDB connection:
`(localdb)\\MSSQLLocalDB`, database `CRNTechnicalAssessmentDb`.

For a SQL Server instance, update `src/API/appsettings.json`.

## Endpoints
- POST `/api/v1/auth/login`
- GET `/api/v1/products?page=1&pageSize=20`
- GET `/api/v1/products/{id}`
- POST `/api/v1/products`
- PUT `/api/v1/products/{id}`
- DELETE `/api/v1/products/{id}`

## Sample login
```json
{"username":"admin","password":"Admin@123"}
```

## Submission
Create a public GitHub repository, push the complete solution, run it locally, and include a screenshot of Swagger running plus successful login/product requests.

> For production, move JWT secrets and database credentials to environment variables/secret storage and add a dedicated refresh-token endpoint with rotation/revocation policy.


## If Visual Studio shows "Metadata file could not be found"
Close Visual Studio, delete all `bin` and `obj` folders under `src` and `tests`, reopen the solution, run Restore NuGet Packages, then Rebuild Solution. The metadata errors are secondary errors caused by an earlier project compile failure.
