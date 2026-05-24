# 🌟 Rafiq (رفيق) — Pediatric Care, Maternal Well-being, and Family Sync Platform

[![.NET 10](https://img.shields.io/badge/.NET-10.0-blueviolet?style=for-the-badge&logo=dotnet)](https://dotnet.microsoft.com/)
[![C#](https://img.shields.io/badge/C%23-13.0-green?style=for-the-badge&logo=csharp)](https://learn.microsoft.com/en-us/dotnet/csharp/)
[![EF Core](https://img.shields.io/badge/EF%20Core-10.0-purple?style=for-the-badge&logo=microsoft)](https://learn.microsoft.com/en-us/ef/core/)
[![SQL Server](https://img.shields.io/badge/SQL%20Server-2022-blue?style=for-the-badge&logo=microsoft-sql-server)](https://www.microsoft.com/en-us/sql-server)
[![Firebase](https://img.shields.io/badge/Firebase-FCM-red?style=for-the-badge&logo=firebase)](https://firebase.google.com/)
[![OpenAPI/Swagger](https://img.shields.io/badge/Docs-Swagger-yellow?style=for-the-badge&logo=swagger)](https://swagger.io/)

**Rafiq (meaning *Companion* in Arabic)** is a state-of-the-art maternal health assistant, pediatric growth tracker, and partner synchronization system designed to accompany parents from pregnancy through early childhood. Powered by modern web technologies, AI integrations, and pediatric statistical engines, Rafiq bridges maternal mental health care, child growth metrics, and community features into a secure, cohesive application.

---

## 📖 Table of Contents

- [🌟 Core Features](#-core-features)
  - [📈 WHO/CDC LMS Growth Tracking Engine](#-whocdc-lms-growth-tracking-engine)
  - [🧠 Maternal Postpartum Mental Health (EPDS) & Escalation System](#-maternal-postpartum-mental-health-epds--escalation-system)
  - [🎙️ AI-Powered Baby Cry Analysis](#-ai-powered-baby-cry-analysis)
  - [🔗 Bidirectional Partner Synchronization Grid](#-bidirectional-partner-synchronization-grid)
  - [💉 Care Assistant (Vaccines, Exercises & Nutrition)](#-care-assistant-vaccines-exercises--nutrition)
  - [💬 Parent Community & Private Journals](#-parent-community-private-journals)
- [🏗️ Architectural Layout](#️-architectural-layout)
- [⚙️ Tech Stack & Key Libraries](#️-tech-stack--key-libraries)
- [🚀 Database Schema Overview](#-database-schema-overview)
- [💻 Getting Started & Installation](#-getting-started--installation)
  - [Prerequisites](#prerequisites)
  - [Configuration (`appsettings.json`)](#configuration-appsettingsjson)
  - [Database Setup & Migrations](#database-setup--migrations)
  - [Running the Application](#running-the-application)
- [👥 Contributing & Team Guidelines](#-contributing--team-guidelines)

---

## 🌟 Core Features

### 📈 WHO/CDC LMS Growth Tracking Engine
Unlike generic trackers, Rafiq implements a mathematically rigorous growth assessment system based on the **2000 CDC Growth Charts** utilizing the **LMS method** for child growth percentiles and $Z$-scores.
*   **LMS Formula ($Z$-Score Calculation)**:
    $$Z = \begin{cases} \frac{\left(\frac{y}{M}\right)^L - 1}{L \cdot S} & \text{if } L \neq 0 \\ \frac{\ln\left(\frac{y}{M}\right)}{S} & \text{if } L = 0 \end{cases}$$
    *Where:*
    *   $y$ = observed measurement (e.g., child weight in kg or height in cm).
    *   $L$ = power coefficient (Box-Cox transformation value representing skewness).
    *   $M$ = median measurement value at the child's exact age in months.
    *   $S$ = coefficient of variation (representing dispersion).
*   **Abramowitz & Stegun Error Function Approximation**:
    Calculates the exact percentile curve from the $Z$-score using cumulative distribution functions:
    $$CDF(Z) = 0.5 \cdot \left(1 + \text{erf}\left(\frac{Z}{\sqrt{2}}\right)\right)$$
*   **Interactive Insights & Charts**:
    *   Tracks height-for-age and weight-for-age metrics up to age 20 (boys and girls).
    *   Detects if a child is `UnderExpectedRange` ($Z < -2.0$), `AboveExpectedRange` ($Z > 2.0$), or in a `HealthyRange`.
    *   Generates time-series datasets formatted dynamically for plotting on frontend mobile charts.

---

### 🧠 Maternal Postpartum Mental Health (EPDS) & Escalation System
To combat postpartum depression, Rafiq includes an in-app **Edinburgh Postnatal Depression Scale (EPDS)** screener:
*   **Survey Scoring**:
    *   Evaluates a standard 10-question scale.
    *   Handles normal scoring alongside reverse-scored questions.
*   **Intelligent Warning System**:
    *   Triggers warning status of **Moderate Risk** for scores $\ge 10$ and **High Risk - Possible Depression** for scores $\ge 13$.
    *   **Urgent Self-Harm Warning**: An answer $> 0$ on Question 10 (thoughts of harming self) immediately overrides the score to classify the mother as **High Risk - Urgent Attention Needed**.
*   **Partner Notification Escalation**:
    *   Upon detecting high-risk results, the system instantly fires an automated Firebase Cloud Messaging (FCM) push notification and logs a database in-app notification to the linked Father's profile.
    *   Provides actionable suggestions on how the father can support his wife and coordinate immediate professional care.

---

### 🎙️ AI-Powered Baby Cry Analysis
Allows parents to record and upload their infant's cry to understand their needs:
*   Accepts audio file uploads (including `.wav`, `.mp3`, `.mp4`, `.webm`, `.ogg`) up to 15MB.
*   Streams files securely to an external Machine Learning model endpoint (`/analyze`).
*   Parses prediction labels (such as *hunger*, *sleepiness*, *colic*, *pain*, *discomfort*) and returns results along with historical cataloging.

---

### 🔗 Bidirectional Partner Synchronization Grid
Enables shared parenting workloads:
*   Mothers can send connection requests to a Father's account using their registered partner email.
*   Secured by a two-way validation handshake (`IsConnectionApproved = true`).
*   Links Mother and Father profiles to establish a unified child view, shared memories, health documents, and push notification relays.

---

### 💉 Care Assistant (Vaccines, Exercises & Nutrition)
*   **Vaccination Planner**: Track immunization status for infants. Parents can schedule appointments, log when a vaccine was taken, and record specific medical notes.
*   **Prenatal Exercise Guide**: Trimester-specific exercises (First, Second, and Third Trimesters) tailored for expecting mothers, complete with instructions.
*   **Pediatric & Maternal Nutrition**: Diet recommendations and food classification directories divided by child age groups and mother profiles.

---

### 💬 Parent Community & Private Journals
*   **Community Forums**: A micro-social network for mothers to share posts, write comments, like responses, filter by tags, and bookmark/save posts for offline reference.
*   **Memory Journal**: Upload images, record text, and mark milestones for children to create a timeline of growth.
*   **Medical Documents Vault**: A secure vault for uploading medical prescriptions, lab reports, and pediatrician notes.

---

## 🏗️ Architectural Layout

Rafiq is built adhering to the principles of **Clean Architecture**. The codebase is decoupled into four specific application layers to ensure testability, scalability, and clean separation of concerns:

```mermaid
graph TD;
    API[Rafiq.API: HTTP Requests / Controllers / Auth] --> Application[Rafiq.Application: Use Cases / Interfaces / DTOs / Validators]
    Infrastructure[Rafiq.Infrastructure: Database / Firebase / Email / ML Clients] --> Application
    Infrastructure --> Domain[Rafiq.Domain: Core Entities / Enums]
    Application --> Domain
```

### Layer Details:
1.  **`Rafiq.Domain`**
    *   *Role:* Core domain models. No external dependencies or database references.
    *   *Key Features:* Contains entity classes (`ApplicationUser`, `MotherProfile`, `FatherProfile`, `Child`, `GrowthRecord`, `CryRecording`, `Vaccination`, `Post`, `Comment`), Enums (`ChildGender`, `Trimester`, `FoodCategory`), and custom Domain Exceptions.
2.  **`Rafiq.Application`**
    *   *Role:* Application logic, abstractions, validators, and contract definitions.
    *   *Key Features:* Use-cases, DTOs, FluentValidation constraints, Repository Interfaces (e.g. `IPostRepository`, `IGrowthRecordRepository`), and business engines (like `GrowthAnalysisEngine` and `CdcGrowthStandardsProvider`).
3.  **`Rafiq.Infrastructure`**
    *   *Role:* Database access, third-party API clients, and technology-specific implementations.
    *   *Key Features:* `ApplicationDbContext` (Entity Framework Core targeting Microsoft SQL Server), Repository implementations, JWT token authentication, SMTP email delivery, Firebase Admin SDK integration for Push Notifications, and HTTP service clients for ML predictions.
4.  **`Rafiq.API`**
    *   *Role:* Entry point of the web service.
    *   *Key Features:* Web controllers exposing REST endpoints, Swagger UI documentation, DB seeding, dependency injection setup, and authorization policies.

---

## ⚙️ Tech Stack & Key Libraries

*   **Runtime Framework**: .NET 10.0
*   **Database Access**: Entity Framework Core 10.0
*   **Relational Engine**: Microsoft SQL Server / LocalDB (SQLite/InMemory DB supported during test suite runs)
*   **Security & Identity**: ASP.NET Core Identity Core (supporting `Guid` keys), JWT (JSON Web Tokens) with Refresh Tokens
*   **Validation**: FluentValidation.AspNetCore 11.3
*   **Email Engine**: System.Net.Mail (SMTP)
*   **Push Notifications**: FirebaseAdmin SDK (Firebase Cloud Messaging)
*   **API Documentation**: Swagger/OpenAPI SwaggerGen

---

## 🚀 Database Schema Overview

```
                      +-------------------+
                      |  ApplicationUser  |
                      +---------+---------+
                                | 1
        +-----------------------+-----------------------+
      1 | 0..1                                        1 | 0..1
+-------v-------+                               +-------v-------+
| MotherProfile |<--------- Approved Sync ------| FatherProfile |
+-------+-------+                               +---------------+
        | 1
        |
        | *
  +-----v-----+
  |   Child   |---------+
  +-----+-----+         |
        | 1             | 1
   *    |               |    *
  +-----v-------+  +----v----------+
  |GrowthRecord |  | CryRecording  |
  +-------------+  +---------------+
```

*   **Users & Profiles**: `ApplicationUser` is the base Identity entity. `MotherProfile` and `FatherProfile` inherit extended user profiles.
*   **Children & Growth**: A Mother profile has many `Child` entities. Each Child has associated lists of `GrowthRecord` (height/weight points), `CryRecording` (audio upload logs + AI classifications), and `Vaccination` records.
*   **Community Forums**: Mother profiles own `Post` and `Comment` objects. Users link likes via `Like` and `CommentLike` join tables, and bookmark items through `SavedPost`.

---

## 💻 Getting Started & Installation

### Prerequisites
*   [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0) or higher.
*   [Microsoft SQL Server](https://www.microsoft.com/en-us/sql-server/sql-server-downloads) (Express / LocalDB / Docker instance).
*   A Firebase Project and service account credentials file (if using push notifications).

### Configuration (`appsettings.json`)
Configure your credentials in `Rafiq.API/appsettings.json`:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=(localdb)\\mssqllocaldb;Database=RafiqDb;Trusted_Connection=True;MultipleActiveResultSets=true"
  },
  "Jwt": {
    "Key": "YourSuperSecretUnbreakableKeyThatIsAtLeast32CharactersLong",
    "Issuer": "RafiqAPI",
    "Audience": "RafiqApp",
    "DurationInMinutes": 60,
    "RefreshTokenExpirationDays": 7
  },
  "Otp": {
    "CodeLength": 4,
    "ResendCooldownSeconds": 60,
    "MaxSendAttemptsPerHour": 5,
    "RegistrationExpirationMinutes": 15,
    "PasswordResetExpirationMinutes": 10,
    "PasswordResetVerificationWindowMinutes": 10
  },
  "EmailSettings": {
    "SmtpHost": "smtp.gmail.com",
    "SmtpPort": 587,
    "SmtpUser": "your-email@gmail.com",
    "SmtpPass": "your-app-password",
    "FromEmail": "no-reply@rafiq.com",
    "FromName": "Rafiq Platform"
  },
  "ExternalServices": {
    "DeliveryPrediction": {
      "PredictPath": "http://your-ml-model-url/predict"
    },
    "CryAnalysis": {
      "BaseUrl": "http://your-cry-model-url"
    }
  }
}
```

*Note: For Firebase messaging, place your Firebase credentials JSON file inside the `Firebase` folder.*

### Database Setup & Migrations
1.  Navigate to the repository root directory.
2.  Restore NuGet dependencies:
    ```bash
    dotnet restore
    ```
3.  Apply Entity Framework Migrations to generate the SQL Server database:
    ```bash
    dotnet ef database update --project Rafiq.Infrastructure --startup-project Rafiq.API
    ```

### Running the Application
Run the API using the CLI:
```bash
dotnet run --project Rafiq.API
```

Once running, you can access the application at:
*   **API Base Url**: `http://localhost:5108` or `https://localhost:7163`
*   **Swagger Documentation**: `http://localhost:5108/swagger` or `https://localhost:7163/swagger`

---

## 👥 Contributing & Team Guidelines

We maintain a strict branching and code quality flow to ensure code stability.

> [!WARNING]
> ### 🛑 Push Restrictions
> *   **Never push changes directly to the `main` branch!** Direct commits to `main` are blocked.
> *   Always branch off `main` using a descriptive name (e.g., `feature/growth-charts` or `bugfix/auth-tokens`).
> *   Open a **Pull Request (PR)** once changes are complete.
> *   All PRs require review and testing. Only authorized maintainers (e.g., **Aborehab**) are permitted to merge branches into `main`.
