# 🚗 Workshop Budget API - .NET

## 📖 Description

This project is a .NET Web API for creating workshop budgets.

The API:

- Validates incoming data
- Calculates the total amount automatically
- Returns clear validation errors
- Supports multiple budget items
- Includes Swagger documentation

---

## 🛠 Technologies

- C#
- ASP.NET Core Web API
- .NET
- Swagger / OpenAPI

---

## 📁 Project Structure

```text
WorkshopApi/
│
├── Controllers/
├── DTOs/
├── Models/
├── Program.cs
└── readme.md
```

---

## ▶️ How to Run

```bash
cd WorkshopApi
```

```bash
dotnet restore
```

```bash
dotnet run
```

---

## 🧪 Swagger

After running the project, access:

```text
https://localhost:xxxx/swagger
```

Example:

```text
http://localhost:5145/swagger/index.html
```

---

## 📦 Endpoint

### POST

```http
/api/budget
```

---

## 📥 Request Example

```json
{
  "clientId": 10,
  "vehicleId": 25,
  "items": [
    {
      "description": "Oil Change",
      "quantity": 1,
      "unitPrice": 120.00
    }
  ]
}
```

---

## 📤 Response Example

```json
{
  "message": "Budget created successfully.",
  "totalAmount": 120.00
}
```

---

## ❌ Validation Rules

- clientId is required
- vehicleId is required
- at least one item is required
- description is required
- quantity must be greater than zero
- unit price must be greater than zero
- total amount is calculated automatically