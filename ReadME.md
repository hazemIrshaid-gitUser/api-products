# 📘 README.md – Attractive GitHub Version

# 🛒 Products REST API (ASP.NET Core)

[![Language](https://img.shields.io/badge/C%23-ASP.NET%20Core-blue)](https://dotnet.microsoft.com/)  
[![Status](https://img.shields.io/badge/Status-Learning-orange)](https://www.metigator.com/l/pdp/mastering-asp-net-core-concepts-to-production-ready-apis)

---

**Products REST API** is a learning project focused on building RESTful APIs using **ASP.NET Core**.  
This project is part of **Engineer Issam Abdelbany’s course** for learning ASP.NET Core:

🔗 [Mastering ASP.NET Core Concepts to Production-Ready APIs](https://www.metigator.com/l/pdp/mastering-asp-net-core-concepts-to-production-ready-apis)

> ⚠️ I am a beginner — this project is for learning purposes only and is not production-ready.

---

## 🚀 Project Goals

- Understand REST API concepts  
- Work with CRUD operations for products and reviews  
- Use DTOs to separate Models from Responses  
- Practice Repository Pattern and Dependency Injection  
- Handle Optional Query Parameters (`?review=true`)  
- Implement Pagination for Products (page & pagesize)

---

## 🗂️ Project Structure

```

M02
├─ Controller
│  └─ ProductController.cs
├─ Data
│  ├─ ProductRepository.cs
│  └─ PagedResults.cs       <-- New Pagination class
├─ Models
│  ├─ Product.cs
│  └─ ProductReviews.cs
├─ Request
│  ├─ CreateProductReqeust.cs
│  ├─ UpdateProductReqeust.cs
│  └─ CreateProductReviews.cs
├─ Response
│  ├─ ProductResponse.cs
│  ├─ ProductReviewResponse.cs
│  └─ PagedProductResponse.cs  <-- Optional DTO wrapper for paged responses
└─ Program.cs


````

---

## 🔹 Main Endpoints

| Method | Endpoint                            | Description               |
|--------|-------------------------------------|---------------------------|
| GET    | `/products/{productId}`             | Get product by Id         |
| GET    | `/products/{productId}?review=true` | Get product with reviews  |
| POST   | `/products`                         | Create a new product      |
| HEAD   | `/products/{productId}`             | Check if product exists   |
| OPTIONS| `/products`                         | List allowed HTTP methods |
| GET    | `/products?page=1&pagesize=10`      |List allowed HTTP methods  |

---

## 🔹 Pagination Notes:

page defaults to 1.

pagesize defaults to 10 and is clamped between 1–100.

Response includes TotalPages, HasNext, HasPrevious, and Values (products).

## 🔹 Request Example (POST)

```json
{
  "name": "Laptop",
  "price": 1200
}
````

---

## 🔹 Response Example (GET)

```json
{
  "id": "2779ee47-10b0-4bd7-8342-404006aa1392",
  "name": "Soda",
  "price": 1.99,
  "productReviews": [
    {
      "reviewId": "ddd4e07a-4772-47f7-9cba-6bfc07c26bfe",
      "productId": "2779ee47-10b0-4bd7-8342-404006aa1392",
      "reviewerName": "John Doe",
      "stars": 4
    }
  ]
}
```

---

## 🔹 Important Notes

* Data is stored **in-memory** and will be lost on restart
* Repository uses **Singleton** for storage
* This is an **educational project** for beginner–intermediate level
* The main goal is understanding RESTful APIs, DTOs, and Controllers

---

## 🔹 Technologies Used

* ASP.NET Core Web API
* C#
* REST
* Dependency Injection
* Repository Pattern

---

## 👨‍💻 Author

I am a beginner programmer.
This project is part of course training to learn
ASP.NET Core RESTful API.

```
```
