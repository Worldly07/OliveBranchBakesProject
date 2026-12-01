using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using OliveBranchBakesProject.Models;
using OliveBranchBakesProject.Services;



namespace OliveBranchBakesProject.Forms
{
    public partial class OrderSummaryForm : Form
    {

        private Cart cart;
        private DataStore store;
        private string customerName;
        private string customerPhone;
        private string allergies;
        public OrderSummaryForm()
        {

            InitializeComponent();
        }

       public OrderSummaryForm(
        Cart shoppingCart,
          DataStore dataStore,
          string name,
         string phone,
         string allergyInfo)
        {
            InitializeComponent();

            cart = shoppingCart;
            store = dataStore;
            customerName = name;
            customerPhone = phone;
            allergies = allergyInfo;

            DisplayOrder();
        }
        private void DisplayOrder()
        {
            lblSummaryItems.Text = "";

            foreach (OrderItem item in cart.Items)
            {
                foreach (Product product in store.Products)
                {
                    if (item.ProductId == product.ProductId)
                    {
                        lblSummaryItems.Text +=
                            product.ProductName + " x " +
                            item.Quantity + " - $" +
                            (product.Price * item.Quantity).ToString("0.00") +
                            Environment.NewLine;
                    }
                }
            }

            decimal subtotal = cart.GetSubtotal(store.Products);

            lblSubtotal.Text = "Subtotal: $" + subtotal.ToString("0.00");

            lblSummaryAllergies.Text = "Allergies: " + allergies;
        }
        


        private void btnBack_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void grpSummary_Enter(object sender, EventArgs e)
        {

        }

        private void btnConfirm_Click(object sender, EventArgs e)
        {
            if (cart.Items.Count == 0)
            {
                MessageBox.Show("Your cart is empty.");
                return;
            }

            store.Save();
            int customerId = store.Customers.Count + 1;

            Customer customer = new Customer(
                customerId.ToString(),
                customerName,
                "",
                customerPhone
                
            );

            store.Customers.Add(customer);

            int orderId = 1;

            foreach (Order order in store.Orders)
            {
                if (order.OrderId >= orderId)
                {
                    orderId = order.OrderId + 1;
                }
            }

            Order newOrder = new Order
            {
                OrderId = orderId,
                CustomerId = int.Parse(customer.CustomerId),
                OrderDate = DateTime.Today,
                PickupDate = DateTime.Today.AddDays(3),
                Status = "Pending",
                SpecialInstructions = allergies
            };

            store.Orders.Add(newOrder);

            int itemId = 1;

            foreach (OrderItem item in store.OrderItems)
            {
                if (item.OrderItemId >= itemId)
                {
                    itemId = item.OrderItemId + 1;
                }
            }

            foreach (OrderItem item in cart.Items)
            {
                store.OrderItems.Add(new OrderItem
                {
                    OrderItemId = itemId,
                    OrderId = orderId,
                    ProductId = item.ProductId,
                    Quantity = item.Quantity
                });

                itemId++;
            }

            store.Save();

            MessageBox.Show("Your order was saved!");

            this.Close();

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void lblSummaryItems_Click(object sender, EventArgs e)
        {

        }

        private void lblSummaryAllergies_Click(object sender, EventArgs e)
        {

        }
    }
}
