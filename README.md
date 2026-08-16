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

## Notes

- Solution ko minimal rakha gaya hai taaki learning easy ho.
- Abhi sirf base skeleton hai; aage step-by-step features add honge.
- Har change ke baad README ko update karna zaroori ho sakta hai agar structure ya purpose change ho.
