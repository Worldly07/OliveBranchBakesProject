Olive Branch Bakes – Design Decisions

Decision 1: Use JSON for Data Storage

Date: November 30, 2026

Decision: Use JSON instead of SQLite to save and load bakery data.

Files and methods:

Services/DataStore.cs

Save()

Load()

AddSeedData()

What the code does:

The DataStore class keeps lists of customers, products, orders, and order items. The Save method converts the data into JSON and writes it to BakeryData.json. The Load method reads the saved JSON file and restores the lists. If the file does not exist, AddSeedData creates sample bakery data and Save stores it.

Why this decision fits the bakery:

JSON provides a straightforward way to save the bakery's information without requiring a database setup. It is suitable for the current project because the bakery needs to keep customer, menu, and order information between application sessions.

Rejected alternative:

SQLite was considered but not selected because it would require additional database setup and SQL commands. JSON is simpler for the current project.

Supporting test ID:

T13 – Save and reload data. Save the sample bakery data, close the application, reopen it, and verify that the customers, products, orders, and order items are still present.

