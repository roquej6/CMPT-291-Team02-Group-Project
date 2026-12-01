# CMPT-291-Team02-Group-Project

====================
Overview
====================
This movie rental application is a C# windows form application that will work with a 
SQL server database. It provides screens for movie related managment.

====================
Technology
====================
- C#
- Windows Forms
- Microsoft SQL Server
- Microsoft.data.SqlClient to access the database

====================
Prerequisite requirments
====================

- You must have Visual Studios 2022 downloaded, and the .NET framework installed
- Microsoft SQL server installed and running
- SQL Server Managment Studio (SSMS) so you can execute the SQL scripts

====================
Database setup
====================

1. Start your SQL server
2. Open SSMS and connect to the server
3. Create/restore the projects database
3. Create the required tables by running the SQL create script
4. Insert data into the tables by running the SQL insert script
5. Make sure that the database is named MovieRental_Team02 (The application expects this
   name and it is required for the app to run)

====================
Database connection string
====================

ConnString = 
        @"Server=localhost;Database=MovieRental_Team02;"+
        @"Trusted_Connection=True;TrustServerCertificate=True;";

Note: If your SQL server is not availabe as local host, update the server value in db.cs
      to match your SQL server instance name.

====================
Opening and running the application
====================

1. Download/clone the project repository
2. Open the .sln file in VS 2022
3. Make sure the database has been created and that the connection string points to the
   correct SQL server instance and database
4. Build the solution using Build --> Build Solution
5. Run the application by pressing the green start button at the top of the screen
