
# 📘 `README.md` (Customized)

````markdown
# 📦 Branch Booking System

## 🧾 Overview

This solution is a multi-project .NET system for managing branch appointments.

### 🔧 Projects Included

- **BranchBookingSystem.Api** → REST API (uses stored procedures)
- **BranchBookingSystem.Web** → Razor Pages Admin UI
- **BranchBookingSystem.Worker** → Background processing service
- **BranchBookingSystem.Data ** → Business logic & data access

---

## ⚙️ Prerequisites

Make sure you have installed:

- .NET 8 SDK
- Docker Desktop (recommended)
- SQL Server 
- Visual Studio 2022 (optional)

---

# 🚀 Quick Start (Recommended - Docker)

## 1. Clone the repository

```bash
git clone https://github.com/LilyBuns/BranchBookingSystem.git
cd BranchBookingSystem
````

---

## 2. Run the system

```bash
docker-compose up --build
```

---

## 3. Access the applications

| Service            | URL                                            |
| ------------------ | ---------------------------------------------- |
| Web App (Admin UI) | [http://localhost:5001](http://localhost:5001) |
| API                | [http://localhost:7008](http://localhost:7008) |

---

#  Database

# 🗄️ Database Setup (Required)

This system uses **SQL Server with Stored Procedures**.

The database is **NOT created automatically**.  
You must run the provided SQL scripts.

## 📁 Database Scripts Location
/Database

## ▶️ Steps to Create Database

### 1. Open SQL Server Management Studio (SSMS)

Connect to your SQL Server instance:
Server: localhost
Authentication: Windows or SQL Server

### 2. Run scripts in this EXACT order

#### ✅ Step 1 – Create Database

```sql
01_CreateDatabase.sql
02_CreateTables.sql
03_CreateStoredProcedures.sql

```

### ✔ With Docker

* SQL Server runs automatically in a container
* Database is created on startup (if migrations/setup included)

---

### 🔑 SQL Server Credentials

```
Server=localhost,1433
User=sa
Password=Your_password123
```

---

# ⚠️ IMPORTANT: Stored Procedures

This system uses:

✔ Stored Procedures for:

* Creating appointments
* Updating appointments
* Fetching appointment data
* Managing time slots

👉 Make sure your database includes all required stored procedures.

---

## 🛠️ If running WITHOUT Docker

### 1. Create Database

Using SQL Server:

```sql
CREATE DATABASE AppointmentsDB;
```

---

### 2. Run SQL Scripts

Execute provided scripts (if included):

* Tables
* Stored Procedures

---

### 3. Update Connection String (API)

📁 `BranchBookingSystem.Api/appsettings.json`

```json
"ConnectionStrings": {
  "DefaultConnection": "Server=localhost;Database=AppointmentsDB;Trusted_Connection=True;TrustServerCertificate=True;"
}
```

---

### 4. Run Projects

Start the following projects:

* BranchBookingSystem.Api
* BranchBookingSystem.Web
* BranchBookingSystem.Worker

---

# 🔗 API Configuration (Web App)

📁 `BranchBookingSystem.Web/appsettings.json`

```json
"ApiSettings": {
  "BaseUrl": "https://localhost:7008/"
}
```

---

# 🧠 Architecture

```
Razor Web App → API → SQL Server (Stored Procedures)
                        ↓
                     Worker Service
```

---

# 🔁 Key Features

* Appointment booking
* Rescheduling
* Branch-based filtering
* Time slot management
* Admin dashboard
* Background processing via Worker

---

# ⚠️ Common Issues

## ❌ API not reachable

* Ensure API is running on:

  ```
  https://localhost:7008
  ```
* Check BaseUrl in Web config

---

## ❌ Database errors

* Ensure SQL Server is running
* Verify connection string
* Confirm stored procedures exist

---

## ❌ Docker issues

* Restart Docker Desktop
* Run:

```bash
docker-compose down -v
docker-compose up --build
```

---

## ❌ No data returned

* Check stored procedures
* Ensure correct branch/date parameters
* Verify API endpoints

---

# 🧪 Stopping the application

```bash
docker-compose down
```

---

# 🧹 Reset everything (Docker)

```bash
docker-compose down -v
```

---

# 🎯 Summary

✔ Multi-project .NET solution
✔ Uses stored procedures for database operations
✔ Docker support for easy setup
✔ Admin UI + API + Worker

---

# 👤 Author

Lindiswa Mpako

```