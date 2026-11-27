# Dalil Academy LMS - Enrollment Payments with PayPal Sandbox

An ASP.NET Core Web API built with Onion Architecture (`Core`, `Infra`, `API`) and PostgreSQL, extended with PayPal Sandbox integration for course enrollment payments.

## Prerequisites
- .NET 10 SDK
- PostgreSQL
- PayPal Developer Sandbox Account

## Setup & Running Instructions

### 1. Configure User Secrets
Navigate to the API project folder (`Dalil AcademyApi`) and set your sensitive credentials using .NET User Secrets:

cd "Dalil AcademyApi"
dotnet user-secrets init
dotnet user-secrets set "Jwt:Key" "YOUR_STRONG_JWT_SECRET_KEY_HERE"
dotnet user-secrets set "PayPal:ClientId" "YOUR_PAYPAL_SANDBOX_CLIENT_ID"
dotnet user-secrets set "PayPal:Secret" "YOUR_PAYPAL_SANDBOX_SECRET"


### 2. Update Database Connection & PayPal Settings
Verify `appsettings.json` in `Dalil AcademyApi` contains:
- `ConnectionStrings:DefaultConnection` pointing to your PostgreSQL instance.
- `PayPal:BaseUrl` set to `https://paypal.com`
- `PayPal:ReturnUrl` set to your local Swagger URL (e.g. `https://localhost:7248/swagger/index.html`)
- `PayPal:JodToUsdRate` set to `1.41`

### 3. Apply EF Core Migrations
Run the following command to create the database tables (`Enrollments` with status, `Payments`, etc.) and seed initial data:

-Add-Migration "new_migration"
-Update-Database


### 4. Run the Application

Open Swagger UI in your browser at `https://localhost:7248/swagger/index.html`.

## New Endpoints Summary
- `GET /api/courses/{courseId}/students` (Admin) — Lists paid students enrolled in a course.
- `POST /api/enrollments/{id}/pay` (Admin) — Creates a PayPal order and returns the `approvalUrl`.
- `POST /api/enrollments/{id}/capture` (Admin) — Captures the approved PayPal order and marks the enrollment as `Paid`.

## Implemented Bonus Feature
- **Course Capacity (`MaxStudents`)**: 
Added optional `MaxStudents` property to `Course`.
Enrolling a new student when the number of `Paid` enrollments reaches `MaxStudents` returns `409 Conflict`.
