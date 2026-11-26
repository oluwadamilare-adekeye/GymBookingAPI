# Gym Booking API – Endpoints

| Method | Route | Description | Auth |
|---|---|---|---|
| POST | /api/auth/register | Register a new user | Open |
| POST | /api/auth/login | Log in, returns JWT | Open |
| GET | /api/trainers | List trainers | Any user |
| GET | /api/trainers/{id} | Get one trainer | Any user |
| POST | /api/trainers | Create trainer | Admin |
| PUT | /api/trainers/{id} | Update trainer | Admin |
| DELETE | /api/trainers/{id} | Delete trainer | Admin |
| GET | /api/classes | List classes | Any user |
| GET | /api/classes/{id} | Get one class | Any user |
| POST | /api/classes | Create class | Admin |
| PUT | /api/classes/{id} | Update class | Admin |
| DELETE | /api/classes/{id} | Delete class | Admin |
| GET | /api/members | List members | Admin |
| GET | /api/members/{id} | Get one member | Admin or self |
| POST | /api/members | Create member | Admin |
| PUT | /api/members/{id} | Update member | Admin or self |
| DELETE | /api/members/{id} | Delete member | Admin |
| GET | /api/bookings | List bookings | Logged in |
| GET | /api/bookings/{id} | Get one booking | Owner or Admin |
| POST | /api/bookings | Book a class | Logged in |
| PUT | /api/bookings/{id} | Update booking | Owner or Admin |
| DELETE | /api/bookings/{id} | Cancel booking | Owner or Admin |

## Data model
- Trainer (1) → (many) Class
- Member (1) → (many) Booking
- Class (1) → (many) Booking