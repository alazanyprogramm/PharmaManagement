namespace PharmaManagement.Forms
{
    partial class ProductEditForm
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
            this.textCode = new System.Windows.Forms.TextBox();
            this.textName = new System.Windows.Forms.TextBox();
            this.textGenericName = new System.Windows.Forms.TextBox();
            this.txtReorderLevel = new System.Windows.Forms.TextBox();
            this.btnSave = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.IsActive = new System.Windows.Forms.CheckBox();
            this.backgroundWorker1 = new System.ComponentModel.BackgroundWorker();
            this.panel1 = new System.Windows.Forms.Panel();
            this.nudReorderLevel = new System.Windows.Forms.NumericUpDown();
            this.nudSellingPrice = new System.Windows.Forms.NumericUpDown();
            this.nudUnitCost = new System.Windows.Forms.NumericUpDown();
            this.labl6 = new System.Windows.Forms.Label();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudReorderLevel)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudSellingPrice)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudUnitCost)).BeginInit();
            this.SuspendLayout();
            // 
            // textCode
            // 
            this.textCode.Location = new System.Drawing.Point(163, 60);
            this.textCode.Multiline = true;
            this.textCode.Name = "textCode";
            this.textCode.Size = new System.Drawing.Size(166, 27);
            this.textCode.TabIndex = 0;
            // 
            // textName
            // 
            this.textName.Location = new System.Drawing.Point(163, 90);
            this.textName.Multiline = true;
            this.textName.Name = "textName";
            this.textName.Size = new System.Drawing.Size(166, 27);
            this.textName.TabIndex = 1;
            // 
            // textGenericName
            // 
            this.textGenericName.Location = new System.Drawing.Point(163, 123);
            this.textGenericName.Multiline = true;
            this.textGenericName.Name = "textGenericName";
            this.textGenericName.Size = new System.Drawing.Size(166, 27);
            this.textGenericName.TabIndex = 3;
            // 
            // txtReorderLevel
            // 
            this.txtReorderLevel.Location = new System.Drawing.Point(163, 254);
            this.txtReorderLevel.Name = "txtReorderLevel";
            this.txtReorderLevel.Size = new System.Drawing.Size(166, 27);
            this.txtReorderLevel.TabIndex = 4;
            this.txtReorderLevel.TextChanged += new System.EventHandler(this.textBox5_TextChanged);
            // 
            // btnSave
            // 
            this.btnSave.Location = new System.Drawing.Point(81, 292);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(182, 42);
            this.btnSave.TabIndex = 7;
            this.btnSave.Text = "Sava";
            this.btnSave.UseVisualStyleBackColor = true;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(41, 60);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(110, 19);
            this.label1.TabIndex = 11;
            this.label1.Text = "Product Code:";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(36, 98);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(115, 19);
            this.label2.TabIndex = 12;
            this.label2.Text = "Product Name:";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(36, 131);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(108, 19);
            this.label3.TabIndex = 13;
            this.label3.Text = "Generic Name";
            this.label3.Click += new System.EventHandler(this.label3_Click);
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(36, 164);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(119, 19);
            this.label4.TabIndex = 14;
            this.label4.Text = "Unit Cost Price:";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(36, 223);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(112, 19);
            this.label5.TabIndex = 15;
            this.label5.Text = "Reorder Level:";
            // 
            // IsActive
            // 
            this.IsActive.AutoSize = true;
            this.IsActive.Location = new System.Drawing.Point(35, 252);
            this.IsActive.Name = "IsActive";
            this.IsActive.Size = new System.Drawing.Size(96, 23);
            this.IsActive.TabIndex = 17;
            this.IsActive.Text = "Is Active";
            this.IsActive.UseVisualStyleBackColor = true;
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.nudReorderLevel);
            this.panel1.Controls.Add(this.nudSellingPrice);
            this.panel1.Controls.Add(this.nudUnitCost);
            this.panel1.Controls.Add(this.labl6);
            this.panel1.Controls.Add(this.textName);
            this.panel1.Controls.Add(this.IsActive);
            this.panel1.Controls.Add(this.textCode);
            this.panel1.Controls.Add(this.label5);
            this.panel1.Controls.Add(this.btnSave);
            this.panel1.Controls.Add(this.label4);
            this.panel1.Controls.Add(this.textGenericName);
            this.panel1.Controls.Add(this.label3);
            this.panel1.Controls.Add(this.txtReorderLevel);
            this.panel1.Controls.Add(this.label2);
            this.panel1.Controls.Add(this.label1);
            this.panel1.Location = new System.Drawing.Point(177, 41);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(374, 353);
            this.panel1.TabIndex = 18;
            this.panel1.Paint += new System.Windows.Forms.PaintEventHandler(this.panel1_Paint);
            // 
            // nudReorderLevel
            // 
            this.nudReorderLevel.Location = new System.Drawing.Point(163, 221);
            this.nudReorderLevel.Name = "nudReorderLevel";
            this.nudReorderLevel.Size = new System.Drawing.Size(166, 27);
            this.nudReorderLevel.TabIndex = 22;
            // 
            // nudSellingPrice
            // 
            this.nudSellingPrice.Location = new System.Drawing.Point(163, 187);
            this.nudSellingPrice.Maximum = new decimal(new int[] {
            1000000000,
            0,
            0,
            0});
            this.nudSellingPrice.Name = "nudSellingPrice";
            this.nudSellingPrice.Size = new System.Drawing.Size(166, 27);
            this.nudSellingPrice.TabIndex = 21;
            // 
            // nudUnitCost
            // 
            this.nudUnitCost.Location = new System.Drawing.Point(163, 154);
            this.nudUnitCost.Maximum = new decimal(new int[] {
            1000000000,
            0,
            0,
            0});
            this.nudUnitCost.Name = "nudUnitCost";
            this.nudUnitCost.Size = new System.Drawing.Size(166, 27);
            this.nudUnitCost.TabIndex = 20;
            // 
            // labl6
            // 
            this.labl6.AutoSize = true;
            this.labl6.Location = new System.Drawing.Point(36, 192);
            this.labl6.Name = "labl6";
            this.labl6.Size = new System.Drawing.Size(101, 19);
            this.labl6.TabIndex = 19;
            this.labl6.Text = "Selling Price:";
            // 
            // ProductEditForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 19F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.panel1);
            this.Name = "ProductEditForm";
            this.Text = "Form1";
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudReorderLevel)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudSellingPrice)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudUnitCost)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TextBox textCode;
        private System.Windows.Forms.TextBox textName;
        private System.Windows.Forms.TextBox textGenericName;
        private System.Windows.Forms.TextBox txtReorderLevel;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.CheckBox IsActive;
        private System.ComponentModel.BackgroundWorker backgroundWorker1;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label labl6;
        private System.Windows.Forms.NumericUpDown nudUnitCost;
        private System.Windows.Forms.NumericUpDown nudSellingPrice;
        private System.Windows.Forms.NumericUpDown nudReorderLevel;
    }
}