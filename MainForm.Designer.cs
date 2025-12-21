namespace PharmaManagement
{
    partial class MainForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name = "disposing" > true if managed resources should be disposed; otherwise, false.</param>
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
            this.btnProductForm = new System.Windows.Forms.Button();
            this.btnSaleForm = new System.Windows.Forms.Button();
            this.btnFormtoTryCode = new System.Windows.Forms.Button();
            this.SalesCart = new System.Windows.Forms.Button();
            this.FormTool = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // btnProductForm
            // 
            this.btnProductForm.Location = new System.Drawing.Point(186, 346);
            this.btnProductForm.Name = "btnProductForm";
            this.btnProductForm.Size = new System.Drawing.Size(91, 69);
            this.btnProductForm.TabIndex = 0;
            this.btnProductForm.Text = "Product Form";
            this.btnProductForm.UseVisualStyleBackColor = true;
            this.btnProductForm.Click += new System.EventHandler(this.btnProductForm_Click);
            // 
            // btnSaleForm
            // 
            this.btnSaleForm.Location = new System.Drawing.Point(363, 191);
            this.btnSaleForm.Name = "btnSaleForm";
            this.btnSaleForm.Size = new System.Drawing.Size(187, 46);
            this.btnSaleForm.TabIndex = 1;
            this.btnSaleForm.Text = "Sales Form";
            this.btnSaleForm.UseVisualStyleBackColor = true;
            this.btnSaleForm.Click += new System.EventHandler(this.btnSaleForm_Click);
            // 
            // btnFormtoTryCode
            // 
            this.btnFormtoTryCode.Location = new System.Drawing.Point(291, 291);
            this.btnFormtoTryCode.Name = "btnFormtoTryCode";
            this.btnFormtoTryCode.Size = new System.Drawing.Size(248, 47);
            this.btnFormtoTryCode.TabIndex = 2;
            this.btnFormtoTryCode.Text = "Form1";
            this.btnFormtoTryCode.UseVisualStyleBackColor = true;
            this.btnFormtoTryCode.Click += new System.EventHandler(this.btnFormtoTryCode_Click);
            // 
            // SalesCart
            // 
            this.SalesCart.Location = new System.Drawing.Point(307, 202);
            this.SalesCart.Name = "SalesCart";
            this.SalesCart.Size = new System.Drawing.Size(187, 46);
            this.SalesCart.TabIndex = 3;
            this.SalesCart.Text = "form2";
            this.SalesCart.UseVisualStyleBackColor = true;
            this.SalesCart.Click += new System.EventHandler(this.SalesCart_Click);
            // 
            // FormTool
            // 
            this.FormTool.Location = new System.Drawing.Point(603, 205);
            this.FormTool.Name = "FormTool";
            this.FormTool.Size = new System.Drawing.Size(75, 95);
            this.FormTool.TabIndex = 4;
            this.FormTool.Text = "Form3";
            this.FormTool.UseVisualStyleBackColor = true;
            this.FormTool.Click += new System.EventHandler(this.FormTool_Click);
            // 
            // MainForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 19F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.Control;
            this.BackgroundImage = global::PharmaManagement.Properties.Resources.main_form;
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.FormTool);
            this.Controls.Add(this.SalesCart);
            this.Controls.Add(this.btnFormtoTryCode);
            this.Controls.Add(this.btnSaleForm);
            this.Controls.Add(this.btnProductForm);
            this.Name = "MainForm";
            this.Text = "MainForm";
            this.TransparencyKey = System.Drawing.Color.Transparent;
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button btnProductForm;
        private System.Windows.Forms.Button btnSaleForm;
        private System.Windows.Forms.Button btnFormtoTryCode;
        private System.Windows.Forms.Button SalesCart;
        private System.Windows.Forms.Button FormTool;
    }
}

