using PharmaManagement.Data;
using PharmaManagement.Data.Repositeries;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Printing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
//using static System.Net.Mime.MediaTypeNames;

namespace PharmaManagement.Forms
{
    public partial class Form2 : Form
    {
        private readonly ProductRepository _productRepo = new ProductRepository();
        private DataTable _cartTable;
        // --- Print Objects ---
        private PrintDocument printDocument1 = new PrintDocument();
        private PrintPreviewDialog printPreviewDialog1 = new PrintPreviewDialog();
        private Button btnPrint;
        private Button btns;
        private GlassPanel sidebarContainer;
        private Button pict;
        private Button btnClearCart; 

        // --- Invoice Variables ---
        private int _invoiceId;
        private DateTime _invoiceDate;
        public Form2()
        {
            InitializeComponent();
            ConfigureForm();
            InitCartTable();
            InitializeLayout();
            SetupPrinting();
            LoadProducts();
        }
        private void SetupPrinting()
        {
            // ربط حدث الطباعة
            printDocument1.PrintPage += new PrintPageEventHandler(PrintDocument1_PrintPage);

            // إعدادات نافذة المعاينة
            printPreviewDialog1.Document = printDocument1;
            printPreviewDialog1.Width = 800;
            printPreviewDialog1.Height = 600;
            printPreviewDialog1.StartPosition = FormStartPosition.CenterScreen;
            // تعيين أيقونة للنافذة إن وجدت
            // printPreviewDialog1.Icon = ... 
        }

