using PharmaManagement.Data;
using PharmaManagement.Data.Models;
using PharmaManagement.Data.Repositeries;
using PharmaManagement.Properties;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Linq;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.TextBox;
//using PharmaManagement.Properties.Resources;
//using System.Resources;
//using PharmaManagement.Properties;
namespace PharmaManagement.Forms
{
    public partial class Form1 : Form
    {
        private readonly ProductRepository _productRepo = new ProductRepository();
        private DataTable _cartTable;
        public Form1()
        {
            InitializeComponent();
            tsc.ContentPanel.BackColor=Color.Transparent;
            flpProducts.BackColor = Color.Transparent;
            // لكي تظهر صورة الصيدلية خلف المنتجات
            flpProducts.AutoScroll = true; // تفعيل التمرير
            flpProducts.Padding = new Padding(20); // هوامش داخلية لعدم التصاق البطاقات بالحواف
                                                   // تحسين الأداء لتقليل الوميض أثناء التمرير
            typeof(FlowLayoutPanel).InvokeMember("DoubleBuffered",
                System.Reflection.BindingFlags.SetProperty |
                System.Reflection.BindingFlags.Instance |
                System.Reflection.BindingFlags.NonPublic,
                null, flpProducts, new object[] { true });
            LoadProducts();
            InitCartTable();
            CreateSearchBar();


        }
        private void CreateSearchBar()
        {
            // 1. الحاوية الزجاجية لشريط البحث
            Panel pnlSearchContainer = new Panel
            {
                Height =30,
                Dock = DockStyle.Top, // تلتصق بالأعلى فوق المنتجات
                                      // لون داكن شفاف يتناغم مع خلفية السلة
                BackColor = Color.FromArgb(100, 0, 0, 0),
                Padding = new Padding(10)
            };

            // 2. تصميم مربع البحث الداخلي (الأبيض)
            Panel pnlInnerBox = new Panel
            {
                Height = 30,
                Width =100, // عرض شريط البحث
                BackColor = Color.White, // خلفية بيضاء للنص
                Cursor = Cursors.IBeam // شكل الماوس للكتابة
            };
            // جعل الحواف ناعمة (اختياري) أو مجرد تنسيق بسيط
            pnlInnerBox.Left = (this.ClientSize.Width - pnlInnerBox.Width) / 2; // توسيط
                                                                                // ملاحظة: التوسيط الديناميكي يحتاج لحدث Resize، لكن سنضعه مبدئياً في مكان ثابت أو نستخدم Anchor
            pnlInnerBox.Anchor = AnchorStyles.Top;

            // 3. أيقونة البحث (Label كرمز)
            Label lblIcon = new Label
            {
                Text = "🔍", // رمز العدسة
                Font = new Font("Segoe UI Emoji",8),
                AutoSize = true,
                ForeColor = Color.Gray,
                Top = 5,
                Left = 5,
                BackColor = Color.Transparent
            };

            // 4. مربع الكتابة الفعلي (TextBox)
            TextBox txtSearch = new TextBox
            {
                BorderStyle = BorderStyle.None, // بدون إطار
                Font = new Font("Segoe UI", 14, FontStyle.Regular),
                ForeColor = Color.Black,
                Top = 8,
                Left = 40, // بعد الأيقونة
                Width =80,
                BackColor = Color.White
            };

            // --- ربط حدث البحث ---
            txtSearch.TextChanged += (s, e) =>
            {
                LoadProducts(txtSearch.Text); // استدعاء البحث عند الكتابة
            };

            // تجميع العناصر
            pnlInnerBox.Controls.Add(lblIcon);
            pnlInnerBox.Controls.Add(txtSearch);
            pnlSearchContainer.Controls.Add(pnlInnerBox);

            // إضافة شريط البحث إلى الواجهة
            // ملاحظة مهمة: يجب إضافته قبل flpProducts في ترتيب الـ Controls لكي يظهر فوقه إذا استخدمنا Dock
            // أو يمكننا إضافته لحاوية المنتجات الرئيسية

            // الحل الأفضل: افترض أن لديك Panel رئيسية وسطى تحتوي المنتجات، أضف هذا الشريط إليها
            // سأقوم بإضافته للـ Controls العامة، وتأكد من ترتيب الـ Dock

            // إذا كانت flpProducts تملأ الشاشة (Fill)، يجب وضع لوحة البحث قبلها وتكون (Top)
            //this.Controls.Add(pnlSearchContainer);
            GlassPanel panelCashier = new GlassPanel()
            {
                Width = 80,
                Height = 50,
                Margin = new Padding(6),
                BorderStyle = BorderStyle.None

            };
            MenuStrip menu = new MenuStrip();
            ToolStrip tool = new ToolStrip();
            tool.BackColor = Color.Transparent;
      
            //tool.
            var btnAdd = new ToolStripButton("Add");
            //btnAdd.FlatAppearance.BorderSize = 0;

            //btnAdd.FlatStyle = FlatStyle.Flat;

            btnAdd.Image = Image.FromFile("C:\\Users\\Lenovo\\source\\repos\\PharmaManagement\\Resources\\ahmed.png");
            //btnAdd


            btnAdd.Click += (s, e) => MessageBox.Show("Add Clicked");
            tool.Items.Add(btnAdd);
            panelCashier.Controls.Add(tool);

            tsc.ContentPanel.Controls.Add(panelCashier);

            //tool.Items.Add(btnAdd);

            //tsc.TopToolStripPanel.Controls.Add(menu);
            //tsc.TopToolStripPanel.Controls.Add(tool);
            //pnlInnerBox.Controls.Add(tool);
            

            //container.ContentPanel.Controls.Add(yourMainPanel);

            //this.Controls.Add(container);
            tsc.ContentPanel.Controls.Add(pnlInnerBox);
            pnlSearchContainer.BringToFront(); // تأكد من ظهوره
        }
        // إعداد حاوية المنتجات لتكون شفافة بالكامل

