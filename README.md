# ✈️ Airline Management System

## 📌 Overview
This is a **.NET-based application** that models an **airline management system** using **Entity Framework Core** for data persistence.  
The system defines core entities such as **planes, flights, passengers, staff, and travellers**, based on the provided class diagram.  
It supports **CRUD operations** for these entities and includes relationships like flights assigned to planes and passengers (staff or travellers) booked on flights.

> The project is structured as a **console application** for simplicity, but it can be extended to a **web API** or full **MVC application**.

---

## 🎯 Project Goal
The goal of this project is to **simulate a real-world airline management system** that allows:
- Efficient management of **planes, flights, and passengers**.  
- Tracking of **staff and traveller details**, including health and personal information.  
- Understanding and practicing **Entity Framework Core relationships**, CRUD operations, and database management in a **.NET environment**.  
- Serving as a foundation to **extend into a full web application or API** for airline services.

---

## 🚀 Features
- **Manage Plane Details:** Capacity, manufacture date, and type.  
- **Track Flight Information:** Destination, departure, flight date, and estimated duration.  
- **Store Passenger & Traveler Data:** Personal details and health information.  
- **Manage Staff Records:** Employment details and salary information.

---

## 🛠 Tech Stack
- **Language:** C# (.NET 8.0)  
- **ORM:** Entity Framework Core (with In-Memory Database for demo)  
- **Database:** SQLite (configurable; defaults to In-Memory for quick testing)  
- **Dependencies:**  
  - `Microsoft.EntityFrameworkCore`  
  - `Microsoft.EntityFrameworkCore.Sqlite`  
  - `Microsoft.EntityFrameworkCore.Tools` (for migrations)  

---

## 📁 Project Structure
The application is organized into the following **main classes**:

- **Plane:** Represents an aircraft with properties like capacity, manufacture date, plane ID, and plane type.  
- **Flight:** Contains flight details such as destination, departure, flight date, flight ID, effective arrival, and estimated duration.  
- **Passenger:** Stores passenger info including birth date, passport number, email, first name, last name, and ticket number.  
- **Staff:** Manages staff data with properties like passenger association, employment date, function, and salary.  
- **Traveller:** Holds traveler details including passenger association, health information, and nationality.  
- **PlaneType:** An enumeration defining plane types (e.g., Boeing, Airbus).

---

## ⚙️ Getting Started

### Prerequisites
- **.NET 8.0 SDK** or later  
- **Visual Studio 2022** or **VS Code** with C# extension  
- **Git** (optional, for cloning)  



### Installation
1. **Clone the repository:**
2. **Restore NuGet packages:**  
dotnet restore

3. **Update the database :**
dotnet ef migrations add InitialCreate
dotnet ef database update

4. **Build the project:**
dotnet build

### Contact
Your Name - raed.amri@esprit.tn
Project Link: https://github.com/Raed-Amri/Airport-Management
