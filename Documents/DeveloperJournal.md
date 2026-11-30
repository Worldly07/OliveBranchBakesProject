Olive Branch Bakes – Developer Journal

Work Session 1

Date: November 30, 2026

Time spent: Record your actual time.

Work Completed

Created and organized the project folders.

Created the Customer, Product, Order, and OrderItem model classes.

Added the DataStore class in the Services folder.

Added lists to store customers, products, orders, and order items.

Chose JSON for saving and loading application data.

Added the JavaScriptSerializer reference through System.Web.Extensions.

Created sample menu data with 16 products.

Added 3 sample customer accounts.

Added 8 sample orders across multiple pickup dates.

Added 12 order items.

Problems Encountered

I initially had a few build errors in DataStore.cs. One error happened because the Orders list was initialized with the wrong type. I also had an issue with the Customer class because JavaScriptSerializer needed a parameterless constructor.

Another problem occurred when the application continued showing only 2 orders even though I had added 8 sample orders. I investigated the seed data and the saved JSON file to determine whether the application was loading old data.

How I Solved Them

Corrected the Orders list to use List<Order>.

Added a parameterless constructor to Customer.

Added the missing code for Order 7.

Used the Save and Load methods to test JSON persistence.

Rebuilt the project after correcting the code.


Next Steps

Verify that all 8 orders save and reload correctly.

Finish the required project documentation.

Review the hand-calculated test cases.

Continue implementing the ordering and pricing logic.

Commit the completed work to GitHub.