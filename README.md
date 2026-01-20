 Content Moderator API

A .NET 8 Web API for moderating user-generated content using AI-powered moderation, with database logging, Swagger documentation, and a safe fallback mechanism for rate limits.

This project is designed as a real-world backend service suitable for production and portfolio use.

 Features

 RESTful API built with ASP.NET Core (.NET 8)

 AI-based content moderation (OpenAI Moderation API)

 Fallback moderation when API rate limits are hit (429 safety net)

 Logs moderation results to SQL Server using Entity Framework Core

 Swagger UI for easy testing

 Clean architecture (Controllers, Services, Repositories)

 Secure handling of API keys (no secrets committed)

 Tech Stack

.NET 8

ASP.NET Core Web API

Entity Framework Core

SQL Server

Swagger / OpenAPI

HttpClient Factory

OpenAI Moderation API

GitHub Push Protection (Secrets Scanning)

📂 Project Structure
ContentModeratorAPI
│
├── Controllers
│   └── ModerationController.cs
│
├── Services
│   ├── IGptModerationService.cs
│   └── GptModerationService.cs
│
├── Repositories
│   ├── IModerationLogRepository.cs
│   └── ModerationLogRepository.cs
│
├── Data
│   └── ApplicationDbContext.cs
│
├── Models
│   ├── ModerationRequest.cs
│   ├── ModerationResponse.cs
│   └── ModerationLog.cs
│
├── Program.cs
├── appsettings.json (ignored)
└── README.md

 API Endpoint
POST /api/Moderation/moderate
Request Body
{
  "userId": "12345",
  "message": "You're stupid, I hate you."
}

Successful Response
{
  "isAllowed": false,
  "category": "harassment",
  "confidence": 0.85,
  "explanation": "Flagged by moderation system"
}

🧪 Testing the API

Run the project:

dotnet run


Open Swagger:

https://localhost:7177/swagger


Use the POST /api/Moderation/moderate endpoint to test moderation.

🔐 API Key Configuration (Secure)

API keys are NOT stored in the repository.

Use .NET User Secrets:
dotnet user-secrets set "OpenAI:ApiKey" "YOUR_API_KEY"


 Rate Limit Safety (429 Fallback)

If the OpenAI API returns 429 (Too Many Requests), the system automatically switches to a local fallback moderation response.

This ensures:

API stability

No downtime



 Database

SQL Server with Entity Framework Core

Moderation results are stored for:

Auditing

Analytics


Run migrations:

dotnet ef database update

 Demo



 What This Project Demonstrates

Backend API design

Clean architecture

Secure secret handling

Real-world error handling




👤 Author

Shudufhadzo
Aspiring Software / Backend Developer
