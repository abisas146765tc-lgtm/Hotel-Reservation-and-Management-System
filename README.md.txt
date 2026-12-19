# STAYSYNC — Hotel Reservation & Management System

A C# WinForms and SQL Server hotel management system featuring role-based access (`Super Admin` and `Front Desk`), BCrypt password hashing, repository-pattern data access, and complete end-to-end reservation, check-in, billing, check-out, and reporting workflows.

---

## Key Features

- **Role-Based Authentication:** Secure login with BCrypt password verification (`Super Admin` vs. `Front Desk` dashboards).
- **Reservation Management:** Create reservations with live room availability filtering, capacity checks, and date-overlap double-booking protection, plus search, status updates, and cancellations.
- **Check-In & Check-Out Workflow:** Verify guest IDs on arrival (`Confirmed` -> `CheckedIn`, Room -> `Occupied`) and settle balances on departure (`CheckedIn` -> `CheckedOut`, Room -> `Available` or `Maintenance`).
- **Billing & Payments:** Automatic subtotal and 12% VAT calculation, itemized invoice tracking (`Bills`), and payment recording (`Payments`).
- **Administration & Reporting:** Full CRUD for Rooms, Guests, Rate Plans, and Staff Users, plus filterable Revenue, Reservation, and Occupancy reports with CSV export.

---

## Setup Instructions

### 1. Create the Database
1. Open **SQL Server Management Studio (SSMS)** and connect to your local SQL Server instance (e.g., `(localdb)\MSSQLLocalDB`).
2. Open **`Hotel Reservation and Management System/Database/HotelDB.sql`** and click **Execute (`F5`)**.
   - This creates `HotelDB` along with all tables (`Users`, `Guests`, `Rooms`, `RatePlans`, `PromoCodes`, `Reservations`, `Bills`, `Payments`) and sample seed records.

### 2. Configure Local Connection & Initial Admin Credentials
1. In the root folder (next to `.sln`), copy **`dbconfig.example.txt`** and rename the copy to **`dbconfig.txt`** (already excluded by `.gitignore`).
2. Edit **`dbconfig.txt`** with your SQL Server connection string and initial `Super Admin` credentials:
   ```text
   Server=(localdb)\MSSQLLocalDB;Database=HotelDB;Trusted_Connection=True;TrustServerCertificate=True;
   AdminUser=admin
   AdminPass=admin123