        private void StyleGlassCart(DataGridView dgv)
        {
            // 1. الخصائص العامة للشفافية والألوان
            dgv.BackgroundColor = Color.FromArgb(30, 30, 30); // لون خلفية الجدول (داكن جداً)
            dgv.BorderStyle = BorderStyle.None; // إزالة الإطار
            dgv.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal; // خطوط أفقية فقط
            dgv.GridColor = Color.FromArgb(60, 60, 60); // لون الخط الفاصل خافت
            dgv.RowHeadersVisible = false; // إخفاء الهامش الجانبي
            dgv.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgv.RowTemplate.Height = 45; // زيادة ارتفاع الصف للمسة

            // 2. تنسيق رأس الجدول (Headers)
            dgv.EnableHeadersVisualStyles = false;
            dgv.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dgv.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(45, 45, 48); // رأس الجدول رمادي غامق
            dgv.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgv.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 11, FontStyle.Bold);
            dgv.ColumnHeadersDefaultCellStyle.Padding = new Padding(10, 0, 0, 0);
            dgv.ColumnHeadersHeight = 50;

            // 3. تنسيق خلايا البيانات (Rows)
            dgv.DefaultCellStyle.BackColor = Color.FromArgb(35,35,38); // لون الصفوف داكن
            dgv.DefaultCellStyle.ForeColor = Color.WhiteSmoke; // النص أبيض
            dgv.DefaultCellStyle.Font = new Font("Segoe UI", 10, FontStyle.Regular);
            dgv.DefaultCellStyle.Padding = new Padding(10, 0, 0, 0);

            // 4. تنسيق التحديد (Selection) - اللون الأخضر الصيدلي
            dgv.DefaultCellStyle.SelectionBackColor = Color.SeaGreen;
            dgv.DefaultCellStyle.SelectionForeColor = Color.White;
        }


        private void LoadProducts(string search=null)
        {
            DataTable dt;

            if (search == null)
            {
                flpProducts.Controls.Clear();
                dt = _productRepo.GetAll();
            }
            else
                dt = _productRepo.Search(search);
            foreach (DataRow row in dt.Rows)
            {
                Panel tile = BuildProductTile(row);
                flpProducts.Controls.Add(tile);

            }
        }

