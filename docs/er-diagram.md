# Gym Booking API – ER Diagram

```mermaid
erDiagram
    TRAINER ||--o{ GYMCLASS : "teaches"
    GYMCLASS ||--o{ BOOKING : "has"
    MEMBER ||--o{ BOOKING : "makes"
    ASPNETUSERS |o--o| MEMBER : "logs in as"

    TRAINER {
        int Id PK
        string Name
        string Email UK
        string Speciality
    }

    GYMCLASS {
        int Id PK
        string Title
        datetime StartTime
        int Capacity
        int TrainerId FK
    }

    MEMBER {
        int Id PK
        string Name
        string Email UK
        datetime JoinDate
        string UserId FK "nullable – link to login account"
    }

    BOOKING {
        int Id PK
        datetime BookedAt
        int MemberId FK "unique together with GymClassId"
        int GymClassId FK
    }

    ASPNETUSERS {
        string Id PK
        string Email
        string PasswordHash
    }
```

## Relationships
- **Trainer → GymClass**: one-to-many. Delete is **restricted** (a trainer with classes can't be deleted).
- **GymClass → Booking**: one-to-many. Deleting a class **cascades** to its bookings.
- **Member → Booking**: one-to-many. Deleting a member **cascades** to their bookings.
- **Member ↔ AspNetUsers**: optional one-to-one via `UserId`. Seeded members have no login, and the admin has no member record.
- **Booking** acts as the join table between Member and GymClass (a many-to-many with its own data, `BookedAt`). The unique index on (MemberId, GymClassId) prevents double booking.
