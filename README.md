# HomeMealDeliveryPlatform

A comprehensive and scalable web application that enables housewives to cook and sell homemade meals through a structured, marketplace-style platform. The system includes four separate panels: **Admin**, **Vendor (Cook)**, **Branch (Pickup Point)**, and **Customer**, offering a complete end-to-end food ordering and delivery solution.

---

## ?? Project Description

This project was developed as a graduation project and simulates a real-world food delivery platform where homemade meals can be prepared and sold by home-based vendors (housewives). The app is built using **ASP.NET Core 8.0 Web API**, **Dapper**, and **ASP.NET MVC (Razor Pages)** with a layered architecture.

---

## ?? Features

### ?? Public Website
- **Login/Register** as customer or vendor
- Browse meals without registration
- View:
  - Popular meals
  - Top-rated vendors
  - Customer reviews
  - Search for meals/vendors
- Filter by category, price, and city
- Contact form, About Us, and landing section

### ?? Order Process
1. Browse and view meals (e.g., "sarma")
2. Filter & select by vendor/city/price
3. View details: ingredients, tutorial video, vendor profile, reviews
4. Select **date**, **time**, and **branch**
5. Send order request (login required)
6. Vendor must accept within 3 minutes
7. Payment to be completed in 10 minutes
8. Vendor delivers to selected branch
9. Branch marks as "Received"
10. Customer picks up and confirms delivery

---

## ?? User Roles & Panels

### ?? **Customer Panel**
- View active orders
- View payment-pending orders
- Sent requests
- Order history
- Profile, messages, settings

### ?? **Vendor Panel**
- Manage meals (add, update, delete)
- View and accept/decline orders
- View order history
- Profile, messages, settings

### ?? **Branch Panel**
- View upcoming deliveries
- Mark meals as received/delivered
- View delivery history

### ??? **Admin Panel**
- Manage homepage content
- Approve/reject vendor registrations
- Manage all branches, meals, users
- Make meals or users popular/active/inactive

---

## ?? Architecture

### ?? Backend (API)
- **ASP.NET Core 8.0**
- **Dapper** for micro-ORM data access
- **JWT** authentication
- **Structure:**
  - `Controllers/`
  - `DTOs/`
  - `Enums/`
  - `Models/`
  - `Repositories/`
  - `Tools/` (JWT, helpers, etc.)

### ?? Frontend (UI - MVC)
- **ASP.NET Core MVC**
- **Razor Pages**
- **Structure:**
  - `Areas/` 
  - `Controllers/`
  - `DTOs/`
  - `Filters/` 
  - `Models/`
  - `Services/`
  - `ViewComponents/`
  - `Views/`

---

## ??? Authentication

- JWT-based authentication for secure API access
- Role-based authorization (Admin, Vendor, Branch, Customer)
- Users must log in for order operations
- Custom filters for area-based security

---

## ?? Technologies Used

| Technology | Purpose |
|------------|---------|
| ASP.NET Core 8.0 | Backend REST API |
| Dapper | Lightweight ORM |
| ASP.NET MVC | Frontend UI |
| JWT | Authentication |
| SQL Server | Database |
| HTML/CSS/JS | Frontend Styling |