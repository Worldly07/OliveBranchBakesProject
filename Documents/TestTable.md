Olive Branch Bakes – Checkpoint 3A Test Table

Assigned Rules

Pricing Rule: P5 – Plan Ahead

Operations Rule: O1 – Pie Capacity

Seasonal Item: S3 – Sweet Potato Pie

Test Date Assumptions

The examples below use December 1, 2026, as the order date unless another date is specified.

Tax rate: 8.5%

Required Tests

T1 – Normal Guest Order

Purpose: Test a normal guest order with multiple products.

Items:

2 Sourdough Loaves: 2 × $7.50 = $15.00

6 Chocolate Chip Cookies: 6 × $2.25 = $13.50

1 Apple Pie: 1 × $22.00 = $22.00

Customer: Guest

Previous orders: Not applicable

Order date: December 1, 2026, 9:00 AM

Pickup date: December 4, 2026, 9:00 AM

Expected result:

Subtotal: $50.50

Discount: $0.00

Fees: $0.00

Tax: $50.50 × 0.085 = $4.2925

Total: $54.7925

Displayed total: $54.79

Order should be accepted.

T2 – Just Below Pricing Threshold

Purpose: Test an order placed just under seven days before pickup.

Items:

1 Apple Pie: $22.00

1 Custom Decorated Cake: $45.00

Customer: Guest

Order date: December 1, 2026, 9:00 AM

Pickup date: December 8, 2026, 8:59 AM

Expected result:

Subtotal: $67.00

Discount: $0.00

Fees: $0.00

Tax: $67.00 × 0.085 = $5.695

Total: $72.695

Displayed total: $72.70

Order should be accepted without the plan-ahead discount.

T3 – Exactly at Pricing Threshold

Purpose: Test the seven-day plan-ahead discount.

Items:

1 Apple Pie: $22.00

1 Custom Decorated Cake: $45.00

Customer: Guest

Order date: December 1, 2026, 9:00 AM

Pickup date: December 8, 2026, 9:00 AM

Expected result:

Subtotal: $67.00

Discount: 2 × $0.50 = $1.00

Discounted subtotal: $66.00

Fees: $0.00

Tax: $66.00 × 0.085 = $5.61

Total: $71.61

Order should be accepted.

T4 – Well Past Pricing Threshold

Purpose: Make sure the discount applies to every eligible pie and cake.

Items:

2 Apple Pies: $44.00

2 Custom Decorated Cakes: $90.00

Customer: Guest

Order date: December 1, 2026, 9:00 AM

Pickup date: December 15, 2026, 9:00 AM

Expected result:

Subtotal: $134.00

Discount: 4 × $0.50 = $2.00

Discounted subtotal: $132.00

Fees: $0.00

Tax: $132.00 × 0.085 = $11.22

Total: $143.22

Order should be accepted.

T5 – Guest Compared With Signed-In Customer

Purpose: Confirm that the same cart receives the same P5 discount for a guest and a signed-in customer.

Items:

1 Apple Pie: $22.00

1 Custom Decorated Cake: $45.00

Customer: Test once as a guest and once as a signed-in customer.

Previous orders: Signed-in customer has 3 previous orders.

Order date: December 1, 2026, 9:00 AM

Pickup date: December 8, 2026, 9:00 AM

Expected result for both:

Subtotal: $67.00

Discount: $1.00

Discounted subtotal: $66.00

Fees: $0.00

Tax: $5.61

Total: $71.61

Both orders should receive the same P5 discount because P5 does not depend on account status.

T6 – Pie Capacity Exactly at Limit

Purpose: Test the maximum of 12 pies for one pickup date.

Existing orders: 10 pies already reserved for the pickup date.

New cart:

2 Apple Pies: $44.00

Customer: Guest

Order date: December 1, 2026, 9:00 AM

Pickup date: December 4, 2026, 9:00 AM

Expected result:

Total pies: 10 + 2 = 12

Order should be accepted.

Remaining pie availability: 0.

Subtotal: $44.00

Discount: $0.00

Tax: $44.00 × 0.085 = $3.74

Total: $47.74

T7 – One Pie Over Capacity

Purpose: Confirm that an order exceeding the pie limit is blocked.

Existing orders: 12 pies already reserved for the pickup date.

New cart:

1 Apple Pie: $22.00

Customer: Guest

Order date: December 1, 2026, 9:00 AM

Pickup date: December 4, 2026, 9:00 AM

Expected result:

Total pies would be 13.

Order should be blocked.

Remaining availability: 0.

Display a friendly message explaining that no pies remain available for that pickup date.

No order should be saved.

T8 – Seasonal Item Outside Its Season

Purpose: Confirm that the seasonal item cannot be ordered outside its season.

Items:

1 Sweet Potato Pie: $21.00

Customer: Guest

Order date: December 31, 2026, 9:00 AM

Pickup date: January 1, 2027, 9:00 AM

Expected result:

Sweet Potato Pie is outside its November 1–December 31 season.

Order should be blocked.

Display a friendly seasonal availability message.

T9 – Empty Cart and Invalid Quantity

Purpose: Test invalid order input.

Items:

First attempt: Empty cart.

Second attempt: 1 Apple Pie with quantity 0.

Customer: Guest

Order date: December 1, 2026

Pickup date: December 4, 2026

Expected result:

Empty cart should be rejected.

Quantity 0 should be rejected.

Display friendly validation messages.

No invalid order should be saved.

T10 – December 25 Pickup

Purpose: Confirm that Christmas Day pickup is blocked.

Items:

1 Apple Pie: $22.00

Customer: Guest

Order date: December 20, 2026, 9:00 AM

Pickup date: December 25, 2026, 9:00 AM

Expected result:

Order should be blocked because December 25 is not an allowed pickup date.

Display a friendly message.

No order should be saved.

Additional Tests

T11 – Rush Fee

Purpose: Test the rush fee for an order placed less than 48 hours before pickup.

Items:

1 Chocolate Chip Cookie: $2.25

Customer: Guest

Order date: December 1, 2026, 9:00 AM

Pickup date: December 2, 2026, 9:00 PM

Time before pickup: 36 hours

Expected result:

Subtotal: $2.25

Discount: $0.00

Rush fee: $5.00

Taxable amount: $7.25

Tax: $7.25 × 0.085 = $0.61625

Total: $7.86625

Displayed total: $7.87

Order should be accepted.

T12 – Exactly 48 Hours Before Pickup

Purpose: Confirm that the rush fee does not apply at exactly 48 hours.

Items:

1 Apple Pie: $22.00

1 Custom Decorated Cake: $45.00

Customer: Guest

Order date: December 1, 2026, 9:00 AM

Pickup date: December 3, 2026, 9:00 AM

Expected result:

Subtotal: $67.00

Discount: $0.00

Rush fee: $0.00

Tax: $67.00 × 0.085 = $5.695

Total: $72.695

Displayed total: $72.70

Order should be accepted without a rush fee.