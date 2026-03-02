# 🥕 Carrot POS System

**A Modular, Theme-Aware Point-of-Sale Solution for Modern Restaurants.**

Carrot POS is a desktop-based management system engineered for stability and speed. Built using C# Windows Forms (WFA), it features a clean, domain-driven architecture designed to handle high-frequency restaurant transactions with ease.

## 🚀 Core Features

- **Smart Menu Management:** CRUD operations for categories and items with image support.
- **Dynamic Table Tracking:** Real-time status updates (Available, Occupied, Reserved).
- **Streamlined Ordering:** Automated total calculations, item modifiers, and tax/discount logic.
- **Reliable Backend:** Centralized DB connection service with strict error handling.
- **Custom UI Components:** Theme-aware primitives (SleekButton, StyledChart) for a consistent user experience.

## 🛠️ Tech Stack

- **Language:** C#
- **Framework:** .NET Windows Forms
- **Database:** SQL Server (Relational DB Design)
- **Architecture:** Service-Pattern (Decoupling UI from Business Logic)

## 📁 Project Structure

The project follows a strict organizational pattern to ensure maintainability:

```text
├── /Forms/              # Main application windows (Splash, Login, Main)
├── /UserControls/       # Modular UI components (Menu, Table, Order)
├── /Models/             # Plain data classes (MenuItem, Table, Order)
├── /Services/           # Business logic & DB Connection (The "Brain")
├── /Resources/          # Embedded assets and icons
└── /Styled/             # Theme-aware custom UI primitives
