using PharmaManagement.Data;
using PharmaManagement.Data.Models;
using PharmaManagement.Data.Repositeries;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;

namespace PharmaManagement.Forms
{
    public partial class ProductEditPharma : Form
    {
        private ProductRepository _productRepo;
        private int? _productId;
        private TextBox textCode;
        private TextBox textName;
        private TextBox textGenericName;
        private NumericUpDown nudUnitCost;
        private NumericUpDown nudSellingPrice;
        private NumericUpDown nudReorderLevel;
        private CheckBox IsActive;
        private Button btnSave;
        private Button btnCancel;
        public ProductEditPharma(int? produdctId=null)
        {
            InitializeComponent();
            InitializeCustomLayout();

            _productRepo = new ProductRepository();
            _productId = produdctId;

            if (_productId.HasValue)
                LoadProduct(_productId.Value);
        }

        private void InitializeCustomLayout()
        {
            // 1. خصائص النموذج
            this.Text = _productId.HasValue ? "تعديل بيانات المنتج" : "تعديل بيانات  المنتج";
            this.Size = new Size(500, 550);
            this.StartPosition = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.RightToLeft = RightToLeft.Yes;
            this.RightToLeftLayout = true;
            this.BackColor = UIHelper.ColorBackground;
            this.ForeColor = UIHelper.ColorText;

            // 2. الحاوية الرئيسية
            TableLayoutPanel panel = new TableLayoutPanel();
            panel.Dock = DockStyle.Fill;
            panel.Padding = new Padding(20);
            panel.RowCount = 8;
            panel.ColumnCount = 2;

            // 3. تهيئة العناصر
            textCode = new TextBox { Font = new Font("Segoe UI", 10), Width = 250 };
            textName = new TextBox { Font = new Font("Segoe UI", 10), Width = 250 };
            textGenericName = new TextBox { Font = new Font("Segoe UI", 10), Width = 250 };

            nudUnitCost = new NumericUpDown { DecimalPlaces = 2, Maximum = 100000, Font = new Font("Segoe UI", 10), Width = 250 };
            nudSellingPrice = new NumericUpDown { DecimalPlaces = 2, Maximum = 100000, Font = new Font("Segoe UI", 10), Width = 250 };
            nudReorderLevel = new NumericUpDown { Maximum = 10000, Font = new Font("Segoe UI", 10), Width = 250 };

            IsActive = new CheckBox { Text = "نشط (متاح للبيع)", Checked = true, Font = new Font("Segoe UI", 10), AutoSize = true };
            OpenFileDialog dialog = new OpenFileDialog();   
            
            var pic = new PictureBox
            {
                Width =100,
                Height = 100,
                Dock=DockStyle.Left,
                SizeMode = PictureBoxSizeMode.StretchImage,
                Left = 10,
                Top = 10,
                BackColor = Color.Transparent,
                Cursor = Cursors.Hand
                //Image = Properties.mResources.Blue

                //Cursor = Cursors.Hand

            };
            panel.Controls.Add(pic);
            //this.Controls.Add(pic);

            // 4. إضافة العناصر للوحة
            AddRow(panel, "كود المنتج:", textCode, 0);
            AddRow(panel, "الاسم التجاري:", textName, 1);
            AddRow(panel, "الاسم العلمي:", textGenericName, 2);
            AddRow(panel, "سعر التكلفة:", nudUnitCost, 3);
            AddRow(panel, "سعر البيع:", nudSellingPrice, 4);
            AddRow(panel, "حد الطلب:", nudReorderLevel, 5);

            panel.Controls.Add(IsActive, 1, 6);

            // 5. الأزرار
            FlowLayoutPanel actionPanel = new FlowLayoutPanel { Dock = DockStyle.Bottom, Height = 60, FlowDirection = FlowDirection.LeftToRight, Padding = new Padding(10) };
            btnSave = UIHelper.CreateFlatButton("حفظ البيانات", UIHelper.ColorPrimary);
            btnCancel = UIHelper.CreateFlatButton("إلغاء", Color.IndianRed);

            btnSave.Click += btnSave_Click;
            btnCancel.Click += (s, e) => this.Close();

            actionPanel.Controls.Add(btnCancel); // الترتيب مهم
            actionPanel.Controls.Add(btnSave);

            this.Controls.Add(panel);
            this.Controls.Add(actionPanel);
        }

        private void AddRow(TableLayoutPanel p, string label, Control ctrl, int row)
        {
            p.Controls.Add(new Label { Text = label, Font = new Font("Segoe UI", 10, FontStyle.Bold), AutoSize = true, ForeColor = Color.Silver, Anchor = AnchorStyles.Left }, 0, row);
            p.Controls.Add(ctrl, 1, row);
        }

        // --- المنطق الأصلي المدمج (Logic) ---

        private void LoadProduct(int productId)
        {
            var dt = _productRepo.GetById(productId);
            if (dt.Rows.Count > 0)
            {
                textCode.Text = dt.Rows[0]["Code"].ToString();
                textName.Text = dt.Rows[0]["Name"].ToString();
                textGenericName.Text = dt.Rows[0]["GenericName"].ToString();
                nudUnitCost.Value = Convert.ToDecimal(dt.Rows[0]["UnitCost"]);
                nudSellingPrice.Value = Convert.ToDecimal(dt.Rows[0]["SellingPrice"]);
                nudReorderLevel.Value = Convert.ToInt32(dt.Rows[0]["ReorderLevel"]);
                IsActive.Checked = Convert.ToBoolean(dt.Rows[0]["IsActive"]);
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            // التحقق من البيانات
            if (string.IsNullOrWhiteSpace(textName.Text) || nudSellingPrice.Value <= 0)
            {
                MessageBox.Show("يرجى إدخال اسم المنتج وسعر البيع بشكل صحيح.", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var product = new Product
            {
                ProductId = _productId ?? 0,
                Code = textCode.Text,
                Name = textName.Text,
                GenericName = textGenericName.Text,
                UnitCost = Convert.ToDecimal(nudUnitCost.Value),
                SellingPrice = Convert.ToDecimal(nudSellingPrice.Value),
                ReorderLevel = Convert.ToInt32(nudReorderLevel.Value),
                IsActive = IsActive.Checked
            };

            try
            {
                if (_productId.HasValue)
                    _productRepo.Update(product);
                else
                    _productRepo.Add(product);

                DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("حدث خطأ أثناء الحفظ: " + ex.Message);
            }
        }
    }
}
    

