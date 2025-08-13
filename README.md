
# agenticai

This repository contains a .NET 9.0 solution for an AI-driven console application, a web API, a React web UI, and associated test suites.

## Project Structure

```mermaid
graph TD
    A[agenticai.sln] --> B[agenticai.app]
    A --> C[agenticai.web]
    A --> D[agenticai.tests]
    A --> E[agenticai.web.tests]
    F[agenticai.webui] --> C
    C --> B
    E --> C
```

```
agenticai.sln                # Solution file
LICENSE                      # MIT License
README.md                    # Project documentation
.gitignore                   # Git ignore rules for C#
Dockerfile                   # Docker build file for the app
agenticai.web/Dockerfile     # Docker build file for the web API
agenticai.webui/Dockerfile   # Docker build file for the React web UI
.dockerignore                # Docker ignore rules
.github/workflows/
  └─ docker-image.yml        # GitHub Actions CI/CD workflow
appsettings.json             # Configuration and secrets (e.g., Azure OpenAI API Key)
docker-compose.yml           # Docker Compose for local dev/test

agenticai.app/               # Main console application
  └─ agenticai.app.csproj

agenticai.web/               # ASP.NET Core Web API
  └─ agenticai.web.csproj
  └─ Controllers/OpenAIController.cs
  └─ Dockerfile

agenticai.webui/             # React Web UI
  └─ package.json
  └─ src/
      ├─ components/       # React components
      ├─ pages/           # Page components
      ├─ App.js           # Main app component
      └─ App.css          # Global styles
  └─ Dockerfile
  └─ nginx.conf

agenticai.tests/             # XUnit test project for app
  └─ agenticai.tests.csproj

agenticai.web.tests/         # XUnit test project for web API
  └─ agenticai.web.tests.csproj
  └─ OpenAIControllerTests.cs
```

## Web UI

- Project: `agenticai.webui` (React Application)
- Professional chat interface with royal blue and orange color scheme
- Features:
  - Interactive chat with message history preservation
  - Home (Chat), About Us, and Contact Us pages
  - Responsive design for desktop and mobile
  - Real-time API integration with the web API
  - Loading indicators and error handling
- Technology: React 19.1.1, React Router DOM, pure JavaScript
- Access: http://localhost:3000 (development) or http://localhost:3000 (Docker)

## Web API

- Project: `agenticai.web` (ASP.NET Core Web API)
- Exposes a REST endpoint for `SimpleConnectWithAzureOpenAI.RunAsync` from `agenticai.app`.
- Endpoint: `POST /api/OpenAI/run`
  - Accepts: `{ "input": "<your string>" }` in the request body
  - Returns: Result from `RunAsync`
- CORS: Allows all origins
- Swagger/OpenAPI:
  - Swagger UI: `/swagger`
  - OpenAPI spec: `/openapi/v1.json`
- Logging: Console logging for requests and errors

## Unit Testing

- Project: `agenticai.web.tests` (xUnit)
- Integration tests for the web API using `Microsoft.AspNetCore.Mvc.Testing`

## Docker

- `agenticai.web/Dockerfile` builds the web API container
- `agenticai.webui/Dockerfile` builds the React web UI container
- `docker-compose.yml` runs all services:
  - `agenticai.webui` exposed on port 3000 (React web UI)
  - `agenticai.web` exposed on port 5171 (Web API)
  - `agenticai` (console app) exposed on port 8080

## Configuration
- All secrets and configuration (e.g., `AZURE_OPENAI_API_KEY`) are stored in `appsettings.json`.
- The application targets .NET 9.0.
- React UI connects to the API at http://localhost:5171

## Build & Run

### Development
- Use `dotnet build` and `dotnet run --project agenticai.app` to build and run the app.
- Use `dotnet run --project agenticai.web` to run the web API.
- Use `cd agenticai.webui && npm start` to run the React web UI.
- Use `dotnet test` to run tests.

### Docker
- Use Docker and Docker Compose for containerized workflows:
  ```bash
  docker-compose up --build
  ```
- Access the services:
  - Web UI: http://localhost:3000
  - Web API: http://localhost:5171
  - Console App: http://localhost:8080

## Usage

1. Start the backend services (either via Docker or locally)
2. Open the web UI at http://localhost:3000
3. Use the chat interface to interact with the AI
4. Navigate between Home, About Us, and Contact Us pages

## CI/CD
- GitHub Actions workflow builds, tests, and pushes Docker images.

## License
MIT
