# SOLID Principles & Design Patterns in .NET

## 📌 Project Overview
This repository contains two assignments demonstrating the implementation of:
1. SOLID Principles in a reporting system
2. Design Patterns (Factory Pattern) in a document creation system

The project is implemented using C# (.NET Console Application) with a focus on clean code, maintainability, and real-world design practices.

---

# 📁 Project Structure

## 🔹 Assignment 1: SOLID Principles
- Program.cs → Handles user input and execution
- ReportClasses.cs → Contains all interfaces and classes
- ReportTests.cs → Contains simple unit test cases

## 🔹 Assignment 2: Design Pattern (Factory Pattern)
- Program.cs → Handles user input
- DocumentClasses.cs → Contains factory and document classes

---

# 🧠 Assignment 1: SOLID Principles

## ✔ Implemented Principles

### 1. Single Responsibility Principle (SRP)
- ReportGenerator → Generates report
- ReportSaver → Saves report

### 2. Open/Closed Principle (OCP)
- IReportFormatter interface allows new formats without modifying existing code

### 3. Liskov Substitution Principle (LSP)
- PDFReport and ExcelReport can replace base Report class

### 4. Interface Segregation Principle (ISP)
- IReport contains only required methods

### 5. Dependency Inversion Principle (DIP)
- ReportService depends on abstractions (interfaces)

---

## ▶ How to Run (Assignment 1)

1. Open project in Visual Studio
2. Run Program.cs
3. Enter:
   - Report type (1 or 2)
   - File name
4. Output file will be created
5. Tests will run automatically

---

## ✅ Sample Output

==== REPORT SYSTEM ====
1. PDF Report
2. Excel Report
Enter your choice: 1
Enter file name: report.txt
Report saved successfully in file: report.txt
Process Completed!

=== Running Tests ===
PDF Report Test Passed
Excel Report Test Passed
Formatter Test Passed
=== Testing Completed ===

---

# 🧠 Assignment 2: Factory Pattern

## ✔ Pattern Used: Factory Pattern

The Factory Pattern is used to create objects without exposing the creation logic.

### Classes:
- IDocument → Interface
- PDFDocument, WordDocument → Concrete classes
- DocumentFactory → Creates objects based on input

---

## ▶ How to Run (Assignment 2)

1. Run Program.cs
2. Enter document type:
   - pdf
   - word
3. Corresponding document will open

---

## ✅ Sample Output

==== DOCUMENT FACTORY SYSTEM ====
Enter document type (pdf/word): pdf
Opening PDF Document...
Process Completed!

---

# 🎯 Key Features

- Clean and modular code structure
- Follows SOLID principles
- Demonstrates Factory Design Pattern
- Includes basic testing
- Easy to understand and extend

---

# 🧪 Testing

- Basic test cases implemented in Assignment 1
- Verifies:
  - Report generation
  - Formatter functionality

---

# 🛠 Technologies Used

- C#
- .NET Console Application
- Visual Studio

---

# 📌 Conclusion

This project demonstrates how SOLID principles improve code maintainability and how design patterns like Factory simplify object creation in real-world applications.
