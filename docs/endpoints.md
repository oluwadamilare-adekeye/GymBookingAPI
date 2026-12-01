# Gym Booking API – Endpoints

All endpoints except Auth require a JWT: `Authorization: Bearer <token>`

| Method | Route | Description | Access |
|---|---|---|---|
| POST | /api/auth/register | Register a member account, returns JWT | Open |
| POST | /api/auth/login | Log in, returns JWT | Open |
| GET | /api/trainers | List trainers | Logged in |
| GET | /api/trainers/{id} | Get one trainer | Logged in |
| POST | /api/trainers | Create trainer | Admin |
| PUT | /api/trainers/{id} | Update trainer | Admin |
| DELETE | /api/trainers/{id} | Delete trainer (409 if they have classes) | Admin |
| GET | /api/classes | List classes | Logged in |
| GET | /api/classes/{id} | Get one class | Logged in |
| POST | /api/classes | Create class | Admin |
| PUT | /api/classes/{id} | Update class | Admin |
| DELETE | /api/classes/{id} | Delete class | Admin |
| GET | /api/members | List members | Admin |
| GET | /api/members/{id} | Get one member | Admin |
| POST | /api/members | Create member | Admin |
| PUT | /api/members/{id} | Update member | Admin |
| DELETE | /api/members/{id} | Delete member | Admin |
| GET | /api/bookings | List all bookings | Admin |
| GET | /api/bookings/{id} | Get one booking | Owner or Admin |
| POST | /api/bookings | Book a class (users can only book themselves) | Logged in |
| PUT | /api/bookings/{id} | Move booking to another class | Owner or Admin |
| DELETE | /api/bookings/{id} | Cancel booking | Owner or Admin |

## Data model
- Trainer (1) → (many) GymClass
- Member (1) → (many) Booking
- GymClass (1) → (many) Booking
- Member (0..1) → IdentityUser (login account)

## Seeded admin
- Email: admin@gym.ie
- Password: Admin123!