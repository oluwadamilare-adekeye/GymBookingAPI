# Gym Booking API – Use Cases

## Actors
- **Admin** – manages trainers, classes, members and all bookings
- **Member (User)** – registers, logs in, books and cancels their own classes

## UC1 – Manage Trainers
An admin can create, view, update and delete trainers. Logged-in users can view them.
- Creating a trainer with an email that already exists → **409 Conflict**
- Deleting a trainer who still has classes → **409 Conflict**
- Getting a trainer that doesn't exist → **404 Not Found**
- A non-admin trying to create, update or delete → **403 Forbidden**

## UC2 – Manage Classes
An admin can create, view, update and delete gym classes. Logged-in users can view them.
- TrainerId that doesn't exist → **400 Bad Request**
- Capacity less than 1 → **400 Bad Request**
- Reducing capacity below existing bookings → **409 Conflict**

## UC3 – Manage Members
An admin can create, view, update and delete members.
- Email already in use → **409 Conflict**
- A non-admin trying to view members → **403 Forbidden**

## UC4 – Book a Class
A logged-in member can book themselves into a class.
- Success → **201 Created**
- Class is full, or already booked by this member → **409 Conflict**
- Class doesn't exist → **404 Not Found**
- Booking on behalf of another member → **403 Forbidden**

## UC5 – Cancel a Booking
A member can cancel their own booking. An admin can cancel any booking.
- Success → **204 No Content**
- Cancelling someone else's booking → **403 Forbidden**

## UC6 – Authentication
Users register and log in to receive a JWT.
- Valid login → **200 OK** with token
- Wrong email or password → **401 Unauthorized**
- Calling a protected endpoint without a token → **401 Unauthorized**
- Registering with an email that already exists → **409 Conflict**