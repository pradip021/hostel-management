# Hostel Management System — API & Postman Guide

---

## Settings

| Setting | Value |
|---|---|
| **Base URL** | `https://localhost:5001/api` |
| **Content-Type** | `application/json` |
| **Auth Type** | Bearer Token (for protected endpoints) |
| **Cookies** | Refresh token automatically managed by Postman after login/register |

---

## Seeded Accounts

| Role  | Email               | Password |
|-------|---------------------|----------|
| Admin | `admin@hostel.local` | `admin123` |

> Admins manage all additional users through the `POST /api/users/register` endpoint (protected by `[Authorize(Roles="Admin")]`). Public self-registration is disabled.

---

## AUTH MODULE

### Login

- **Method:** `POST`
- **URL:** `https://localhost:5001/api/auth/login`
- **Headers:**
  - `Content-Type: application/json`
- **Body (raw JSON):**

```json
{
  "email": "pradip@hostel.local",
  "password": "test123"
}
```

- **Response (200 OK):**

```json
{
  "accessToken": "eyJhbGciOiJIUzI1NiIsInR..."
}
```

Use this `accessToken` in protected requests:
```
Authorization: Bearer <accessToken>
```

---

### Refresh Access Token (using Cookie)

- **Method:** `POST`
- **URL:** `https://localhost:5001/api/auth/refresh`
- **Headers:** `Content-Type: application/json` (body empty)
- **Cookies:** automatically sent by Postman (contains `refreshToken`).

- **Response:**

```json
{
  "accessToken": "eyJhbGciOiJIUzI1NiIsInR..."
}
```

---

### Logout (Revoke Refresh Token)

- **Method:** `POST`
- **URL:** `https://localhost:5001/api/auth/logout`
- **Body:** *(empty)*
- **Cookies:** Automatically sent by Postman.

- **Response:**

```json
{
  "message": "Logged out"
}
```

- **Effect:** `refreshToken` cookie deleted; server marks token revoked.

---

## USERS MODULE

**Auth Required:** Yes — `[Authorize(Roles="Admin")]`

### Get All Users

- **Method:** `GET`
- **URL:** `/api/users`
- **Headers:**
  - `Authorization: Bearer <accessToken>`
- **Response:**

```json
[
  {
    "id": 1,
    "name": "Admin",
    "email": "admin@hostel.local",
    "role": "Admin"
  }
]
```

### Get User by Id

- **Method:** `GET`
- **URL:** `/api/users/{id}` (e.g. `/api/users/1`)
- **Headers:** `Authorization: Bearer <accessToken>`

**Response:**

```json
{
  "id": 1,
  "name": "Admin",
  "email": "admin@hostel.local",
  "role": "Admin"
}
```

### Delete User

- **Method:** `DELETE`
- **URL:** `/api/users/{id}` (e.g. `/api/users/3`)
- **Headers:** `Authorization: Bearer <accessToken>`
- **Response:** `204 No Content`

---

## STUDENTS MODULE

**Auth Required:** `[Authorize(Roles="Admin,Trainer")]`

### Get All Students

- **Method:** `GET`
- **URL:** `/api/students`
- **Headers:** `Authorization: Bearer <accessToken>`

**Response:**

```json
[
  {
    "id": 1,
    "name": "Aman",
    "enrollmentNumber": "ENR001",
    "roomId": 1
  }
]
```

### Get Student by Id

- **Method:** `GET`
- **URL:** `/api/students/{id}`

**Response:**

```json
{
  "id": 1,
  "name": "Aman",
  "enrollmentNumber": "ENR001",
  "roomId": 1
}
```

### Create Student

- **Method:** `POST`
- **URL:** `/api/students`
- **Headers:**
  - `Authorization: Bearer <accessToken>`
  - `Content-Type: application/json`
- **Body:**

```json
{
  "name": "Ravi",
  "enrollmentNumber": "ENR007",
  "roomId": 2
}
```

### Update Student

- **Method:** `PUT`
- **URL:** `/api/students/{id}`
- **Body:**

