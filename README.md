# SCM-4209 – Equipment Rental & Rental Credits System

## 1. Project Overview

This project implements an Equipment Rental and Rental Credits Management System using two independent microservices.

- **RentalService:** Manages rental transactions and exposes REST API, SOAP, and WebSocket endpoints.
- **CreditsService:** Manages resource credit capacity and exposes a gRPC service.

The RentalService communicates with CreditsService through gRPC to reserve, adjust, release, and retrieve available credits.

## 2. Student and Project Information

- Project Name: SCM-4209
- Assignment Number (N): 4209
- Namespace: `scm-4209`
- GitHub Repository: https://github.com/nervanaayman/SCM-4209

## 3. Business Rules

The system uses the following initial resource capacities:

| Resource ID | Initial Credits |
|---|---:|
| 4209-R1 | 4229 |
| 4209-R2 | 4234 |
| 4209-R3 | 4239 |

Total rental credits are calculated using:

`Total Credits = Quantity × Days`

Rules:
- Quantity must be greater than zero.
- Rental duration must be between 1 and 4 days.
- The requested resource must exist.
- Reservations must not exceed available credits.
- Released reservations cannot be released twice.

## 4. Technologies Used

- C# and .NET 10
- ASP.NET Core Web API
- REST API and Swagger / OpenAPI
- gRPC and Protocol Buffers
- SOAP 1.1 and WSDL using SoapCore
- WebSocket
- JWT Authentication and Role-Based Authorization
- Docker and Docker Desktop
- Kubernetes and kubectl
- Jenkins Pipeline
- Git and GitHub
- Postman
- xUnit Testing

## 5. Project Structure

```text
SCM-4209/
├── RentalService/
├── CreditsService/
├── GrpcTestClient/
├── SCM4209.Tests/
├── Kubernetes/
├── Screenshots/
├── Jenkinsfile
├── assignment-config.json
└── README.md
```

## 6. Running the Project Locally

### Prerequisites

Install:
- .NET 10 SDK
- Docker Desktop (for container deployment)
- Kubernetes and kubectl (for Kubernetes deployment)
- Git

### Configure JWT Secret

The JWT signing key must be stored securely and must not be committed to GitHub.

From the RentalService directory:

```powershell
dotnet user-secrets init
dotnet user-secrets set "Jwt:Key" "YOUR_SECRET_KEY"
```

Replace `YOUR_SECRET_KEY` with your own secret key. Do not put the actual key in this README.

### Run CreditsService

Open a terminal:

```powershell
dotnet run --project CreditsService
```

Ports:
- HTTP test endpoint: 5102
- gRPC: 5103

### Run RentalService

Open another terminal:

```powershell
dotnet run --project RentalService
```

RentalService runs on:

`http://localhost:5202`

Swagger UI:

`http://localhost:5202/swagger/index.html`

## 7. Authentication

The system uses JWT access tokens.

Demo accounts:

| Username | Password | Role |
|---|---|---|
| admin | admin123 | Admin |
| user | user123 | User |

Login endpoint:

`POST /api/auth/login`

Authorization rules:
- Valid JWT is required for protected rental endpoints.
- PUT and DELETE operations require the Admin role.
- Missing or invalid tokens are rejected.
- A valid non-admin user receives HTTP 403 for admin-only operations.

## 8. API Endpoints

### REST API

Base URL: `http://localhost:5202`

| Method | Endpoint | Description |
|---|---|---|
| POST | /api/auth/login | Login and obtain JWT |
| GET | /api/rentals | Get all rentals |
| POST | /api/rentals | Create rental |
| GET | /api/rentals/{id} | Get rental by ID |
| PUT | /api/rentals/{id} | Update rental (Admin) |
| DELETE | /api/rentals/{id} | Cancel rental (Admin) |

### gRPC

CreditsService exposes:
- Reserve
- Adjust
- Release
- GetAvailability

Protocol contract:

`CreditsService/Protos/credits.proto`

### SOAP

Endpoint:

`http://localhost:5202/AvailabilityService.svc`

WSDL:

`http://localhost:5202/AvailabilityService.svc?wsdl`

Operation: `GetAvailability`

### WebSocket

Endpoint:

`ws://localhost:5202/ws`

Clients can subscribe to resource updates and receive notifications after successful rental operations.

## 9. Automated Tests

Run the test project from the root directory:

```powershell
dotnet test SCM4209.Tests/SCM4209.Tests.csproj
```

The automated test suite covers the implemented application functionality, including business rules, API behavior, and service integration.

Latest successful Jenkins test execution:

- Passed: 16
- Failed: 0

## 10. Docker Deployment

Build the service images:

```powershell
docker build -t scm4209-creditsservice:v1 ./CreditsService
docker build -t scm4209-rentalservice:v1 ./RentalService
```

The containers communicate through a Docker network. RentalService uses the CreditsService gRPC address:

`http://creditsservice:5103`

The JWT signing key and other sensitive configuration must be supplied through environment variables or secure configuration, not hardcoded into images.

## 11. Kubernetes Deployment

The Kubernetes manifests are located in the `Kubernetes` directory.

Apply the namespace and deployments:

```powershell
kubectl apply -f Kubernetes/namespace.yaml
kubectl apply -f Kubernetes/
```

Check deployment status:

```powershell
kubectl get deployments -n scm-4209
kubectl get pods -n scm-4209
kubectl get services -n scm-4209
kubectl get secrets -n scm-4209
```

The JWT secret is created separately using Kubernetes Secret and must not be committed as a plaintext secret file.

For local testing, port forwarding can be used:

```powershell
kubectl port-forward service/rentalservice 5202:5202 -n scm-4209
```

## 12. Jenkins CI/CD Pipeline

The project includes a `Jenkinsfile` defining the automated pipeline.

The pipeline performs:
1. Checkout source code from GitHub.
2. Restore .NET dependencies.
3. Build the solution.
4. Run automated tests.
5. Build Docker images.
6. Deploy the services to the configured Kubernetes cluster.
7. Verify deployment rollout status.

The pipeline must run on an agent configured with .NET, Docker, kubectl, and secure access to the target Kubernetes cluster.

## 13. Screenshots and Demonstration

Screenshots are organized under the `Screenshots` directory by task:

- Task1_REST
- Task2_gRPC
- Task3_SOAP
- Task4_WebSocket
- Task5_Security
- Task6_Docker
- Task6_Kubernetes
- Task7_Testing

These screenshots provide evidence of API operations, service communication, security, containerization, Kubernetes deployment, and testing.

## 14. Security Notes

- Never commit JWT signing keys, access tokens, GitHub tokens, or Kubernetes credentials.
- Use secure configuration for secrets.
- Keep administrative Jenkins access protected.
- Internal service communication should remain restricted to the intended environment.
- Do not expose development services publicly without appropriate security controls.