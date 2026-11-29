# Inventory Management System

A desktop-based Inventory Management System developed using C#, Windows Forms, Object-Oriented Programming (OOP), and Microsoft SQL Server.

## Getting Started

### Requirements
- Visual Studio 2022
- .NET Framework 4.8
- Microsoft SQL Server
- SQL Server Management Studio (SSMS)

### Database Setup

1. Open SQL Server Management Studio.
2. Connect to your SQL Server instance.
3. Execute the `InventoryDB.sql.txt` script included in this repository.
4. Update the connection string in `Inventory.cs` according to your SQL Server instance.

**Database:** `InventoryDB`  
**Table:** `Products`

| Column | Data Type |
|---|---|
| Id | VARCHAR(20) |
| Name | VARCHAR(100) |
| Price | DECIMAL(10,2) |
| Quantity | INT |
| Type | VARCHAR(20) |
| ExpiryDate | DATE (NULL allowed) |

## Run the Application

1. Open `InventoryManagement.slnx` in Visual Studio.
2. Ensure the database is configured.
3. Build the solution.
4. Press **F5** to run the application.

## Architecture

The application uses an abstract `Product` base class with two derived classes.

```text
                 Product (Abstract)
                  /            \
                 /              \
        GeneralProduct     PerishableProduct

                 Inventory
                     |
              SQL Server Database
```

## Features and Functionalities

- **Add:** Add new products to the inventory.
- **View:** Display product records using DataGridView.
- **Update:** Modify existing product information.
- **Delete:** Remove products after confirmation.
- **Search:** Find products using the search field.
- **Clear:** Reset input fields without deleting stored records.
- **Stock Value:** Calculate the total inventory value.
- **Perishable Products:** Track expiry dates and apply pricing rules.

## Screenshots

### Main Application Interface

The main interface allows users to enter product details, manage inventory records, search for products, and view total stock value.

![Main Application Interface](Screenshots/main-interface.png)

## OOP Concepts

- **Encapsulation:** Managing product data through properties and validation.
- **Inheritance:** GeneralProduct and PerishableProduct inherit from Product.
- **Abstraction:** Product is an abstract base class.
- **Polymorphism:** Derived classes override members such as `Type`, `FinalPrice`, and `Note`.

## Project Structure

| File | Description |
|---|---|
| Program.cs | Application entry point |
| Form1.cs | Main form logic |
| Product.cs | Abstract product class |
| GeneralProduct.cs | General product class |
| PerishableProduct.cs | Perishable product class |
| Inventory.cs | Inventory and database operations |
| InventoryDB.sql.txt | Database setup script |

## Notes

- Product IDs must be unique.
- General products do not use expiry-date tracking.
- Perishable products receive a 20% discount when expiring within three days and have zero final price after expiry.
- The database connection string must match the local SQL Server instance.

## Author

**Kyaching Prue Chowdhury**  
Department of Computer Science and Engineering  
American International University-Bangladesh (AIUB)

**Course:** Object Oriented Programming 2 (OOP2)  
**Assignment:** Individual Assignment
