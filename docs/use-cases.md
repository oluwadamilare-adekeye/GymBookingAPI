# Gym Booking API – Use Cases

## Actors
- **Admin** – manages trainers, classes and members
- **Member** – registers, logs in, books and cancels classes

## UC1 – Manage Trainers
An admin can create, view, update and delete trainers.
- Creating a trainer with an email that already exists returns **409 Conflict**
- Deleting a trainer who still has classes returns **409 Conflict**
- Getting a trainer that doesn't exist returns **404 Not Found**

## UC2 – Manage Classes
An admin can create, view, update and delete classes for a trainer.
- Creating a class with a TrainerId that doesn't exist returns **400 Bad Request**
- Capacity must be at least 1, otherwise **400 Bad Request**

## UC3 – Manage Members
A member can register. An admin can view, update and delete members.
- Registering with an email already in use returns **409 Conflict**

## UC4 – Book a Class
A logged-in member can book a class.
- Success returns **201 Created**
- Class is full, or the member already booked it → **409 Conflict**
- Class doesn't exist → **404 Not Found**

## UC5 – Cancel a Booking
A member can cancel their own booking.
- Cancelling someone else's booking returns **403 Forbidden**

## UC6 – Authentication
Register and login return a JWT token.
- Calling a protected endpoint without a token returns **401 Unauthorized**