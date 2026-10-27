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
            this.lblCookies = new System.Windows.Forms.Label();
            this.lblCinnamonRolls = new System.Windows.Forms.Label();
            this.numCinnamonRolls = new System.Windows.Forms.NumericUpDown();
            this.numCookies = new System.Windows.Forms.NumericUpDown();
            this.lblAllergies = new System.Windows.Forms.Label();
            this.txtAllergies = new System.Windows.Forms.TextBox();
            this.btnReviewOrder = new System.Windows.Forms.Button();
            this.btnBack = new System.Windows.Forms.Button();
            this.grpProducts.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numCinnamonRolls)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numCookies)).BeginInit();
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
            // 
            // txtPhone
            // 
            this.txtPhone.BackColor = System.Drawing.SystemColors.ControlLightLight;
            this.txtPhone.Location = new System.Drawing.Point(130, 197);
            this.txtPhone.Multiline = true;
            this.txtPhone.Name = "txtPhone";
            this.txtPhone.Size = new System.Drawing.Size(161, 20);
            this.txtPhone.TabIndex = 5;
            // 
            // grpProducts
            // 
            this.grpProducts.BackColor = System.Drawing.Color.Ivory;
            this.grpProducts.Controls.Add(this.numCookies);
            this.grpProducts.Controls.Add(this.numCinnamonRolls);
            this.grpProducts.Controls.Add(this.lblCinnamonRolls);
            this.grpProducts.Controls.Add(this.lblCookies);
            this.grpProducts.Location = new System.Drawing.Point(70, 290);
            this.grpProducts.Name = "grpProducts";
            this.grpProducts.Size = new System.Drawing.Size(400, 150);
            this.grpProducts.TabIndex = 6;
            this.grpProducts.TabStop = false;
            this.grpProducts.Text = "Bakery Selections";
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
            // lblCinnamonRolls
            // 
            this.lblCinnamonRolls.AutoSize = true;
            this.lblCinnamonRolls.Location = new System.Drawing.Point(48, 73);
            this.lblCinnamonRolls.Name = "lblCinnamonRolls";
            this.lblCinnamonRolls.Size = new System.Drawing.Size(98, 17);
            this.lblCinnamonRolls.TabIndex = 1;
            this.lblCinnamonRolls.Text = "Cinnamon Rolls";
            // 
            // numCinnamonRolls
            // 
            this.numCinnamonRolls.Location = new System.Drawing.Point(152, 71);
            this.numCinnamonRolls.Name = "numCinnamonRolls";
            this.numCinnamonRolls.Size = new System.Drawing.Size(120, 25);
            this.numCinnamonRolls.TabIndex = 2;
            // 
            // numCookies
            // 
            this.numCookies.Location = new System.Drawing.Point(152, 39);
            this.numCookies.Name = "numCookies";
            this.numCookies.Size = new System.Drawing.Size(120, 25);
            this.numCookies.TabIndex = 3;
            // 
            // lblAllergies
            // 
            this.lblAllergies.AutoSize = true;
            this.lblAllergies.BackColor = System.Drawing.Color.Ivory;
            this.lblAllergies.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblAllergies.Location = new System.Drawing.Point(95, 479);
            this.lblAllergies.Name = "lblAllergies";
            this.lblAllergies.Size = new System.Drawing.Size(224, 17);
            this.lblAllergies.TabIndex = 7;
            this.lblAllergies.Text = "Food Allergies or Dietary Concerns";
            // 
            // txtAllergies
            // 
            this.txtAllergies.BackColor = System.Drawing.SystemColors.ControlLightLight;
            this.txtAllergies.Location = new System.Drawing.Point(70, 499);
            this.txtAllergies.Multiline = true;
            this.txtAllergies.Name = "txtAllergies";
            this.txtAllergies.Size = new System.Drawing.Size(400, 70);
            this.txtAllergies.TabIndex = 8;
            // 
            // btnReviewOrder
            // 
            this.btnReviewOrder.BackColor = System.Drawing.Color.OliveDrab;
            this.btnReviewOrder.ForeColor = System.Drawing.Color.White;
            this.btnReviewOrder.Location = new System.Drawing.Point(79, 627);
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
            this.btnBack.Location = new System.Drawing.Point(278, 627);
            this.btnBack.Name = "btnBack";
            this.btnBack.Size = new System.Drawing.Size(180, 48);
            this.btnBack.TabIndex = 10;
            this.btnBack.Text = "Back to Welcome Screen";
            this.btnBack.UseVisualStyleBackColor = false;
            this.btnBack.Click += new System.EventHandler(this.btnBack_Click);
            // 
            // CustomerOrderForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 17F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.Ivory;
            this.ClientSize = new System.Drawing.Size(1031, 864);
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
            this.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.Name = "CustomerOrderForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Place Your Order - Olive Branch Bakes";
            this.grpProducts.ResumeLayout(false);
            this.grpProducts.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numCinnamonRolls)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numCookies)).EndInit();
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
    }
}