        // ---------------------------------------------------------
        // 2. تصميم الفاتورة الاحترافي (Professional Invoice Design)
        // ---------------------------------------------------------
        private void PrintDocument1_PrintPage(object sender, PrintPageEventArgs e)
        {
            // إعدادات الخطوط والألوان
            Graphics g = e.Graphics;
            Font fontHeader = new Font("Segoe UI", 18, FontStyle.Bold);
            Font fontSubHeader = new Font("Segoe UI", 12, FontStyle.Bold);
            Font fontBody = new Font("Segoe UI", 10, FontStyle.Regular);
            Font fontFooter = new Font("Segoe UI", 14, FontStyle.Bold);

            Brush brushMain = Brushes.Black;
            Brush brushDim = Brushes.Gray;
            Pen penSeparator = new Pen(Color.Black, 1);
            Pen penDashed = new Pen(Color.Gray, 1) { DashStyle = System.Drawing.Drawing2D.DashStyle.Dash };

            // أبعاد الصفحة
            float margin = 40;
            float contentWidth = e.PageBounds.Width - (margin * 2);
            float yPos = margin;

            // --- 1. الترويسة (Header) ---
            string shopName = "BlueLeaf Pharmacy";
            string address = "صنعاء شارع تعو حزيز جور المستشفى اليمن الدولي";
            string phone = "733005827:الهاتف";

            // رسم اسم الصيدلية (وسط)
            SizeF titleSize = g.MeasureString(shopName, fontHeader);
            g.DrawString(shopName, fontHeader, Brushes.SeaGreen, (e.PageBounds.Width - titleSize.Width) / 2, yPos);
            yPos += 35;

            // رسم العنوان والهاتف
            StringFormat centerFormat = new StringFormat { Alignment = StringAlignment.Center };
            g.DrawString(address, new Font("Segoe UI", 10), brushDim, e.PageBounds.Width / 2, yPos, centerFormat);
            yPos += 20;
            g.DrawString(phone, new Font("Segoe UI", 10), brushDim, e.PageBounds.Width / 2, yPos, centerFormat);
            yPos += 40;

            // خط فاصل
            g.DrawLine(penSeparator, margin, yPos, e.PageBounds.Width - margin, yPos);
            yPos += 20;

            // معلومات الفاتورة
            string invoiceInfo = $"رقم الفاتورة: #{_invoiceId}";
            string dateInfo = $"التاريخ: {_invoiceDate:yyyy/MM/dd HH:mm}";

            g.DrawString(invoiceInfo, fontSubHeader, brushMain, margin, yPos);

            // محاذاة التاريخ لليسار (أو اليمين حسب اللغة)
            SizeF dateSize = g.MeasureString(dateInfo, fontSubHeader);
            g.DrawString(dateInfo, fontSubHeader, brushMain, e.PageBounds.Width - margin - dateSize.Width, yPos);
            yPos += 40;

            // --- 2. جدول المنتجات (Product Table) ---

            // خلفية لعنوان الجدول
            RectangleF headerRect = new RectangleF(margin, yPos, contentWidth, 30);
            g.FillRectangle(new SolidBrush(Color.FromArgb(230, 230, 230)), headerRect);

            // رؤوس الأعمدة
            float col1X = margin + 10; // المنتج
            float col2X = margin + 300; // الكمية
            float col3X = margin + 400; // السعر
            float col4X = margin + 500; // الإجمالي

            g.DrawString("المنتج", fontSubHeader, brushMain, col1X, yPos + 5);
            g.DrawString("الكمية", fontSubHeader, brushMain, col2X, yPos + 5);
            g.DrawString("السعر", fontSubHeader, brushMain, col3X, yPos + 5);
            g.DrawString("الإجمالي", fontSubHeader, brushMain, col4X, yPos + 5);

            yPos += 40;

            // رسم الصفوف
            foreach (DataRow row in _cartTable.Rows)
            {
                string pName = row["ProductName"].ToString();
                string qty = row["Qty"].ToString();
                string price = Convert.ToDecimal(row["UnitPrice"]).ToString("N2");
                string total = Convert.ToDecimal(row["Total"]).ToString("N2");

                // التحقق من تجاوز الصفحة
                if (yPos > e.PageBounds.Height - 100)
                {
                    e.HasMorePages = true;
                    return;
                }

                g.DrawString(pName, fontBody, brushMain, col1X, yPos);
                g.DrawString(qty, fontBody, brushMain, col2X, yPos);
                g.DrawString(price, fontBody, brushMain, col3X, yPos);
                g.DrawString(total, fontBody, brushMain, col4X, yPos);

                // خط خفيف تحت كل صف
                yPos += 25;
                g.DrawLine(penDashed, margin, yPos, e.PageBounds.Width - margin, yPos);
                yPos += 10;
            }

            // --- 3. التذييل والإجمالي (Footer & Totals) ---
            yPos += 20;

            // حساب الإجمالي
            decimal grandTotal = _cartTable.AsEnumerable().Sum(r => r.Field<decimal>("Total"));
            string totalText = $"الإجمالي الكلي: {grandTotal:N2} $";

            // مستطيل للإجمالي
            RectangleF totalRect = new RectangleF(margin, yPos, contentWidth, 50);
            g.FillRectangle(new SolidBrush(Color.SeaGreen), totalRect);

            StringFormat totalFormat = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };
            g.DrawString(totalText, new Font("Segoe UI", 16, FontStyle.Bold), Brushes.White, totalRect, totalFormat);

            yPos += 80;

            // رسالة الشكر
            g.DrawString("شكراً لزيارتكم - نتمنى لكم الشفاء العاجل", new Font("Segoe UI", 10, FontStyle.Italic), brushDim, e.PageBounds.Width / 2, yPos, centerFormat);

            // الباركود (محاكاة)
            yPos += 30;
            // يمكنك إضافة صورة باركود هنا إن وجدت
        }