        private Panel BuildProductTile(DataRow row)
        {
            var panel = new Panel
            {
                Width = 140,
                Height = 170,
                Margin = new Padding(6),
                BorderStyle = BorderStyle.None, // إزالة الحدود السوداء القبيحة
                BackColor = Color.FromArgb(245,245,245) // لون أبيض فاتح جداً وليس فاقع
            };
            //BorderStyle = BorderStyle.FixedSingle,
            //    BackColor = Color.White
            //};





        var pic = new PictureBox
            {
                Width = 120,
                Height = 100,
                SizeMode = PictureBoxSizeMode.StretchImage,
                //Image = Properties.Resources.Blue
                Left = 8,
                Top = 6,
                //Cursor = Cursors.Hand

            };

            try
            {
                var path = row["ImagePath"]?.ToString()??"";
                string img = row["Name"].ToString().Trim();
                if (!string.IsNullOrEmpty(path) && File.Exists(path))
                    pic.Image = Image.FromFile(path.Trim() + img + ".jpg");
                else
                    pic.Image = Image.FromFile("C:\\Users\\Lenovo\\source\\repos\\PharmaManagement\\Resources\\" + img + ".jpg");
            }
            //Resources

            catch
            {
                pic.BackColor = Color.Gray;
            }
            //}
            
            //{
                //pic.Image =Properties.Resources.Blue;

                //pic.Image = Image.FromFile("C:\\Users\\Lenovo\\source\\repos\\PharmaManagement\\Resources\\Blue.jpg");


            var lblName = new Label
            {
                Text = row["Name"].ToString(),
                TextAlign = ContentAlignment.MiddleCenter,
                Left = 0, // جعلناه 0 ليأخذ عرض البانل
                Top = 125,
                Width = 150,
                Height = 30,
                Font = new Font("Segoe UI", 9, FontStyle.Bold),
                ForeColor = Color.Black
                //    Text = row["Name"].ToString(),
                //    TextAlign = ContentAlignment.MiddleCenter,
                //    Left = 6,
                //    Top = 110,
                //    Width = 128,
                //    Height = 28,
            };
            var lblPrice = new Label
            {
                Text = $"{Convert.ToDecimal(row["SellingPrice"]):0.00} $", // تنسيق العملة
                Left = 0,
                Top = 155,
                Width = 150,
                Height = 25,
                TextAlign = ContentAlignment.MiddleCenter,
                ForeColor = Color.SeaGreen,
                Font = new Font("Segoe UI", 10, FontStyle.Bold)
            };

                //Text = $"{Convert.ToDecimal(row["SellingPrice"])}",

                //Left = 6,
                //Top = 135,
                //Width = 128,
                //Height = 20,
                //TextAlign = ContentAlignment.MiddleCenter,
                //ForeColor = Color.DarkGreen
            
            panel.Controls.Add(pic);
            panel.Controls.Add(lblName);
            panel.Controls.Add(lblPrice);
            panel.Tag = row;
            panel.MouseEnter += (s, e) => {
                panel.BackColor = Color.FromArgb(220, 255, 255, 255); // يصبح أكثر بياضاً
            };
            panel.MouseLeave += (s, e) => {
                panel.BackColor = Color.FromArgb(245,245,245); // يعود للشفافية
            };

            //// click handlers (tile + children ( 
            panel.Click += ProductTile_Click;
            pic.Click += ProductTile_Click;
            lblName.Click += ProductTile_Click;
            lblPrice.Click += ProductTile_Click;

            return panel;
        }
        private void ProductTile_Click(object sender, EventArgs e)
        {
            Control ctrl = sender as Control;

            // الحصول على Panel الصحيح الذي يحمل Tag
            Panel panel = ctrl as Panel ?? ctrl.Parent as Panel;

            if (panel == null) return;

            DataRow row = panel.Tag as DataRow;
            if (row == null) return;

            int productId = Convert.ToInt32(row["ProductId"]);
            string name = row["Name"].ToString();
            decimal price = Convert.ToDecimal(row["SellingPrice"]);

            AddToCart(productId, name, price);
        }

        

