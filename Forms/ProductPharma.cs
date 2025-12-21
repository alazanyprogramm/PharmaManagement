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

namespace PharmaManagement.Forms
{
    //private ProductRepository _productRepo = new ProductRepository();
    //private ProductRepository reposi= new ProductRepository();



    //// عناصر الواجهة
    //private DataGridView dgvProducts;
    //private TextBox txtSearch;
    //private Label lblCount;
    public partial class ProductPharma : Form
    {
        private ProductRepository _productRepo = new ProductRepository();
        private TextBox txtSearch;
        private Label lblCount;

        public ProductPharma()
        {
            InitializeComponent();


            InitializeComponent();
            ConfigureForm();
            InitializeLayout();
            LoadProducts();
        }

        private void ConfigureForm()
        {
            this.Text = "إدارة المنتجات - BlueLife Pharmacy";
            this.WindowState = FormWindowState.Maximized;
            this.RightToLeft = RightToLeft.Yes;
            this.RightToLeftLayout = true;

            // محاولة تحميل الخلفية
            string bgPath = "C:\\Users\\Lenovo\\source\\repos\\PharmaManagement\\Resources\\main_form.jpg";
            if (System.IO.File.Exists(bgPath))
            {
                this.BackgroundImage = Image.FromFile(bgPath);
                this.BackgroundImageLayout = ImageLayout.Stretch;
            }
            else
            {
                this.BackColor = UIHelper.ColorBackground;
            }
        }

        private void InitializeLayout()
        {
            // 1. القائمة الجانبية (Sidebar)
            Panel sidebar = CreateSidebar();
            this.Controls.Add(sidebar);

            // 2. المحتوى الرئيسي
            Panel mainPanel = new Panel { Dock = DockStyle.Fill, BackColor = Color.Transparent, Padding = new Padding(20) };
            this.Controls.Add(mainPanel);
            mainPanel.BringToFront();

            // 3. الترويسة (Header) والبحث
            GlassPanel header = new GlassPanel { Dock = DockStyle.Top, Height = 70, Padding = new Padding(10) };

            //مربع البحث مع الاقتراحات
                txtSearch = new TextBox { Width = 300, Font = new Font("Segoe UI", 12), ForeColor = Color.Gray, Text = "بحث عن منتج..." };
            txtSearch.Enter += (s, e) => { if (txtSearch.Text == "بحث عن منتج...") { txtSearch.Text = ""; txtSearch.ForeColor = Color.Black; } };
            txtSearch.Leave += (s, e) => { if (txtSearch.Text == "") { txtSearch.Text = "بحث عن منتج..."; txtSearch.ForeColor = Color.Gray; } };
            txtSearch.TextChanged += TxtSearch_TextChanged;

            // إعداد الاقتراحات الذكية (Auto-Suggest)
            txtSearch.AutoCompleteMode = AutoCompleteMode.Suggest;
            txtSearch.AutoCompleteSource = AutoCompleteSource.CustomSource;

            Panel searchContainer = new Panel { Dock = DockStyle.Left, AutoSize = true, Padding = new Padding(0, 10, 0, 0) };
            searchContainer.Controls.Add(txtSearch);

            // أزرار العمليات
            FlowLayoutPanel actions = new FlowLayoutPanel { Dock = DockStyle.Top, FlowDirection = FlowDirection.RightToLeft, AutoSize = true };
            Button btnAdd = UIHelper.CreateFlatButton("إضافة منتج", UIHelper.ColorPrimary, "+");
            Button btnEdit = UIHelper.CreateFlatButton("تعديل", Color.SteelBlue, "✎");
            Button btnDelete = UIHelper.CreateFlatButton("حذف", Color.IndianRed, "🗑");
            Button btnRefresh = UIHelper.CreateFlatButton("تحديث", Color.Gray, "↻");

            btnAdd.Click += BtnAdd_Click;
            btnEdit.Click += BtnEdit_Click;
            btnDelete.Click += BtnDelete_Click;
            btnRefresh.Click += (s, e) => LoadProducts();

            actions.Controls.Add(btnAdd);
            actions.Controls.Add(btnEdit);
            actions.Controls.Add(btnDelete);
            actions.Controls.Add(btnRefresh);

            header.Controls.Add(searchContainer);
            header.Controls.Add(actions);
            mainPanel.Controls.Add(header);

            // 4. الجدول (Grid)
            GlassPanel gridContainer = new GlassPanel { Dock = DockStyle.Fill, Padding = new Padding(0, 20, 0, 0) };
            dgvProducts = new DataGridView();
            UIHelper.StyleGlassGrid(dgvProducts);
            UIHelper.SetDoubleBuffered(dgvProducts); // تحسين الأداء

            gridContainer.Controls.Add(dgvProducts);
            dgvProducts.Dock = DockStyle.Fill;
            mainPanel.Controls.Add(gridContainer);

            // ترتيب Z-Order
            gridContainer.BringToFront();
            header.SendToBack();
        }

