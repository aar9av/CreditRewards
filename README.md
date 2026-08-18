# CreditRewards

CreditRewards ek learning-focused multi-project .NET solution hai jisme independent modules hote hain aur har module apni responsibility ke hisaab se kaam karta hai.

## Purpose

Project ka main motive hai:

- credit card rewards ko samajhna
- user expenses ke basis par best card recommend karna
- architecture ko step-by-step learn karna
- UI, API, service, data aur AI layers ko alag-alag samajhna

## Solution Structure

```text
CreditRewards/
├── README.md
├── .gitignore
├── .instrustions.md
├── CreditRewards.slnx
├── CreditRewards.UI/
│   └── CreditRewards.UI.csproj
├── CreditRewards.API/
│   └── CreditRewards.API.csproj
├── CreditRewards.Service/
│   └── CreditRewards.Service.csproj
├── CreditRewards.Data/
│   └── CreditRewards.Data.csproj
├── CreditRewards.AI/
│   └── CreditRewards.AI.csproj
└── .git/
```

## Project Roles

### CreditRewards.UI

- frontend / MVC app
- user-facing interface
- future me UI se API calls karega
- UI project structure ab `Model`, `View`, aur `Controller` folders me organize hai

### Current UI Structure

```text
CreditRewards.UI/
├── App.xaml
├── AppShell.xaml
├── MauiProgram.cs
├── Model/
├── View/
│   ├── LoginPage.xaml
│   ├── DashboardPage.xaml
│   └── AddCardsPage.xaml
├── Controller/
│   ├── LoginPage.xaml.cs
│   ├── DashboardPage.xaml.cs
│   └── AddCardsPage.xaml.cs
├── Resources/
│   └── Images/
│       ├── app_logo.svg
│       └── google_logo.svg
└── ...
```

### CreditRewards.API

- backend API entry point
- controllers, endpoints, request handling
- service layer ko call karega

### CreditRewards.Service

- business logic
- validation, rules, orchestration
- app logic ko centralize rakhega

### CreditRewards.Data

- database access layer
- repositories, models, persistence logic
- data operations manage karega

### CreditRewards.AI

- AI/recommendation logic
- card matching, reward logic, future ML/LLM integration

## Learning Approach

Is project ka focus yeh hai ki:

- project ko modular rakha jaaye
- ek module ko separate samjha jaaye
- dependency direction clear rahe
- future me API + database + AI integration easy ho

## Development Phases

### Phase 1: UI

UI ka focus hoga user journey ko samajhna aur app flow ko build karna.

- landing page
- login/signup
- dashboard
- credit card list
- expense entry form
- recommendation display

Goal: UI ko practical aur user-friendly banana, bina business logic ko heavy rakhe.

### Phase 2: Database

DB layer me schema, models, relationships aur migrations ko define karna hoga.

- User
- CreditCard
- RewardRule
- Expense
- Recommendation
- optional category / merchant mappings

Goal: persistent data storage and clean data layer separation.

### Phase 3: API

API layer me endpoints, DTOs aur controller logic ko set karna hoga.

- user endpoints
- card endpoints
- expense endpoints
- recommendation endpoints

Goal: UI se service ko independent access dena.

### Phase 4: Service, Validation and AI Integration

Final logic layer me validation, business rules aur AI recommendation ka kaam aayega.

- validate input
- decide best card based on category and rewards
- call AI service for smarter recommendation
- handle error and fallback scenarios

Goal: app ko intelligent aur production-ready banana.

## Recommended UI Strategy for Cross-Platform Needs

Agar aap ek single app banana chahte ho jo web, Windows, macOS, Android aur iOS me chale, to best approach ek shared business logic + platform-specific UI shell ka design hota hai.

### Best fit for your requirement

#### Option 1: .NET MAUI (best for your case)

- same C# codebase for Android, iOS, Windows, macOS
- single project architecture possible
- .NET ecosystem ke liye natural fit
- future me API + AI integration easy

#### Option 2: Blazor Hybrid + MAUI

- web and mobile app experience ko combine karne me useful
- UI logic reusable kar sakta hai
- but learning complexity thodi zyada hoti hai

#### Option 3: Web app first, then native later

- simplest for learning
- initially web UI build hota hai
- later app-specific adaptation possible

### My recommendation

For your requirement, .NET MAUI is the best long-term learning path because:

- cross-platform support is native to .NET
- same language and codebase across platforms
- easier to align with backend API and service layer
- great for learning enterprise-style app architecture

## How to Run and Test the UI

### For Web UI

1. Open solution in Visual Studio or VS Code.
2. Set startup project as `CreditRewards.UI`.
3. Run with IIS Express or Kestrel.
4. Browser me app open hoga.

Command line example:

```bash
dotnet restore
dotnet build
dotnet run --project CreditRewards.UI
```

### For MAUI app

If later you shift to MAUI, run commands based on target platform.

For Windows:

```bash
dotnet build -f net10.0-windows10.0.19041.0
```

For Android:

```bash
dotnet build -f net10.0-android
```

For iOS/macOS:

```bash
dotnet build -f net10.0-ios
```

### UI testing approach

- run locally on browser for web UI
- use emulator/simulator for mobile UI
- use Windows machine or MAUI workloads for desktop target
- test flow manually first, then add automated UI tests later

## Current UI Status

- MAUI login screen implement ho chuka hai jisme app logo aur Google logo integrated hain.
- Google login click karne par ab Dashboard page par navigation ho raha hai.
- Windows target build successfully verify aur run ho chuka hai.

## Notes

- Solution ko minimal rakha gaya hai taaki learning easy ho.
- Abhi sirf base skeleton hai; aage step-by-step features add honge.
- Har change ke baad README ko update karna zaroori ho sakta hai agar structure ya purpose change ho.
