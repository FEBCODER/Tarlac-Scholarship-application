# ERD - Tarlac City Scholarship Application

## Schema: Cleaned (Users + Applications only)

Copy the Mermaid code below into [Mermaid Live Editor](https://mermaid.live) to generate the diagram image.

```mermaid
erDiagram
    USERS ||--o{ APPLICATIONS : "submits"

    USERS {
        int Id PK
        nvarchar(50) Username UK
        nvarchar(256) PasswordHash
        nvarchar(128) Salt
        nvarchar(120) FullName
        nvarchar(160) Email
        nvarchar(20) StudentNumber
        bit IsAdmin
    }

    APPLICATIONS {
        int Id PK
        nvarchar(20) StudentNumber FK
        nvarchar(120) FullName
        nvarchar(160) Email
        nvarchar(50) ScholarshipType
        decimal(4,2) Gpa
        decimal(18,2) AnnualIncome
        nvarchar(20) Status
        datetime2 SubmittedAt
        nvarchar(400) Remarks
        bit IsRecommended
        decimal(18,2) RecommendedAward
        nvarchar(200) RecommendationReason
        varbinary(max) Photo
    }
```

### Relationship

| From | To | Type | Description |
|------|-----|------|-------------|
| USERS.Id | APPLICATIONS.StudentNumber | One-to-Many (logical) | One user can submit many applications. Link is by `StudentNumber`, not enforced by a database foreign key. |

### Tables

**USERS**
- `Id` (PK) — Auto-increment primary key
- `Username` (UK) — Unique login name
- `PasswordHash` — PBKDF2-hashed password
- `Salt` — Password salt
- `FullName` — User's full name
- `Email` — School email address (nullable, used for signup)
- `StudentNumber` — Student ID (nullable for admin)
- `IsAdmin` — Role flag (1 = admin, 0 = student)

**APPLICATIONS**
- `Id` (PK) — Auto-increment primary key
- `StudentNumber` — Links to USERS.StudentNumber
- `FullName`, `Email` — Applicant details
- `ScholarshipType` — Merit / Need-based / General
- `Gpa`, `AnnualIncome` — Eligibility values
- `Status` — Submitted / Under Review / Approved / Rejected
- `SubmittedAt` — Application timestamp
- `Remarks` — Admin notes
- `IsRecommended`, `RecommendedAward`, `RecommendationReason` — Admin decision fields
- `Photo` — 2x2 photo stored as binary (varbinary(max))