        private void AddToCart(int productId, string name, decimal price)
        {

            foreach (DataRow r in _cartTable.Rows)
            {
                if ((int)r["ProductId"] == productId)
                {
                    r["Qty"] = Convert.ToInt32(r["Qty"]) + 1;
                    r["Total"] = Convert.ToInt32(r["Qty"]) * Convert.ToDecimal(r["UnitPrice"]);
                    UpdateTotal();
                    return;
                }
            }
            _cartTable.Rows.Add(productId, name, 1m, price, price);
            UpdateTotal();

        }

            
        private void InitCartTable()
        {
            _cartTable = new DataTable();
            _cartTable.Columns.Add("ProductId", typeof(int));
            _cartTable.Columns.Add("ProductName", typeof(string));
            _cartTable.Columns.Add("Qty", typeof(int));
            _cartTable.Columns.Add("UnitPrice", typeof(decimal));
            _cartTable.Columns.Add("Total", typeof(decimal));
            dgvCart.AutoGenerateColumns = false;
            dgvCart.Columns.Clear();
            StyleGlassCart(dgvCart);
            dgvCart.Columns.Add(new DataGridViewTextBoxColumn
            { Name = "ProductId", DataPropertyName = "ProductId", Visible = false });
            dgvCart.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "مونتاج", Name = "ProductName", DataPropertyName = "ProductName", FillWeight = 40 });
            dgvCart.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "الكمية", Name = "Qty", DataPropertyName = "Qty", FillWeight = 30 });
            dgvCart.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "السعر", Name = "UnitPrice", DataPropertyName = "UnitPrice", FillWeight =30, DefaultCellStyle = new DataGridViewCellStyle { Format = "N2" } }); // تنسيق رقمي
            dgvCart.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "الإجمالي", Name = "Total", DataPropertyName = "Total", FillWeight = 30, DefaultCellStyle = new DataGridViewCellStyle { Format = "N2" } });
            var btnCol = new DataGridViewButtonColumn { HeaderText = "", Text = "X", UseColumnTextForButtonValue = true, Name = "btnRemove",
                FillWeight = 10,
                FlatStyle = FlatStyle.Flat, // زر مسطح
            };
            btnCol.DefaultCellStyle.ForeColor = Color.IndianRed; // لون الزر أحمر
            btnCol.DefaultCellStyle.BackColor = Color.Transparent;
            btnCol.DefaultCellStyle.SelectionBackColor = Color.Transparent;
            btnCol.DefaultCellStyle.SelectionForeColor = Color.Red;

            dgvCart.Columns.Add(btnCol);
            dgvCart.DataSource = _cartTable;
            dgvCart.CellClick += dgvCart_CellClick;
            dgvCart.CellEndEdit += dgvCart_CellEndEdit;
        }
        private void dgvCart_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            if (dgvCart.Columns[e.ColumnIndex].Name == "btnRemove")
            {
                if (e.RowIndex >= 0 && e.RowIndex < _cartTable.Rows.Count)
                {
                    DataRow r = _cartTable.Rows[e.RowIndex];

                    int qty = r.Field<int?>("Qty") ?? 0;

                    if (qty > 1)
                    {
                        r["Qty"] = qty - 1;
                        r["Total"] = (qty - 1) * Convert.ToDecimal(r["UnitPrice"]);
                    }
                    else
                    {
                        _cartTable.Rows.RemoveAt(e.RowIndex);
                    }

                    UpdateTotal();
                }
            }
        }

       

        private void dgvCart_CellEndEdit(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            if (dgvCart.Columns[e.ColumnIndex].Name == "Qty" ||
            dgvCart.Columns[e.ColumnIndex].Name == "UnitPrice")
            {
                var row = _cartTable.Rows[e.RowIndex];
                int qty = Convert.ToInt32(row["Qty"]);
                decimal up = Convert.ToDecimal(row["UnitPrice"]);
                row["Total"] = qty * up;
                UpdateTotal();

            }
        }

        private void UpdateTotal()
        {
            decimal total = _cartTable.Rows.Cast<DataRow>() .Sum(r => r.Field<decimal?>("Total") ?? 0m); //Convert.ToDecimal(r["Total"]));

            lblTotal.Text = $"الإجمالي: {total}";
           

        }

        private void toolStripContainer1_ContentPanel_Load(object sender, EventArgs e)
        {

        }
    }
}