```json
{
  "id": 1,
  "name": "Ravi Kumar",
  "enrollmentNumber": "ENR007",
  "roomId": 3
}
```

### Delete Student

- **Method:** `DELETE`
- **URL:** `/api/students/{id}`

---

## ROOMS MODULE

**Auth Required:** `[Authorize(Roles="Admin,Trainer,Student")]`

### Get All Rooms

- **Method:** `GET`
- **URL:** `/api/rooms`

### Get Room by Id

- **Method:** `GET`
- **URL:** `/api/rooms/{id}`

### Create Room

- **Method:** `POST`
- **URL:** `/api/rooms`
- **Body:**

```json
{
  "number": "105",
  "type": "AC",
  "capacity": 2,
  "status": "Vacant",
  "colorCode": "#E0FFFF"
}
```

### Update Room

- **Method:** `PUT`
- **URL:** `/api/rooms/{id}`
- **Body:**

```json
{
  "id": 1,
  "number": "101",
  "type": "Sharing",
  "capacity": 3,
  "status": "PartiallyOccupied",
  "colorCode": "#FFFFE0"
}
```

### Assign Student to Room

- **Method:** `POST`
- **URL:** `/api/rooms/{roomId}/assign-student/{studentId}` (e.g. `/api/rooms/1/assign-student/2`)

### Vacate Student from Room

- **Method:** `POST`
- **URL:** `/api/rooms/{roomId}/vacate-student/{studentId}` (e.g. `/api/rooms/1/vacate-student/2`)

---

## COMPLAINTS MODULE

**Auth Required:** `[Authorize(Roles="Admin,Trainer,Student")]`

### Get All Complaints

- **Method:** `GET`
- **URL:** `/api/complaints`

### Create Complaint

- **Method:** `POST`
- **URL:** `/api/complaints`
- **Body:**

```json
{
  "studentId": 1,
  "roomId": 2,
  "title": "Water Leakage",
  "description": "The bathroom tap is leaking continuously."
}
```

### Update Complaint Status

- **Method:** `PUT`
- **URL:** `/api/complaints/{id}/status`
- **Body:**

```json
{
  "id": 1,
  "status": "Resolved"
}
```

### Delete Complaint

- **Method:** `DELETE`
- **URL:** `/api/complaints/{id}`

---

## Validators

Validators are recommended. You can integrate **FluentValidation** in the Application layer to validate incoming DTOs/commands (e.g., ensure email format, required fields, enum values). It's safe and best practice to add validators before moving to Angular.

---
 

 *** 
 
 /HostelManagementSystem
          /Api                # Web API project (controllers, startup, DI)
          /Application        # Business logic, DTOs, CQRS handlers (Commands/Queries)
          /Domain             # Core entities (User, Room, Student, etc.)
          /Infrastructure     # Data access (EF Core, repositories, migrations)
 ***


Api

    Entry point for HTTP requests

    Controllers handle routing

    Injects services and handlers (uses MediatR for CQRS)

Application

    Holds Use Cases: Commands (for writing/changing data), Queries (for reading data)

    DTOs define what goes in/out of endpoints

    Handlers: business logic for each command/query

Domain

Defines core data types/entities (User, Student, Room, etc.)

Usually POCO (Plain Old CLR Objects)

Infrastructure

Database context (EF Core, AppDbContext)

Repositories to access/persist Domain entities

External integrations if any (email, storage, etc.)

Dependency Injection: Controllers, handlers, repos registered as services, injected where needed.

CQRS:

Command classes: Actions that change data (Create, Update, Delete)

Query classes: Reads (Get, Find)

MediatR: Simplifies CQRS by centralizing handlers—controller calls IMediator.Send(command/query).

AutoMapper: Translates between entities (e.g., Room, Student) and DTOs for responses.



Typical Flow
When a user requests something:

API controller receives HTTP request.

It prepares (or receives) a DTO and passes a command/query to MediatR.

MediatR dispatches to the correct handler in Application.

Handler may use repo from Infrastructure to access DB, map data with AutoMapper, and return result.

API controller sends HTTP response with result.