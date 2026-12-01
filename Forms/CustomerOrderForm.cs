using OliveBranchBakesProject.Models;
using OliveBranchBakesProject.Services;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.TextBox;


namespace OliveBranchBakesProject.Forms
{
    public partial class CustomerOrderForm : Form
    {
        private Cart shoppingCart = new Cart();
        private DataStore store = new DataStore();
        public CustomerOrderForm()
        {
            InitializeComponent();
            LoadSeasonalProducts();
            LoadCategories();
        }
        private void SetCartQuantity(int productId, int quantity)
        {
            shoppingCart.ChangeQuantity(productId, 0);
            shoppingCart.AddItem(productId, quantity);
        }

        private void LoadCategories()
        {
            cboCategory.Items.Clear();

            cboCategory.Items.Add("Breads");
            cboCategory.Items.Add("Cookies");
            cboCategory.Items.Add("Muffins");
            cboCategory.Items.Add("Pastries");
            cboCategory.Items.Add("Pies");
            cboCategory.Items.Add("Cakes");
            cboCategory.Items.Add("Extras");

            cboCategory.SelectedIndex = 0;
        }


        private void DisplayCart()
        {
            lstCartItems.Items.Clear();

            foreach (OrderItem item in shoppingCart.Items)
            {
                foreach (Product product in store.Products)
                {
                    if (item.ProductId == product.ProductId)
                    {
                        lstCartItems.Items.Add(
                            product.ProductName + " x " +
                            item.Quantity + " - $" +
                            (product.Price * item.Quantity).ToString("0.00")
                        );
                    }
                }
            }
        }

        private void UpdateCart()
        {
            decimal subtotal = shoppingCart.GetSubtotal(store.Products);

            lblOrderSubtotal.Text =
                "Subtotal: $" + subtotal.ToString("0.00");

            DisplayCart();
        }

        private void LoadSeasonalProducts()
        {
            DataStore store = new DataStore();
            store.Load();

            List<Product> products = store.GetMenuProducts();

            lblSweetPotatoPie.Visible = false;
            numSweetPotatoPie.Visible = false;

            foreach (Product product in products)
            {
                if (product.ProductId == 16)
                {
                    lblSweetPotatoPie.Visible = true;
                    numSweetPotatoPie.Visible = true;
                }
            }
        }












        private void btnReviewOrder_Click(object sender, EventArgs e)
        {
            UpdateCart();
            OrderSummaryForm summaryForm =
       new OrderSummaryForm(
           shoppingCart,
           store,
           txtCustomerName.Text,
           txtPhone.Text,
           txtAllergies.Text
       );

            summaryForm.ShowDialog();
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            this.Close();

        }

        private void txtCustomerName_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtPhone_TextChanged(object sender, EventArgs e)
        {

        }

        private void grpProducts_Enter(object sender, EventArgs e)
        {

        }

        private void numCookies_ValueChanged(object sender, EventArgs e)
        {
            SetCartQuantity(2, (int)numCookies.Value);

            UpdateCart();
        }

        private void numCinnamonRolls_ValueChanged(object sender, EventArgs e)
        {
            SetCartQuantity(4, (int)numCinnamonRolls.Value);
            UpdateCart();
        }

        private void txtAllergies_TextChanged(object sender, EventArgs e)
        {

        }

        private void numSweetPotatoPie_ValueChanged(object sender, EventArgs e)
        {
            SetCartQuantity(16, (int)numSweetPotatoPie.Value);
            UpdateCart();
        }

        private void cboCategory_SelectedIndexChanged(object sender, EventArgs e)
        {
            store.Load();

            lstCategoryProducts.Items.Clear();

            List<Product> products =
                store.GetProductsByCategory(cboCategory.Text);

            foreach (Product product in products)
            {
                lstCategoryProducts.Items.Add(
                    product.ProductName + " - $" +
                    product.Price.ToString("0.00")
                );
            }
        }

        private void lstCategoryProducts_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void btnAddCategoryProduct_Click(object sender, EventArgs e)
        {
            if (lstCategoryProducts.SelectedIndex == -1)
            {
                MessageBox.Show("Please select a product.");
                return;
            }

            string selectedProduct = lstCategoryProducts.SelectedItem.ToString();
            string productName = selectedProduct.Split('-')[0].Trim();

            foreach (Product product in store.Products)
            {
                if (product.ProductName == productName)
                {
                    if (!product.IsAvailable)
                    {
                        MessageBox.Show("This product is unavailable.");
                        return;
                    }

                    if (product.SeasonStart != DateTime.MinValue &&
                        (product.SeasonStart > DateTime.Today ||
                         product.SeasonEnd < DateTime.Today))
                    {
                        MessageBox.Show("This product is outside its season.");
                        return;
                    }

                    shoppingCart.AddItem(product.ProductId, (int)numCategoryQuantity.Value);

                    UpdateCart();

                    MessageBox.Show("Product added to cart!");
                    return;
                }
            }

            MessageBox.Show("Product could not be found.");
        }

        private void btnRemoveCartItem_Click(object sender, EventArgs e)
        {
            if (lstCartItems.SelectedIndex == -1)
            {
                MessageBox.Show("Please select an item to remove.");
                return;
            }

            string selectedItem = lstCartItems.SelectedItem.ToString();
            string productName = selectedItem.Split('x')[0].Trim();

            foreach (Product product in store.Products)
            {
                if (product.ProductName == productName)
                {
                    shoppingCart.RemoveItem(product.ProductId);
                    break;
                }
            }

            UpdateCart();
        }
    }
}

    

