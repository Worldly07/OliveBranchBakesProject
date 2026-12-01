namespace OliveBranchBakesProject.Forms
{
    partial class CustomerOrderForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.lblTitle = new System.Windows.Forms.Label();
            this.lblSubtitle = new System.Windows.Forms.Label();
            this.lblCustomerName = new System.Windows.Forms.Label();
            this.lblPhone = new System.Windows.Forms.Label();
            this.txtCustomerName = new System.Windows.Forms.TextBox();
            this.txtPhone = new System.Windows.Forms.TextBox();
            this.grpProducts = new System.Windows.Forms.GroupBox();
            this.numCookies = new System.Windows.Forms.NumericUpDown();
            this.numCinnamonRolls = new System.Windows.Forms.NumericUpDown();
            this.lblCinnamonRolls = new System.Windows.Forms.Label();
            this.lblCookies = new System.Windows.Forms.Label();
            this.lblAllergies = new System.Windows.Forms.Label();
            this.txtAllergies = new System.Windows.Forms.TextBox();
            this.btnReviewOrder = new System.Windows.Forms.Button();
            this.btnBack = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.lblSweetPotatoPie = new System.Windows.Forms.Label();
            this.numSweetPotatoPie = new System.Windows.Forms.NumericUpDown();
            this.lblOrderSubtotal = new System.Windows.Forms.Label();
            this.cboCategory = new System.Windows.Forms.ComboBox();
            this.lstCategoryProducts = new System.Windows.Forms.ListBox();
            this.btnAddCategoryProduct = new System.Windows.Forms.Button();
            this.numCategoryQuantity = new System.Windows.Forms.NumericUpDown();
            this.lstCartItems = new System.Windows.Forms.ListBox();
            this.btnRemoveCartItem = new System.Windows.Forms.Button();
            this.grpProducts.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numCookies)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numCinnamonRolls)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numSweetPotatoPie)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numCategoryQuantity)).BeginInit();
            this.SuspendLayout();
            // 
            // lblTitle
            // 
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 21.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTitle.ForeColor = System.Drawing.Color.SaddleBrown;
            this.lblTitle.Location = new System.Drawing.Point(71, 19);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(600, 50);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "Place Your Order";
            this.lblTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblSubtitle
            // 
            this.lblSubtitle.Location = new System.Drawing.Point(71, 69);
            this.lblSubtitle.Name = "lblSubtitle";
            this.lblSubtitle.Size = new System.Drawing.Size(600, 30);
            this.lblSubtitle.TabIndex = 1;
            this.lblSubtitle.Text = "Choose your favorites, made with care.";
            this.lblSubtitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblCustomerName
            // 
            this.lblCustomerName.AutoSize = true;
            this.lblCustomerName.BackColor = System.Drawing.Color.Ivory;
            this.lblCustomerName.Location = new System.Drawing.Point(150, 126);
            this.lblCustomerName.Name = "lblCustomerName";
            this.lblCustomerName.Size = new System.Drawing.Size(66, 17);
            this.lblCustomerName.TabIndex = 2;
            this.lblCustomerName.Text = "Full Name";
            // 
            // lblPhone
            // 
            this.lblPhone.AutoSize = true;
            this.lblPhone.BackColor = System.Drawing.Color.Ivory;
            this.lblPhone.Location = new System.Drawing.Point(134, 177);
            this.lblPhone.Name = "lblPhone";
            this.lblPhone.Size = new System.Drawing.Size(96, 17);
            this.lblPhone.TabIndex = 3;
            this.lblPhone.Text = "Phone Number";
            // 
            // txtCustomerName
            // 
            this.txtCustomerName.BackColor = System.Drawing.SystemColors.ControlLightLight;
            this.txtCustomerName.Location = new System.Drawing.Point(132, 146);
            this.txtCustomerName.Multiline = true;
            this.txtCustomerName.Name = "txtCustomerName";
            this.txtCustomerName.Size = new System.Drawing.Size(154, 20);
            this.txtCustomerName.TabIndex = 4;
            this.txtCustomerName.TextChanged += new System.EventHandler(this.txtCustomerName_TextChanged);
            // 
            // txtPhone
            // 
            this.txtPhone.BackColor = System.Drawing.SystemColors.ControlLightLight;
            this.txtPhone.Location = new System.Drawing.Point(130, 197);
            this.txtPhone.Multiline = true;
            this.txtPhone.Name = "txtPhone";
            this.txtPhone.Size = new System.Drawing.Size(161, 20);
            this.txtPhone.TabIndex = 5;
            this.txtPhone.TextChanged += new System.EventHandler(this.txtPhone_TextChanged);
            // 
            // grpProducts
            // 
            this.grpProducts.BackColor = System.Drawing.Color.Ivory;
            this.grpProducts.Controls.Add(this.btnRemoveCartItem);
            this.grpProducts.Controls.Add(this.lstCartItems);
            this.grpProducts.Controls.Add(this.lblOrderSubtotal);
            this.grpProducts.Controls.Add(this.numSweetPotatoPie);
            this.grpProducts.Controls.Add(this.lblSweetPotatoPie);
            this.grpProducts.Controls.Add(this.numCookies);
            this.grpProducts.Controls.Add(this.numCinnamonRolls);
            this.grpProducts.Controls.Add(this.lblCinnamonRolls);
            this.grpProducts.Controls.Add(this.lblCookies);
            this.grpProducts.Location = new System.Drawing.Point(56, 393);
            this.grpProducts.Name = "grpProducts";
            this.grpProducts.Size = new System.Drawing.Size(615, 211);
            this.grpProducts.TabIndex = 6;
            this.grpProducts.TabStop = false;
            this.grpProducts.Text = "Bakery Selections";
            this.grpProducts.Enter += new System.EventHandler(this.grpProducts_Enter);
            // 
            // numCookies
            // 
            this.numCookies.Location = new System.Drawing.Point(152, 39);
            this.numCookies.Name = "numCookies";
            this.numCookies.Size = new System.Drawing.Size(120, 25);
            this.numCookies.TabIndex = 3;
            this.numCookies.ValueChanged += new System.EventHandler(this.numCookies_ValueChanged);
            // 
            // numCinnamonRolls
            // 
            this.numCinnamonRolls.Location = new System.Drawing.Point(152, 71);
            this.numCinnamonRolls.Name = "numCinnamonRolls";
            this.numCinnamonRolls.Size = new System.Drawing.Size(120, 25);
            this.numCinnamonRolls.TabIndex = 2;
            this.numCinnamonRolls.ValueChanged += new System.EventHandler(this.numCinnamonRolls_ValueChanged);
            // 
            // lblCinnamonRolls
            // 
            this.lblCinnamonRolls.AutoSize = true;
            this.lblCinnamonRolls.Location = new System.Drawing.Point(48, 73);
            this.lblCinnamonRolls.Name = "lblCinnamonRolls";
            this.lblCinnamonRolls.Size = new System.Drawing.Size(98, 17);
            this.lblCinnamonRolls.TabIndex = 1;
            this.lblCinnamonRolls.Text = "Cinnamon Rolls";
            // 
            // lblCookies
            // 
            this.lblCookies.AutoSize = true;
            this.lblCookies.Location = new System.Drawing.Point(6, 41);
            this.lblCookies.Name = "lblCookies";
            this.lblCookies.Size = new System.Drawing.Size(146, 17);
            this.lblCookies.TabIndex = 0;
            this.lblCookies.Text = "Chocolate Chip Cookies";
            // 
            // lblAllergies
            // 
            this.lblAllergies.AutoSize = true;
            this.lblAllergies.BackColor = System.Drawing.Color.Ivory;
            this.lblAllergies.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblAllergies.Location = new System.Drawing.Point(85, 607);
            this.lblAllergies.Name = "lblAllergies";
            this.lblAllergies.Size = new System.Drawing.Size(224, 17);
            this.lblAllergies.TabIndex = 7;
            this.lblAllergies.Text = "Food Allergies or Dietary Concerns";
            // 
            // txtAllergies
            // 
            this.txtAllergies.BackColor = System.Drawing.SystemColors.ControlLightLight;
            this.txtAllergies.Location = new System.Drawing.Point(48, 649);
            this.txtAllergies.Multiline = true;
            this.txtAllergies.Name = "txtAllergies";
            this.txtAllergies.Size = new System.Drawing.Size(400, 70);
            this.txtAllergies.TabIndex = 8;
            this.txtAllergies.TextChanged += new System.EventHandler(this.txtAllergies_TextChanged);
            // 
            // btnReviewOrder
            // 
            this.btnReviewOrder.BackColor = System.Drawing.Color.OliveDrab;
            this.btnReviewOrder.ForeColor = System.Drawing.Color.White;
            this.btnReviewOrder.Location = new System.Drawing.Point(65, 730);
            this.btnReviewOrder.Name = "btnReviewOrder";
            this.btnReviewOrder.Size = new System.Drawing.Size(180, 48);
            this.btnReviewOrder.TabIndex = 9;
            this.btnReviewOrder.Text = "Review Order";
            this.btnReviewOrder.UseVisualStyleBackColor = false;
            this.btnReviewOrder.Click += new System.EventHandler(this.btnReviewOrder_Click);
            // 
            // btnBack
            // 
            this.btnBack.BackColor = System.Drawing.Color.SaddleBrown;
            this.btnBack.ForeColor = System.Drawing.Color.White;
            this.btnBack.Location = new System.Drawing.Point(264, 730);
            this.btnBack.Name = "btnBack";
            this.btnBack.Size = new System.Drawing.Size(180, 48);
            this.btnBack.TabIndex = 10;
            this.btnBack.Text = "Back to Welcome Screen";
            this.btnBack.UseVisualStyleBackColor = false;
            this.btnBack.Click += new System.EventHandler(this.btnBack_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(0, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(43, 17);
            this.label1.TabIndex = 11;
            this.label1.Text = "label1";
            // 
            // lblSweetPotatoPie
            // 
            this.lblSweetPotatoPie.AutoSize = true;
            this.lblSweetPotatoPie.Location = new System.Drawing.Point(41, 111);
            this.lblSweetPotatoPie.Name = "lblSweetPotatoPie";
            this.lblSweetPotatoPie.Size = new System.Drawing.Size(105, 17);
            this.lblSweetPotatoPie.TabIndex = 4;
            this.lblSweetPotatoPie.Text = "Sweet Potato Pie";
            // 
            // numSweetPotatoPie
            // 
            this.numSweetPotatoPie.Location = new System.Drawing.Point(152, 103);
            this.numSweetPotatoPie.Name = "numSweetPotatoPie";
            this.numSweetPotatoPie.Size = new System.Drawing.Size(120, 25);
            this.numSweetPotatoPie.TabIndex = 5;
            this.numSweetPotatoPie.ValueChanged += new System.EventHandler(this.numSweetPotatoPie_ValueChanged);
            // 
            // lblOrderSubtotal
            // 
            this.lblOrderSubtotal.AutoSize = true;
            this.lblOrderSubtotal.Location = new System.Drawing.Point(159, 155);
            this.lblOrderSubtotal.Name = "lblOrderSubtotal";
            this.lblOrderSubtotal.Size = new System.Drawing.Size(94, 17);
            this.lblOrderSubtotal.TabIndex = 6;
            this.lblOrderSubtotal.Text = "Subtotal: $0:00";
            // 
            // cboCategory
            // 
            this.cboCategory.FormattingEnabled = true;
            this.cboCategory.Location = new System.Drawing.Point(266, 267);
            this.cboCategory.Name = "cboCategory";
            this.cboCategory.Size = new System.Drawing.Size(121, 25);
            this.cboCategory.TabIndex = 12;
            this.cboCategory.SelectedIndexChanged += new System.EventHandler(this.cboCategory_SelectedIndexChanged);
            // 
            // lstCategoryProducts
            // 
            this.lstCategoryProducts.FormattingEnabled = true;
            this.lstCategoryProducts.ItemHeight = 17;
            this.lstCategoryProducts.Location = new System.Drawing.Point(264, 298);
            this.lstCategoryProducts.Name = "lstCategoryProducts";
            this.lstCategoryProducts.Size = new System.Drawing.Size(137, 89);
            this.lstCategoryProducts.TabIndex = 13;
            this.lstCategoryProducts.SelectedIndexChanged += new System.EventHandler(this.lstCategoryProducts_SelectedIndexChanged);
            // 
            // btnAddCategoryProduct
            // 
            this.btnAddCategoryProduct.Location = new System.Drawing.Point(23, 331);
            this.btnAddCategoryProduct.Name = "btnAddCategoryProduct";
            this.btnAddCategoryProduct.Size = new System.Drawing.Size(96, 23);
            this.btnAddCategoryProduct.TabIndex = 14;
            this.btnAddCategoryProduct.Text = "Add to cart";
            this.btnAddCategoryProduct.UseVisualStyleBackColor = true;
            this.btnAddCategoryProduct.Click += new System.EventHandler(this.btnAddCategoryProduct_Click);
            // 
            // numCategoryQuantity
            // 
            this.numCategoryQuantity.Location = new System.Drawing.Point(125, 332);
            this.numCategoryQuantity.Name = "numCategoryQuantity";
            this.numCategoryQuantity.Size = new System.Drawing.Size(120, 25);
            this.numCategoryQuantity.TabIndex = 15;
            // 
            // lstCartItems
            // 
            this.lstCartItems.FormattingEnabled = true;
            this.lstCartItems.ItemHeight = 17;
            this.lstCartItems.Location = new System.Drawing.Point(278, 122);
            this.lstCartItems.Name = "lstCartItems";
            this.lstCartItems.Size = new System.Drawing.Size(153, 72);
            this.lstCartItems.TabIndex = 7;
            // 
            // btnRemoveCartItem
            // 
            this.btnRemoveCartItem.Location = new System.Drawing.Point(437, 171);
            this.btnRemoveCartItem.Name = "btnRemoveCartItem";
            this.btnRemoveCartItem.Size = new System.Drawing.Size(172, 23);
            this.btnRemoveCartItem.TabIndex = 8;
            this.btnRemoveCartItem.Text = "Remove Selected Item";
            this.btnRemoveCartItem.UseVisualStyleBackColor = true;
            this.btnRemoveCartItem.Click += new System.EventHandler(this.btnRemoveCartItem_Click);
            // 
            // CustomerOrderForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 17F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.Ivory;
            this.ClientSize = new System.Drawing.Size(1031, 864);
            this.Controls.Add(this.numCategoryQuantity);
            this.Controls.Add(this.btnAddCategoryProduct);
            this.Controls.Add(this.lstCategoryProducts);
            this.Controls.Add(this.cboCategory);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.btnBack);
            this.Controls.Add(this.btnReviewOrder);
            this.Controls.Add(this.txtAllergies);
            this.Controls.Add(this.lblAllergies);
            this.Controls.Add(this.grpProducts);
            this.Controls.Add(this.txtPhone);
            this.Controls.Add(this.txtCustomerName);
            this.Controls.Add(this.lblPhone);
            this.Controls.Add(this.lblCustomerName);
            this.Controls.Add(this.lblSubtitle);
            this.Controls.Add(this.lblTitle);
            this.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Margin = new System.Windows.Forms.Padding(4);
            this.Name = "CustomerOrderForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Place Your Order - Olive Branch Bakes";
            this.grpProducts.ResumeLayout(false);
            this.grpProducts.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numCookies)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numCinnamonRolls)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numSweetPotatoPie)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numCategoryQuantity)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblSubtitle;
        private System.Windows.Forms.Label lblCustomerName;
        private System.Windows.Forms.Label lblPhone;
        private System.Windows.Forms.TextBox txtCustomerName;
        private System.Windows.Forms.TextBox txtPhone;
        private System.Windows.Forms.GroupBox grpProducts;
        private System.Windows.Forms.NumericUpDown numCookies;
        private System.Windows.Forms.NumericUpDown numCinnamonRolls;
        private System.Windows.Forms.Label lblCinnamonRolls;
        private System.Windows.Forms.Label lblCookies;
        private System.Windows.Forms.Label lblAllergies;
        private System.Windows.Forms.TextBox txtAllergies;
        private System.Windows.Forms.Button btnReviewOrder;
        private System.Windows.Forms.Button btnBack;
        private System.Windows.Forms.NumericUpDown numSweetPotatoPie;
        private System.Windows.Forms.Label lblSweetPotatoPie;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label lblOrderSubtotal;
        private System.Windows.Forms.ComboBox cboCategory;
        private System.Windows.Forms.ListBox lstCategoryProducts;
        private System.Windows.Forms.Button btnAddCategoryProduct;
        private System.Windows.Forms.NumericUpDown numCategoryQuantity;
        private System.Windows.Forms.Button btnRemoveCartItem;
        private System.Windows.Forms.ListBox lstCartItems;
    }
}