        // --- المنطق (CRUD Logic) ---

        private void LoadProducts(string query = null)
        {
            DataTable dt;
            if (string.IsNullOrEmpty(query) || query == "بحث عن منتج...")
                dt = _productRepo.GetAll(); // افترضنا وجود هذه الدالة
            else
                dt = _productRepo.Search(query); // افترضنا وجود دالة Search

            dgvProducts.DataSource = dt;

            // إخفاء الأعمدة التقنية وتنسيق العرض
            string[] hideCols = { "IsActive", "CategoryId" };
            foreach (var col in hideCols)
                if (dgvProducts.Columns.Contains(col)) dgvProducts.Columns[col].Visible = false;

            // تحديث مصدر الاقتراحات للبحث
            UpdateSearchSuggestions(dt);
        }

        private void UpdateSearchSuggestions(DataTable dt)
        {
            AutoCompleteStringCollection collection = new AutoCompleteStringCollection();
            foreach (DataRow row in dt.Rows)
            {
                collection.Add(row["Name"].ToString());
            }
            txtSearch.AutoCompleteCustomSource = collection;
        }

        private void TxtSearch_TextChanged(object sender, EventArgs e)
        {
            if (txtSearch.Text != "بحث عن منتج...")
                LoadProducts(txtSearch.Text);
        }

        private void BtnAdd_Click(object sender, EventArgs e)
        {
            ProductEditPharma frm = new ProductEditPharma(); // null = New
            if (frm.ShowDialog() == DialogResult.OK)
            {
                LoadProducts(); // تحديث الجدول
                MessageBox.Show("تمت الإضافة بنجاح");
            }
        }

        private void BtnEdit_Click(object sender, EventArgs e)
        {
            if (dgvProducts.SelectedRows.Count > 0)
            {
                int id = Convert.ToInt32(dgvProducts.SelectedRows[0].Cells["ProductId"].Value);
                ProductEditPharma frm = new ProductEditPharma(id); // Pass ID = Edit
                if (frm.ShowDialog() == DialogResult.OK)
                {
                    LoadProducts();
                    MessageBox.Show("تم التعديل بنجاح");
                }
            }
            else MessageBox.Show("الرجاء تحديد منتج لتعديله");
        }

        private void BtnDelete_Click(object sender, EventArgs e)
        {
            if (dgvProducts.SelectedRows.Count > 0)
            {
                if (MessageBox.Show("هل أنت متأكد من حذف هذا المنتج؟", "تأكيد", MessageBoxButtons.YesNo) == DialogResult.Yes)
                {
                    int id = Convert.ToInt32(dgvProducts.SelectedRows[0].Cells["ProductId"].Value);
                    try
                    {
                        _productRepo.Delete(id); // افترضنا وجود دالة Delete
                        LoadProducts();
                        MessageBox.Show("تم الحذف");
                    }
                    catch { MessageBox.Show("لا يمكن حذف المنتج لارتباطه بعمليات بيع"); }
                }
            }
        }

        // --- القائمة الجانبية (Sidebar) ---
        private Panel CreateSidebar()
        {
            GlassPanel sidebar = new GlassPanel { Dock = DockStyle.Right, Width = 200, BackColor = Color.FromArgb(60, 0, 0, 0) };

            string[] items = { "Dashboard", "Products", "Sales", "Settings", "Exit" };
            int y = 80;

            foreach (var item in items)
            {
                Button btn = new Button
                {
                    Text = item,
                    Top = y,
                    Height = 50,
                    Width = 200,
                    FlatStyle = FlatStyle.Flat,
                    BackColor = Color.Transparent,
                    ForeColor = Color.White,
                    Font = new Font("Segoe UI", 11, FontStyle.Bold),
                    TextAlign = ContentAlignment.MiddleRight,
                    Padding = new Padding(0, 0, 20, 0)
                };
                btn.FlatAppearance.BorderSize = 0;
                btn.MouseEnter += (s, e) => btn.BackColor = UIHelper.ColorPrimary;
                btn.MouseLeave += (s, e) => btn.BackColor = Color.Transparent;

                // التنقل
                if (item == "Sales") btn.Click += (s, e) => { new Form2().Show(); this.Hide(); };
                if (item == "Exit") btn.Click += (s, e) => Application.Exit();

                sidebar.Controls.Add(btn);
                y += 55;
            }
            return sidebar;
        }

        //// Boilerplate Init
        ////private void InitializeComponent() { this.components = new System.ComponentModel.Container(); this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font; }
        ////private System.ComponentModel.IContainer components = null;
    }
}