        // زر تنفيذ الطباعة
        private void btnPrint_Click(object sender, EventArgs e)
        {
            if (_cartTable.Rows.Count == 0)
            {
                MessageBox.Show("السلة فارغة، لا يمكن طباعة الفاتورة", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // توليد بيانات الفاتورة
            _invoiceId = new Random().Next(1000, 9999);
            _invoiceDate = DateTime.Now;

            // عرض المعاينة
            printPreviewDialog1.ShowDialog();
        }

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
            dgv.RowTemplate.Height =30;
            //dgv.BackgroundColor = Color.Transparent;// زيادة ارتفاع الصف للمسة

            // 2. تنسيق رأس الجدول (Headers)
            dgv.EnableHeadersVisualStyles = false;
            dgv.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            //dgv.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(45, 45, 48); // رأس الجدول رمادي غامق
            dgv.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgv.ColumnHeadersDefaultCellStyle.BackColor = Color.Transparent;
            dgv.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI",8, FontStyle.Bold);
            dgv.ColumnHeadersDefaultCellStyle.Padding = new Padding(10, 0, 0, 0);
            dgv.ColumnHeadersHeight = 50;

            // 3. تنسيق خلايا البيانات (Rows)
            dgv.DefaultCellStyle.BackColor = Color.FromArgb(35, 35, 38);// لون الصفوف داكن
            dgv.DefaultCellStyle.BackColor = Color.Transparent;
            dgv.DefaultCellStyle.ForeColor = Color.White; // النص أبيض
            dgv.DefaultCellStyle.Font = new Font("Segoe UI",8, FontStyle.Regular);
            dgv.DefaultCellStyle.Padding = new Padding(10, 0, 0, 0);

            // 4. تنسيق التحديد (Selection) - اللون الأخضر الصيدلي
            //dgv.DefaultCellStyle.SelectionBackColor = Color.SeaGreen;
            dgv.DefaultCellStyle.SelectionForeColor = Color.White;
        }

        private void ConfigureForm()
        {
            this.Text = " المبيعات";
            this.WindowState = FormWindowState.Maximized;
            this.DoubleBuffered = true;
            // تأكد من تعيين الخلفية من الخصائص أو هنا
            this.BackgroundImage = Image.FromFile("C:\\Users\\Lenovo\\source\\repos\\PharmaManagement\\Resources\\main_form.jpg");
            this.BackgroundImageLayout = ImageLayout.Stretch;
        }
        private void InitializeLayout()
        {
            // 1. القائمة الجانبية (Sidebar) - كما هي
            // (افترضنا أن الكود موجود في الأعلى، إذا كنت تستخدمه)
            // sideBarPanel = new GlassPanel(); ... etc

            // 2. إنشاء الحاوية المقسمة (Main Split Container)
           GlassPanel headerPanel = new GlassPanel();
            headerPanel.Dock = DockStyle.Top;
            headerPanel.Height = 60;
            this.Controls.Add(headerPanel);
            headerPanel.BringToFront();
            btns = new Button();
            btns.Text = "   BlueLife Pharma";
            //btn.TextAlign = ContentAlignment.MiddleRight;
            //btns.Dock = DockStyle.Left;
            btns.Width = 190;
            btns.Height = 50;
            btns.FlatStyle = FlatStyle.Flat;
            btns.FlatAppearance.BorderSize = 0;
            btns.FlatAppearance.MouseOverBackColor = Color.FromArgb(50, 255, 255, 255); // لون عند التمرير
            btns.FlatAppearance.MouseDownBackColor = Color.FromArgb(100, 46, 204, 113); // لون عند الضغط
            //btn.BackColor = Color.FromArgb(50, 50, 50);
            btns.BackColor = Color.Transparent;
            btns.ForeColor = Color.White;
            btns.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            btns.TextImageRelation = TextImageRelation.ImageAboveText;
            btns.Image = Image.FromFile("C:\\Users\\Lenovo\\source\\repos\\PharmaManagement\\Resources\\health.png");
            btns.ImageAlign = ContentAlignment.MiddleLeft;
            btns.TextAlign = ContentAlignment.MiddleRight;
            //btns.TextAlign = ContentAlignment.MiddleRight;
            btns.Padding = new Padding(5, 0, 0, 0); // مسافة بادئة للنص
            btns.Cursor = Cursors.Hand;
            headerPanel.Controls.Add(btns);
            //pict = new Button();
            //pict.Text = "  Mohammed";
            ////btn.TextAlign = ContentAlignment.MiddleRight;
            //pict.Dock = DockStyle.Right;
            //pict.Width = 190;
            //pict.Height = 50;
            //pict.FlatStyle = FlatStyle.Flat;
            //pict.FlatAppearance.BorderSize = 0;
            //pict.FlatAppearance.MouseOverBackColor = Color.FromArgb(50, 255, 255, 255); // لون عند التمرير
            //pict.FlatAppearance.MouseDownBackColor = Color.FromArgb(100, 46, 204, 113); // لون عند الضغط
            ////btn.BackColor = Color.FromArgb(50, 50, 50);
            //pict.BackColor = Color.Transparent;
            //pict.ForeColor = Color.White;
            //pict.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            //pict.TextImageRelation = TextImageRelation.ImageAboveText;
            //pict.Image = Image.FromFile("C:\\Users\\Lenovo\\source\\repos\\PharmaManagement\\Resources\\mohammed.jpg");
            //pict.ImageAlign = ContentAlignment.TopRight;
            //btns.TextAlign = ContentAlignment.TopLeft;
            ////btns.TextAlign = ContentAlignment.MiddleRight;
            //btns.Padding = new Padding(5, 0, 0, 0); // مسافة بادئة للنص
            //btns.Cursor = Cursors.Hand;
            //headerPanel.Controls.Add(pict);


            //SetupLeftSidebar();
            //sidebarContainer.BringToFront();
            Label welcomeLabel = new Label();
            welcomeLabel.Text = "مرحباً بك، المدير العام | " + DateTime.Now.ToShortDateString();
            welcomeLabel.ForeColor = Color.White;
            welcomeLabel.Font = new Font("Segoe UI", 12, FontStyle.Regular);
            welcomeLabel.AutoSize = false;
            welcomeLabel.TextAlign = ContentAlignment.MiddleRight;
            welcomeLabel.Dock = DockStyle.Right;
            welcomeLabel.Width = 400;
            welcomeLabel.Padding = new Padding(0, 0, 20, 0);
            welcomeLabel.BackColor = Color.Transparent;
            headerPanel.Controls.Add(welcomeLabel);

            var picCashier = new PictureBox
            {
                Width = 120,
                Height = 110,
                Dock=DockStyle.Right,
                SizeMode = PictureBoxSizeMode.StretchImage,
                Left = 10,
                Top = 10,
                BackColor = Color.Transparent,
                Cursor = Cursors.Hand
                //Image = Properties.Resources.Blue

                //Cursor = Cursors.Hand

            }; picCashier.Image = Image.FromFile("C:\\Users\\Lenovo\\source\\repos\\PharmaManagement\\Resources\\mohammed.jpg");

            headerPanel.Controls.Add(picCashier);
            SetupLeftSidebar();
            sidebarContainer.BringToFront();




            SplitContainer mainSplit = new SplitContainer();
            mainSplit.Padding = new Padding(40);

            mainSplit.Dock = DockStyle.Fill; // تملأ الشاشة (أو المساحة المتبقية بجانب القائمة)
            mainSplit.Orientation = Orientation.Vertical; // تقسيم عمودي (يمين/يسار)
            mainSplit.SplitterWidth = 5;
            mainSplit.BackColor = Color.Transparent;

            //mainSplit.Splitter
            // عرض الخط الفاصل
            //mainSplit.Panel2.BackColor = Color.Transparent;/// جعل الفاصل شفافاً

            // ضبط المسافات (المسافة للوحة المنتجات مقابل السلة)
            //// نجعل السلة تأخذ 30% والمنتجات 70% تقريباً
            mainSplit.SplitterDistance = (this.ClientSize.Width - 340) / 2; // عرض السلة الثابت تقر
            //mainSplit.FixedPanel = FixedPanel.Panel2; // تثبيت عرض السلة عند تكبير الشاشة

            this.Controls.Add(mainSplit);
            mainSplit.BringToFront();
            //mainSplit.Panel2.BackColor = Color.Transparent;
            // لضمان ظهورها

            // ---------------------------------------------------------
            // القسم الأيمن (Panel2): سلة المشتريات (Cart)

            GlassPanel cartContainer = new GlassPanel();
            cartContainer.Dock = DockStyle.Fill;
            cartContainer.Padding = new Padding(10);
            //cartContainer.BackColor = Color.Transparent;
            mainSplit.BackColor= Color.Transparent;
            // هوامش
            mainSplit.Panel2.Controls.Add(cartContainer);
            //mainSplit.Panel2.Controls.Add(lblCartTitle);


            // إضافة عنوان للسلة (اختياري)
            Label lblCartTitle = new Label
            {
                Text = "سلة المشتريات",
                Dock = DockStyle.Top,
                Height =30,
                Font = new Font("Segoe UI",10, FontStyle.Bold),
                ForeColor = Color.White,
                TextAlign = ContentAlignment.MiddleCenter
                //padding=new Padding(0,0,0,10)

            };
            mainSplit.Panel2.Controls.Add(lblCartTitle);
            //btnClearCart = new Button()
            //{

            //    Text = "Clear",
            //    Dock = DockStyle.Bottom,
            //    Height = 40,
            //    //Padding=new Padding(10),
            //    //Margin=new Margin(10),
            //    FlatStyle = FlatStyle.Flat,
            //    //Image=Image.FromFile("C:\\Users\\Lenovo\\source\\repos\\PharmaManagement\\Resources\\Clear.png"),
            //    BackColor = Color.IndianRed,
            //    ForeColor = Color.White,
            //    Font = new Font("Segoe UI", 10, FontStyle.Bold),
            //    Cursor = Cursors.Hand
            //};
            //btnClearCart.FlatAppearance.BorderSize = 0;
            //btnClearCart.Click += btnClearCart_Click();
            //cartContainer.Controls.Add(btnClearCart);


            //btnPrint = new Button
            //{
            //    Text = "طباعة الفاتورة",
            //    Dock = DockStyle.Bottom,
            //    Height = 40,
            //    //Padding=new Padding(10,10,10,10),
            //    FlatStyle = FlatStyle.Flat,
            //    BackColor = Color.SeaGreen,
            //    ForeColor = Color.White,
            //    Font = new Font("Segoe UI", 10, FontStyle.Bold),
            //    Cursor = Cursors.Hand
            //};
            //btnPrint.FlatAppearance.BorderSize = 0;
            //btnPrint.Click += btnPrint_Click;


            // إضافة الزر للحاوية
            //cartContainer.Controls.Add(btnPrint);

            //cartContainer.Controls.Add(lblCartTitle);

            //إضافة ملخص الإجمالي(Total Label) في الأسفل
            // (يجب أن يكون معرفاً على مستوى الكلاس lblTotal)
            if (lblTotal == null) lblTotal = new Label();
            lblTotal.Dock = DockStyle.Bottom;
            lblTotal.Padding = new Padding(20);
            lblTotal.Width = 120;
            lblTotal.Height = 50;
            lblTotal.ForeColor = Color.SeaGreen;
            lblTotal.Font = new Font("Segoe UI", 14, FontStyle.Bold);
            lblTotal.TextAlign = ContentAlignment.BottomRight;
            lblTotal.Text = "الإجمالي: 0.00 $";
            cartContainer.Controls.Add(lblTotal);

            btnPrint = new Button
            {
                Text = "طباعة الفاتورة",
                Dock = DockStyle.Bottom,
                Width=50,
                Height =80,
                Padding = new Padding(10),
                FlatStyle = FlatStyle.Flat,
                TextImageRelation = TextImageRelation.ImageAboveText,
                Image = Image.FromFile("C:\\Users\\Lenovo\\source\\repos\\PharmaManagement\\Resources\\checkout.png"),
                ImageAlign = ContentAlignment.TopLeft,
                TextAlign = ContentAlignment.BottomLeft,
                //BackColor = Color.SeaGreen,
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 8, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnPrint.FlatAppearance.BorderSize = 0;
            btnPrint.Click += btnPrint_Click;
            cartContainer.Controls.Add(btnPrint);
            btnClearCart = new Button()
            {

                Text = "Clear",
                Dock = DockStyle.Bottom,
                Width = 50,
                Height =80,
                //Padding=new Padding(10),
                //Margin=new Margin(10),
                FlatStyle = FlatStyle.Flat,
                Image=Image.FromFile("C:\\Users\\Lenovo\\source\\repos\\PharmaManagement\\Resources\\Clear.png"),
                ImageAlign = ContentAlignment.TopRight,
                TextAlign = ContentAlignment.BottomRight,
                //BackColor = Color.IndianRed,
                ForeColor = Color.White,
                Font = new Font("Segoe UI",8, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnClearCart.FlatAppearance.BorderSize = 0;
            btnClearCart.Click += btnClearCart_Click;
            cartContainer.Controls.Add(btnClearCart);


            //InitCartTable();

            //// إضافة جدول السلة (dgvCart) ليملأ المساحة المتبقية
            //if (dgvCart == null) dgvCart = new DataGridView();
            // تأكد من استدعاء InitCartTable مسبقاً لضبط الأعمدة

            dgvCart.Dock = DockStyle.Fill;
            //dgvCart.
            dgvCart.BringToFront(); // ليظهر فوق الـ Label السفلي إذا لزم الأمر
            cartContainer.Controls.Add(dgvCart);


            //// ---------------------------------------------------------
            //// القسم الأيسر (Panel1): المنتجات والبحث (Products Area)
            //// ---------------------------------------------------------

            //// 1. إضافة شريط البحث في الأعلى (داخل Panel1)
            // سنستخدم الدالة المساعدة لإنشاء البانل الخاص بالبحث وإرجاعه بدلاً من إضافته مباشرة
            //Panel searchPanel = CreateSearchPanelObject();
            //mainSplit.Panel1.Controls.Add(searchPanel);

            //// 2. إضافة شبكة المنتجات (FlowLayoutPanel)
            if (flpProducts == null) flpProducts = new FlowLayoutPanel();
            flpProducts.Dock = DockStyle.Fill; // تملأ المساحة تحت شريط البحث
            flpProducts.BackColor = Color.Transparent; // شفافة
            flpProducts.AutoScroll = true;
            flpProducts.Padding = new Padding(20);
            //flpProducts.BackColor = Color.FromArgb(35, 35, 38);
            //flpProducts.BackColor = Color.Transparent; // شفافة
            SetDoubleBuffered(flpProducts);

            //// تحسين الأداء (Double Buffering)
            typeof(FlowLayoutPanel).InvokeMember("DoubleBuffered",
                System.Reflection.BindingFlags.SetProperty |
                System.Reflection.BindingFlags.Instance |
                System.Reflection.BindingFlags.NonPublic,
                null, flpProducts, new object[] { true });
            mainSplit.Panel1.Controls.Add(flpProducts);
            flpProducts.BringToFront();


        }

        private void BtnPrint_Click(object sender, EventArgs e)
        {
            throw new NotImplementedException();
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
            var btnCol = new DataGridViewButtonColumn
            {
                HeaderText = "",
                Text = "X",
                UseColumnTextForButtonValue = true,
                Name = "btnRemove",
                FillWeight = 10,
                FlatStyle = FlatStyle.Flat, // زر مسطح
            };
            btnCol.DefaultCellStyle.ForeColor = Color.IndianRed; // لون الزر أحمر
            btnCol.DefaultCellStyle.BackColor = Color.Transparent;
            btnCol.DefaultCellStyle.SelectionBackColor = Color.Transparent;
            btnCol.DefaultCellStyle.SelectionForeColor = Color.Red;

            dgvCart.Columns.Add(btnCol);
            dgvCart.Columns.Add(new DataGridViewTextBoxColumn
            { Name = "ProductId", DataPropertyName = "ProductId", Visible = false });
            dgvCart.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "مونتاج", Name = "ProductName", DataPropertyName = "ProductName", FillWeight = 40 });
            dgvCart.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "الكمية", Name = "Qty", DataPropertyName = "Qty", FillWeight = 30 });
            dgvCart.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "السعر", Name = "UnitPrice", DataPropertyName = "UnitPrice", FillWeight = 30, DefaultCellStyle = new DataGridViewCellStyle { Format = "N2" } }); // تنسيق رقمي
            dgvCart.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "الإجمالي", Name = "Total", DataPropertyName = "Total", FillWeight = 30, DefaultCellStyle = new DataGridViewCellStyle { Format = "N2" } });
            //var btnCol = new DataGridViewButtonColumn
            //{
            //    HeaderText = "",
            //    Text = "X",
            //    UseColumnTextForButtonValue = true,
            //    Name = "btnRemove",
            //    FillWeight = 10,
            //    FlatStyle = FlatStyle.Flat, // زر مسطح
            //};
            //btnCol.DefaultCellStyle.ForeColor = Color.IndianRed; // لون الزر أحمر
            //btnCol.DefaultCellStyle.BackColor = Color.Transparent;
            //btnCol.DefaultCellStyle.SelectionBackColor = Color.Transparent;
            //btnCol.DefaultCellStyle.SelectionForeColor = Color.Red;

            //dgvCart.Columns.Add(btnCol);
            dgvCart.DataSource = _cartTable;
            dgvCart.CellClick += dgvCart_CellClick;
            dgvCart.CellEndEdit += dgvCart_CellEndEdit;
            //dgvCart.BringToFront(); // ليظهر فوق الـ Label السفلي إذا لزم الأمر

            //StyleGlassCart(dgvCart);



            //// تأكد من الترتيب: البحث في الأعلى، المنتجات تملأ الباقي
            //searchPanel.Dock = DockStyle.Top;
            flpProducts.BringToFront();

        }
        private void SetupLeftSidebar()
        {
            // إنشاء الحاوية الخارجية للقائمة الجانبية (باستخدام GlassPanel للشفافية المطلوبة)
            sidebarContainer = new GlassPanel
            {
                Dock = DockStyle.Left,
                Padding = new Padding(5, 5, 0, 0),

                Width = 200, // عرض ثابت للقائمة الجانبية
                // استخدام لون شبه شفاف داكن لتمثيل الـ "Glass Effect"
                //BackColor = Color.FromArgb(60, 0, 0, 0),
                BackColor = Color.Transparent
            };
            this.Controls.Add(sidebarContainer);

            // إنشاء FlowLayoutPanel لاحتواء الأزرار داخل الحاوية الزجاجية
            FlowLayoutPanel sidebarFlow = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                FlowDirection = FlowDirection.TopDown,
                Padding = new Padding(5, 8, 5, 8),
                //Padding = new Padding(10, 50, 10, 10), // ترك مسافة من الأعلى أسفل الترويسة الوهمية
                WrapContents = false,
                AutoScroll = true,
                BackColor = Color.Transparent // مهم جداً للشفافية
            };
            sidebarContainer.Controls.Add(sidebarFlow);

            // إضافة الأزرار
            CreateSideBarButton(sidebarFlow, "Administration");
            CreateSideBarButton(sidebarFlow, "Products");
            CreateSideBarButton(sidebarFlow, "Purchase");
            CreateSideBarButton(sidebarFlow, "Setting");
            CreateSideBarButton(sidebarFlow, "Exit");

        }

        private void CreateSideBarButton(FlowLayoutPanel parent, string text)
        {
            Button btn = new Button();
            btn.Text = $"{text}";
            //btn.TextAlign = ContentAlignment.MiddleRight;
            //btn.Dock = DockStyle.Top;
            btn.Width = 140;
            btn.Height = 100;
            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 0;
            btn.FlatAppearance.MouseOverBackColor = Color.FromArgb(50, 255, 255, 255); // لون عند التمرير
            btn.FlatAppearance.MouseDownBackColor = Color.FromArgb(100, 46, 204, 113); // لون عند الضغط
            //btn.BackColor = Color.FromArgb(50, 50, 50);
            btn.BackColor = Color.Transparent;
            btn.ForeColor = Color.White;
            btn.Font = new Font("Segoe UI", 12, FontStyle.Bold);
            btn.TextImageRelation = TextImageRelation.ImageAboveText;
            btn.Image = Image.FromFile("C:\\Users\\Lenovo\\source\\repos\\PharmaManagement\\Resources\\" + text + ".png");
            btn.ImageAlign = ContentAlignment.TopCenter;
            btn.TextAlign = ContentAlignment.BottomCenter;
            btn.TextAlign = ContentAlignment.MiddleCenter;
            btn.Padding = new Padding(5, 0, 0, 0); // مسافة بادئة للنص
            btn.Cursor = Cursors.Hand;

            btn.FlatAppearance.MouseOverBackColor = Color.FromArgb(50, 255, 255, 255);
            //btn.FlatAppearance.MouseDownBackColor = Color.DarkSeaGreen;

            btn.Click += (s, e) => FormEvent(btn);

            parent.Controls.Add(btn);
        }
        private void FormEvent(Button btn)
        {
            MessageBox.Show($"تم النقر على: {btn.Text}");
            if (btn.Text == "Purchase")
            {
                new Form2().ShowDialog();
            }
            else if (btn.Text == "Products")
            {
                new ProductsForm().ShowDialog();

            }
            else if (btn.Text == "Exit")
            {
                Application.Exit();
            }
            else
            {
                MessageBox.Show("this departement is  stil development it is complete Soon");
            }

        }
        private void LoadProducts(string search = null)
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
            GlassPanel panel = new GlassPanel
            {
                Width = 150,
                Height =200,
                Margin = new Padding(10),
                BorderStyle = BorderStyle.None,
               // إزالة الحدود السوداء القبيحة
                //BackColor = Color.FromArgb(245, 245, 245) // لون أبيض فاتح جداً وليس فاقع
                
            };
            //BorderStyle = BorderStyle.FixedSingle,
            //    BackColor = Color.White
            //};





            var pic = new PictureBox
            {
                Width = 130,
                Height = 110,
                SizeMode = PictureBoxSizeMode.StretchImage,
                Left = 10,
                Top = 10,
                BackColor = Color.Transparent,
                Cursor = Cursors.Hand
                //Image = Properties.Resources.Blue
              
                //Cursor = Cursors.Hand

            };

            try
            {
                var path = row["ImagePath"]?.ToString() ?? "";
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
                //Width = 150,
                //Height = 30,
                Font = new Font("Segoe UI",8, FontStyle.Bold),
                ForeColor = Color.White,
                BackColor = Color.Transparent,
                //BackColor = Color.FromArgb(245, 245, 245),// لون أبيض فاتح جداً وليس فاقع

                //    Text = row["Name"].ToString(),
                //    TextAlign = ContentAlignment.MiddleCenter,
                //    Left = 6,
                //    Top = 110,
                Width = 150,
                Height = 25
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
                //BackColor = Color.FromArgb(245, 245, 245) // لون أبيض فاتح جداً وليس فاقع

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
                panel.BackColor = Color.Transparent;// يعود للشفافية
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


        // أو العكس حسب Dock order، (Top يأخذ مساحته أولاً)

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
        //searchPanel.BringToFront(); // لضمان بقائه في الأعلى

        private void UpdateTotal()
        {
            decimal total = _cartTable.Rows.Cast<DataRow>().Sum(r => r.Field<decimal?>("Total") ?? 0m); //Convert.ToDecimal(r["Total"]));

            lblTotal.Text = $"الإجمالي: {total}";


        }
        public static void SetDoubleBuffered(Control control)
        {
            if (System.Windows.Forms.SystemInformation.TerminalServerSession) return;
            System.Reflection.PropertyInfo aProp = typeof(Control).GetProperty("DoubleBuffered",
                System.Reflection.BindingFlags.NonPublic |
                System.Reflection.BindingFlags.Instance);
            aProp.SetValue(control, true, null);
        }
        private void btnClearCart_Click()
        {
            _cartTable.Rows.Clear();
            UpdateTotal();

        }
        private void btnClearCart_Click(object sender, EventArgs e)
        {
            _cartTable.Rows.Clear();
            //_cartTable.Rows.RemoveAt(0);
            UpdateTotal();

        }
    }
}
    

