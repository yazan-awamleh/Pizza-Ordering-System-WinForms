# Pizza Ordering System - Windows Forms

A desktop Pizza Ordering System developed using C# and Windows Forms (.NET Framework).

This project focuses on building a clean and organized event-driven application with dynamic UI updates, modular code structure, and maintainable programming practices.

---

# Features

- Select pizza size dynamically
- Choose crust type
- Add/remove toppings
- Real-time total price calculation
- Dynamic order summary updates
- Reset order functionality
- Clean and organized UI logic
- Centralized order summary refresh system

---

# Technical Highlights

## Centralized UI Update Logic

The project uses a centralized `UpdateOrderSummary()` method to refresh all order details and pricing from a single location, reducing code duplication and improving maintainability.

## Modular Function Design

Business logic is separated into small dedicated methods such as:

- `UpdateSize()`
- `UpdateToppings()`
- `UpdateCrustType()`
- `CalculateTotalPrice()`

This improves readability and scalability.

## Event-Driven Architecture

The application relies on Windows Forms event handling to provide responsive real-time UI updates whenever the user changes pizza options.

## Dynamic Pricing Using Control Tags

Prices are stored using control `Tag` properties instead of hardcoded values, making the pricing system easier to modify and maintain.

---

# Technologies Used

- C#
- Windows Forms
- .NET Framework
- Visual Studio

---

# Project Goals

This project was built to practice:

- Event-driven programming
- UI state management
- Clean code principles
- Modular programming
- Desktop application development with WinForms



# Author

Yazan Awamleh
