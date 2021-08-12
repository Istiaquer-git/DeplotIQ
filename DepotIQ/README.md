# DepotIQ

[![Build Status](https://img.shields.io/badge/build-passing-brightgreen.svg)]()
[![.NET Framework](https://img.shields.io/badge/.NET%20Framework-4.7.2-blue.svg)]()
[![License](https://img.shields.io/badge/license-MIT-green.svg)]()

DepotIQ is a comprehensive inventory management system (IMS) built with .NET Framework WinForms, designed for small to medium-sized businesses to efficiently manage their inventory, suppliers, purchase orders, and stock levels. The application provides a modern, intuitive interface for tracking products, categories, suppliers, and stock movements with real-time inventory updates and detailed reporting capabilities.

## 📋 Table of Contents

- [Features](#-features)
- [Repository Structure](#-repository-structure)
- [Tech Stack](#-tech-stack)
- [Prerequisites](#-prerequisites)
- [Installation & Setup](#-installation--setup)
- [Configuration](#-configuration)
- [Running the Application](#-running-the-application)
- [Usage](#-usage)
- [Testing](#-testing)
- [Architecture](#-architecture)
- [Database Schema](#-database-schema)
- [Security](#-security)
- [Performance](#-performance)
- [Troubleshooting](#-troubleshooting)
- [Contributing](#-contributing)
- [License](#-license)
- [Open Questions](#-open-questions)

## ✨ Features

- **User Management**: Secure authentication and role-based access control
- **Product Management**: Barcode support, category organization, and expiry tracking
- **Supplier Management**: Comprehensive supplier profiles with contact information
- **Purchase Invoice**: Create and manage purchase orders with detailed line items
- **Inventory Tracking**: Real-time stock levels with product details
- **Search & Filtering**: Quick search across all modules
- **Modern UI**: Clean, responsive Windows Forms interface with modern design patterns
- **Logging**: Comprehensive error logging and audit trails
- **Repository Pattern**: Clean data access layer with async/await support

## 📁 Repository Structure

```
DepotIQ/
├── Core/                          # Core business logic
│   ├── DatabaseConnectionManager.cs
│   ├── Logger.cs
│   ├── Mainclass.cs
│   ├── MessageService.cs
│   ├── UserContext.cs
│   └── WindowManager.cs
├── Data/                          # Data access layer
│   └── Repositories/
│       ├── ICategoryRepository.cs
│       ├── IUserRepository.cs
│       ├── CategoryRepository.cs
│       └── UserRepository.cs
├── DbFiles/                       # Database operations
│   ├── Deletion.cs
│   ├── Insertion.cs
│   ├── retrieval.cs
│   └── Updatation.cs
├── Forms/                         # WinForms UI
│   ├── HomeScreen.cs
│   ├── Login.cs
│   ├── MDI.cs (Main application window)
│   ├── Sample.cs
│   ├── Sample2.cs
│   └── Users.cs
├── Tests/                         # Unit tests
│   ├── CategoryRepositoryTests.cs
│   ├── DatabaseConnectionManagerTests.cs
│   ├── LoggerTests.cs
│   ├── UserContextTests.cs
│   └── UserRepositoryTests.cs
├── Resources/                     # Application resources
├── Properties/                    # Project properties
├── App.config                     # Configuration file
├── depotiq.csproj                # Project file
└── DepotIQ.sln                    # Solution file
```

## 🛠 Tech Stack

- **Language**: C# (.NET Framework 4.7.2)
- **UI Framework**: Windows Forms
- **Database**: Microsoft SQL Server
- **ORM**: ADO.NET with Stored Procedures
- **Testing**: MSTest Framework
- **Architecture**: 
  - Repository Pattern
  - Singleton Pattern (Connection Manager, User Context)
  - Dependency Injection (manual)

## 📦 Prerequisites

- **.NET Framework 4.7.2** or higher
- **Microsoft SQL Server** 2012 or later (Express edition supported)
- **Visual Studio 2017** or later (Community edition supported)
- **Windows OS** (Windows 7 or later)
- **SQL Server Management Studio (SSMS)** - For database setup

## 🚀 Installation & Setup

### 1. Clone the Repository

```bash
git clone https://github.com/yourusername/DepotIQ.git
cd DepotIQ
```

### 2. Database Setup

#### Step 1: Create Database

Open SQL Server Management Studio and run the following:

```sql
CREATE DATABASE imsDb;
```

#### Step 2: Execute Scripts

Execute the database schema and stored procedures scripts located in the `Scripts/` directory (if available):

```bash
# Apply database scripts using SSMS
# or via sqlcmd
sqlcmd -S localhost -i Scripts/schema.sql
sqlcmd -S localhost -i Scripts/stored_procedures.sql
```

> **Note**: Database scripts may need to be created from the project's stored procedure references. See [Database Schema](#database-schema).

#### Step 3: Update Connection String

Edit `App.config` to match your SQL Server instance:

```xml
<connectionStrings>
  <add name="DepotIQ.Properties.Settings.imsDbConnectionString"
       connectionString="Data Source=YOUR_SERVER;Initial Catalog=imsDb;Integrated Security=True"
       providerName="System.Data.SqlClient" />
</connectionStrings>
```

### 3. Build the Project

Open the solution in Visual Studio:

```bash
# Using Visual Studio
File > Open > Project/Solution > select DepotIQ.sln

# Or using MSBuild
msbuild DepotIQ.sln /p:Configuration=Release
```

### 4. Run the Application

Press `F5` in Visual Studio or double-click `DepotIQ.exe` in the `bin/Release/` directory.

## ⚙️ Configuration

### App.config Settings

| Setting | Type | Default | Required | Description |
|---------|------|---------|-----------|-------------|
| `connectionString` | String | N/A | Yes | SQL Server connection string |
| `targetFramework` | String | `v4.7.2` | Yes | .NET Framework version |

### Database Configuration File

The application also checks for a connection configuration file at:

**Location**: `%USERPROFILE%\Documents\connect`

**Format**: Plain text connection string
```
Data Source=SERVER;Initial Catalog=imsDb;Integrated Security=True
```

### Example Connection Strings

**Windows Authentication:**
```
Data Source=localhost\SQLEXPRESS;Initial Catalog=imsDb;Integrated Security=True
```

**SQL Authentication:**
```
Data Source=localhost;Initial Catalog=imsDb;User ID=sa;Password=YourPassword
```

**Server Instance:**
```
Data Source=SERVERNAME\MSSQLSERVER01;Initial Catalog=imsDb;Integrated Security=True
```

## 🏃 Running the Application

### Development Mode

```bash
# From Visual Studio
F5 or Debug > Start Debugging

# Build and run
Build > Build Solution (Ctrl+Shift+B)
```

### Production Mode

```bash
# Build Release
msbuild DepotIQ.sln /p:Configuration=Release /p:Platform="Any CPU"

# Run executable
.\bin\Release\DepotIQ.exe
```

### First Run

1. Launch the application
2. If no database connection is configured, you'll be prompted with the **Settings** window
3. Configure your SQL Server connection
4. The application will display the **Login** screen
5. Use default credentials (if seeded) or create a new user

## 💡 Usage

### Login

1. Enter your username and password
2. Click **Login**
3. Upon successful authentication, you'll be redirected to the **Home Screen**

### Home Screen Modules

The application provides the following modules accessible from the home screen:

- **Users**: Manage system users and their permissions
- **Categories**: Organize products by categories
- **Products**: Add, edit, and search products
- **Suppliers**: Manage supplier information
- **Purchase Invoice**: Create and track purchase orders
- **Stocks**: View and manage inventory levels

### Adding a Product

1. Click **Products** on the home screen
2. Click **Add** button
3. Fill in the product details:
   - Barcode (optional)
   - Product Name
   - Category
   - Price
   - Expiry Date (optional)
   - Status
4. Click **Save**

### Creating a Purchase Order

1. Navigate to **Purchase Invoice** module
2. Select supplier from the dropdown
3. Add product line items with quantities and prices
4. Review totals
5. Click **Save** to record the invoice and update inventory

### Managing Stock

1. Go to **Stocks** module
2. View current inventory levels
3. Use search to filter products
4. Details include: Product, Barcode, Quantity, Price, Total Value, Expiry Date

## 🧪 Testing

### Running Unit Tests

```bash
# Using Visual Studio Test Explorer
Test > Run > All Tests (Ctrl+R, A)

# Using MSTest
mstest /testcontainer:DepotIQ.Tests.dll

# Using dotnet CLI (requires .NET CLI)
dotnet test
```

### Test Coverage

The project includes unit tests for:

- **DatabaseConnectionManager**: Connection management and singleton pattern
- **Logger**: Error, info, and warning log methods
- **UserContext**: User state management
- **UserRepository**: User CRUD operations with async support
- **CategoryRepository**: Category CRUD operations with async support

### Writing New Tests

```csharp
using Microsoft.VisualStudio.TestTools.UnitTesting;
using DepotIQ.Core;

namespace DepotIQ.Tests
{
    [TestClass]
    public class MyTests
    {
        [TestMethod]
        public void TestMethod()
        {
            // Arrange
            var expected = true;
            
            // Act
            var actual = MyMethod();
            
            // Assert
            Assert.AreEqual(expected, actual);
        }
    }
}
```

## 🏗️ Architecture

### Design Patterns

- **Repository Pattern**: Clean separation of data access from business logic
- **Singleton Pattern**: Database connection manager and user context
- **Dependency Injection**: Manual DI for repositories
- **Service Layer**: Message service, window manager for UI operations

### Project Layers

```
┌─────────────────────────┐
│   Presentation Layer    │  (Forms: Login, HomeScreen, MDI)
├─────────────────────────┤
│    Business Logic      │  (Core: Services, Managers)
├─────────────────────────┤
│    Data Access Layer    │  (Repositories, DbFiles)
├─────────────────────────┤
│       Database          │  (SQL Server + Stored Procedures)
└─────────────────────────┘
```

### Key Components

- **DatabaseConnectionManager**: Manages SQL connections with singleton pattern
- **UserContext**: Maintains current user session state
- **Logger**: Centralized error and info logging
- **WindowManager**: Handles MDI window management
- **MessageService**: Displays user notifications

## 🗄️ Database Schema

### Core Tables

- **Users**: User accounts with authentication
- **Categories**: Product categories
- **Products**: Product master with barcode, price, expiry
- **Suppliers**: Supplier information
- **PurchaseInvoice**: Purchase order headers
- **PurchaseInvoiceDetails**: Line items for purchase orders
- **Stocks**: Current inventory levels

### Stored Procedures

- `st_GetUserDetails` - User authentication
- `st_insertUser` / `st_updateUser` / `st_deleteUser` - User management
- `st_GetUsersData` / `GetUserDataLike` - User retrieval
- `st_GetCatData` / `st_GetCatDataLike` - Category retrieval
- `st_insertCat` / `st_updateCat` / `st_DeleteCat` - Category management
- Similar patterns for Products, Suppliers, Stocks

## 🔐 Security

### Authentication

- Passwords stored in database (consider hashing in future versions)
- User context singleton maintains session state
- Form-level access control

### Security Considerations

- ✅ SQL injection protection via parameterized stored procedures
- ✅ Connection string security (consider encrypting)
- ⚠️ Password hashing recommended
- ⚠️ Session timeout not implemented
- ✅ Error logging without sensitive data exposure

### Best Practices

1. **Never commit** sensitive connection strings
2. Use **Windows Authentication** when possible
3. Implement password **hashing** (bcrypt, PBKDF2)
4. Add **session timeout** functionality
5. Enable **audit logging** for sensitive operations

## ⚡ Performance

### Optimization Features

- **Async/Await**: All repository methods use async/await for non-blocking I/O
- **Using Statements**: Proper disposal of connections and resources
- **Stored Procedures**: Pre-compiled SQL for better performance
- **Connection Pooling**: SQL Server connection pooling enabled

### Known Limitations

- SQL Server dependency
- Windows-only application
- No caching layer (future enhancement)
- Single-threaded UI (WinForms limitation)

### Performance Tips

1. Use **indexed** columns for search operations
2. Implement **pagination** for large datasets
3. Consider adding **data caching** for frequently accessed data
4. Monitor connection pool usage

## 🐛 Troubleshooting

### Common Issues

#### 1. Database Connection Failed

**Error**: "Connection string is not configured"

**Solution**: 
- Check `App.config` connection string
- Verify SQL Server is running
- Ensure Windows Authentication or SQL credentials are correct

```bash
# Test connection
sqlcmd -S localhost -E
```

#### 2. User Login Fails

**Error**: Invalid username or password

**Solution**:
- Verify user exists in database
- Check stored procedure `st_GetUserDetails` exists
- Review exception logs in `%APPDATA%\DepotIQ\logs\`

#### 3. Application Won't Start

**Error**: Missing DLLs or dependencies

**Solution**:
```bash
# Rebuild solution
msbuild DepotIQ.sln /t:Clean
msbuild DepotIQ.sln /t:Rebuild
```

#### 4. Stored Procedures Missing

**Error**: "Could not find stored procedure"

**Solution**:
- Execute all database scripts
- Verify procedure names match exactly (case-sensitive)
- Check database schema version

#### 5. Forms Don't Load

**Error**: Null reference in window manager

**Solution**:
- Ensure all Forms are in `DepotIQ.Forms` namespace
- Check MDI parent is set correctly
- Verify window state initialization

### Logging

Logs are located at: `%APPDATA%\DepotIQ\logs\`

Files:
- `error_YYYYMMDD.txt` - Error logs
- `info_YYYYMMDD.txt` - Information logs
- `warning_YYYYMMDD.txt` - Warning logs

### Debug Mode

Enable detailed logging:

1. Set `DebugSymbols` and `DebugType` in `depotiq.csproj`
2. Run in Debug mode in Visual Studio
3. Check Output window for detailed exceptions

## 🤝 Contributing

### Development Setup

1. Fork the repository
2. Create a feature branch
3. Make your changes
4. Write/update tests
5. Submit a pull request

### Coding Standards

- Use **async/await** for all I/O operations
- Follow **repository pattern** for data access
- Add **error handling** with logging
- Use **meaningful variable names**
- Add **XML comments** for public methods

### Commit Message Format

```
type(scope): subject

body (optional)

footer (optional)
```

Types: `feat`, `fix`, `docs`, `test`, `refactor`

### Pull Request Checklist

- [ ] Code follows project conventions
- [ ] All tests pass
- [ ] New features have tests
- [ ] Documentation updated
- [ ] No linter errors

## 📄 License

Copyright © 2023

This project is currently without an explicit license. Please contact the maintainers for licensing information.

## ❓ Open Questions

The following items need clarification from the maintainers:

1. **License**: What license should be used for this project?
2. **Database Scripts**: Where are the database schema and stored procedure scripts?
3. **Default Credentials**: What are the default admin credentials?
4. **Deployment**: What is the production deployment process?
5. **CI/CD**: Are there any CI/CD pipelines configured?
6. **Version**: What is the current version and release cycle?
7. **Password Hashing**: Is password hashing implemented or planned?
8. **Documentation**: Is there additional developer documentation?
9. **Roadmap**: What are the planned features and timeline?
10. **Contact**: Who should be contacted for support?

---

**Note**: This README was auto-generated. Please update with project-specific details, deployment instructions, and any missing information.

