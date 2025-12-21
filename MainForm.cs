using PharmaManagement.Data;
using PharmaManagement.Forms;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PharmaManagement
{
    public partial class MainForm : Form
    {
        //private GlassPanel sideBarPanel;
        //private GlassPanel headerPanel;
        private GlassPanel sidebarContainer;
        private GlassPanel headerPanel;
        private Button btns;
        //private FlowLayoutPanel dashboardContainer;
        public MainForm()
        {
            InitializeComponent();
            ConfigureForm();
            InitaialLout();
            //InitializeLayout();


        }
//        using System;
//using System.Drawing;
//using System.Windows.Forms;

//namespace PharmacyPOS
//    {
//        public partial class MainForm : Form
//        {
//            // تعريف اللوحات المخصصة
           

//            public MainForm()
//            {
//                InitializeComponent();
                //ConfigureForm();
        //                InitializeLayout();
        //            }

        private void ConfigureForm()
            {
            this.Text = "نظام إدارة الصيدلية  ";
                
            }
        private void InitaialLout()
        {
            headerPanel = new GlassPanel();
            headerPanel.Dock = DockStyle.Top;
            headerPanel.Height = 70;
            this.Controls.Add(headerPanel);
            headerPanel.BringToFront();
            btns = new Button();
            //{
            //    Text = "BlueLife Pharma",
            //    Dock = DockStyle.Top,

            //    Image = Image.FromFile("C:\\Users\\Lenovo\\source\\repos\\PharmaManagement\\Resources\\Pharma.png"),
            //};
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




            SetupLeftSidebar();
            //{private void SetupLeftSidebar()
            //{
            //    // إنشاء FlowLayoutPanel لاحتواء الأزرار بشكل عمودي
            //    sidebarPanel = new FlowLayoutPanel
            //    {
            //        Dock = DockStyle.Fill,
            //        FlowDirection = FlowDirection.TopDown,
            //        Padding = new Padding(5, 50, 5, 5), // ترك مسافة من الأعلى
            //        WrapContents = false, // لضمان بقاء الأزرار عمودياً
            //        AutoScroll = true,
            //        // استخدام لون شبه شفاف داكن لتمثيل الـ "Glass Effect"
            //        BackColor = Color.FromArgb(60, 0, 0, 0), // شبه شفاف أسود
            //    };

            //    // إضافة الـ FlowLayoutPanel إلى اللوحة اليسرى في الـ ToolStripContainer
            //    mainContainer.LeftToolStripPanel.Controls.Add(sidebarPanel);

            //    // إضافة الأزرار المطلوبة مع أيقونات (باستخدام رموز Unicode أو Emojis كبديل سريع للأيقونات)
            //    CreateSideBarButton(sidebarPanel, "إدارة", "🛠️");
            //    CreateSideBarButton(sidebarPanel, "المنتجات", "💊");
            //    CreateSideBarButton(sidebarPanel, "المبيعات", "🛒");
            //    CreateSideBarButton(sidebarPanel, "التقارير", "📊");
            //}

            //sideBarPanel.Dock = DockStyle.Left;

            //sideBarPanel.Width = 180;
            //tsc.ContentPanel.Container.Add(new GlassPanel());

            //tsc.LeftToolStripPanel.Controls.Add(sideBarPanel);


            //ToolStrip tool = new ToolStrip();
            // tool.BackColor = Color.Transparent;

            // var file = new ToolStripButton("File");
            //file.TextImageRelation = TextImageRelation.ImageAboveText;
            // file.ImageAlign = ContentAlignment.TopCenter;
            // file.TextAlign = ContentAlignment.BottomCenter;

            // var exit = new ToolStripMenuItem("Exit");
            // //var btnSales=new 
            //file.Image=Image.FromFile("C:\\Users\\Lenovo\\source\\repos\\PharmaManagement\\Resources\\ahmed.png");
            // //file.ImageAlign = ContentAlignment.TopCenter;


            // exit.Click += (s, e) => Application.Exit();

            // //file.Items.Add(exit);
            // tool.Items.Add(file);
            //FormTool.LeftToolStripPanel.BackColor= Color.Transparent;



            //this.MainMenuStrip = menu;
            //this.Controls.Add(menu);
            // إضافة أزرار التنقل
            ////AddMenuButtonبيعات" ", tool);
            //AddMenuButton("المبيعات", tool);

            //AddMenuButton("إدارة المخزون", tool);
            ////AddMenuButton("")
            ////AddMenuButton("العملاء والموردين", sideBarPanel);
            ////AddMenuButton("التقارير المالية", sideBarPanel);
            //AddMenuButton("الإعدادات",tool);
            //AddMenuButton("الخروج",tool);
            ////FormTool.LeftToolStripPanel.Controls.AddRange
            ////tool.Items.Add(sideBarPanel);
            ///
            //FormTool.BringToFront();



            // يجب أن يكون شريط التحكم الجانبي مرسوخاً (Docked) قبل لوحة المحتوى (Dock=Fill)
            sidebarContainer.BringToFront();
            //headerPanel.BringToFront(); // لضمان بقاء الترويسة في الأعلى
        }

        // ---------------------------------------------------------
        // 2. تهيئة القائمة الجانبية الشفافة والمخصصة
        // ---------------------------------------------------------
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
            //btn.FlatAppearance.MouseOverBackColor = Color.FromArgb(50, 255, 255, 255); // لون عند التمرير
            //btn.FlatAppearance.MouseDownBackColor = Color.FromArgb(100, 46, 204, 113); // لون عند الضغط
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

            btn.Click += (s, e) => MessageBox.Show($"تم النقر على: {text}");

            parent.Controls.Add(btn);
        }

        //    private void InitializeLayout()
        //    {
        //    // 1. القائمة الجانبية (Sidebar)
        //        //ToolStripContainer tsc = new ToolStripContainer();
        //        //tsc.Dock = DockStyle.Fill;
        //        //tsc.LeftToolStripPanel.BackColor = Color.Transparent;
        //        //tsc.TopToolStripPanel.BackColor = Color.Transparent;


        //        //this.Controls.Add(tsc);

        //    sideBarPanel = new GlassPanel();
        //        sideBarPanel.Dock = DockStyle.Left;

        //        sideBarPanel.Width =180;
        //    //tsc.ContentPanel.Container.Add(new GlassPanel());

        //     //tsc.LeftToolStripPanel.Controls.Add(sideBarPanel);

        //    // عرض القائمة
        //    this.Controls.Add(sideBarPanel);

        //    // إضافة شعار أو عنوان في القائمة الجانبية
        //    Label titleLabel = new Label();
        //        titleLabel.Text = "الصيدلية الحديثة\nPharmacy POS";
        //        titleLabel.ForeColor = Color.White;
        //        titleLabel.Font = new Font("Segoe UI", 16, FontStyle.Bold);
        //        titleLabel.TextAlign = ContentAlignment.MiddleCenter;
        //        titleLabel.Dock = DockStyle.Top;
        //        titleLabel.Height = 100;
        //        titleLabel.BackColor = Color.Transparent;
        //        sideBarPanel.Controls.Add(titleLabel);

        //        // إضافة أزرار التنقل
        //        AddMenuButton("نقطة البيع (POS)", sideBarPanel);
        //        AddMenuButton("إدارة المخزون", sideBarPanel);
        //    //AddMenuButton("")
        //    //AddMenuButton("العملاء والموردين", sideBarPanel);
        //    //AddMenuButton("التقارير المالية", sideBarPanel);
        //        AddMenuButton("الإعدادات", sideBarPanel);
        //        AddMenuButton("الخروج", sideBarPanel);
        //    //AddMenuButtoتسجيل الخروج", sideBarPanel);


        //        // 2. اللوحة العلوية (Header)
        //        headerPanel = new GlassPanel();
        //        headerPanel.Dock = DockStyle.Top;
        //        headerPanel.Height = 60;
        //        this.Controls.Add(headerPanel);
        //        //tsc.TopToolStripPanel.Controls.Add(headerPanel);
        //        headerPanel.BringToFront(); // لضمان ظهورها فوق القائمة الجانبية إذا تداخلت

        //        Label welcomeLabel = new Label();
        //            welcomeLabel.Text = "مرحباً بك، المدير العام | " + DateTime.Now.ToShortDateString();
        //            welcomeLabel.ForeColor = Color.White;
        //            welcomeLabel.Font = new Font("Segoe UI", 12, FontStyle.Regular);
        //            welcomeLabel.AutoSize = false;
        //            welcomeLabel.TextAlign = ContentAlignment.MiddleRight;
        //            welcomeLabel.Dock = DockStyle.Right;
        //            welcomeLabel.Width = 400;
        //            welcomeLabel.Padding = new Padding(0, 0, 20, 0);
        //            welcomeLabel.BackColor = Color.Transparent;
        //            headerPanel.Controls.Add(welcomeLabel);
        //    }

        //// دالة مساعدة لإضافة أزرار القائمة
        //private void AddMenuButton(string text, Panel parentPanel)
        //{
        //    Button btn = new Button();
        //    btn.Text = text;
        //    btn.Dock = DockStyle.Top;
        //    btn.Height = 50;
        //    btn.FlatStyle = FlatStyle.Flat;
        //    btn.FlatAppearance.BorderSize = 0;
        //    btn.FlatAppearance.MouseOverBackColor = Color.FromArgb(50, 255, 255, 255); // لون عند التمرير
        //    btn.FlatAppearance.MouseDownBackColor = Color.FromArgb(100, 46, 204, 113); // لون عند الضغط
        //    btn.BackColor = Color.Transparent;
        //    btn.ForeColor = Color.White;
        //    btn.Font = new Font("Segoe UI", 12, FontStyle.Bold);
        //    btn.TextAlign = ContentAlignment.MiddleLeft;
        //    btn.Padding = new Padding(10, 0, 0, 0); // مسافة بادئة للنص
        //    btn.Cursor = Cursors.Hand;

        //    // إضافة حدث عند الضغط (اختياري)
        //    btn.Click += (s, e) => { if (btn.Text == "نقطة البيع (POS)"){ MessageBox.Show($"تم اختيار: {text}"); new Form2().ShowDialog(); } };

        //            //الصيدلية الحديثة
        //            //Pharmacy POS




        //        // نضيف الزر للوحة، ونستخدم BringToFront لعكس الترتيب لأن Dock=Top يرتب عكسياً
        //        parentPanel.Controls.Add(btn);
        //        btn.BringToFront();
        //    }




        //pnlHeader
        //pnlHeader.

        //```csharp
        //        //pnlHeader.BackColor = Color.FromArgb(0, 120, 215);
        //                pnlHeader.Height = 70;
        //        pnlHeader.Dock = DockStyle.Top;

        //Label lblTitle = new Label();
        //        lblTitle.Text = "نظام إدارة صيدلية - POS";
        //        lblTitle.ForeColor = Color.White;
        //        lblTitle.Font = new Font("Tahoma", 18, FontStyle.Bold);
        //                lblTitle.AutoSize = true;
        //        lblTitle.Left = 20;
        //        lblTitle.Top = 20;

        //        pnlHeader.Controls.Add(lblTitle);
        //        ```




        private void btnProductForm_Click(object sender, EventArgs e)
        {
            new ProductsForm().ShowDialog();    
        }

        private void btnSaleForm_Click(object sender, EventArgs e)
        {
            new CashierSaleForm().ShowDialog();

        }

        private void btnFormtoTryCode_Click(object sender, EventArgs e)
        {
            new Form1().ShowDialog();

        }

        private void SalesCart_Click(object sender, EventArgs e)
        {
            new Form2().ShowDialog(); 
        }

        private void FormTool_Click(object sender, EventArgs e)
        {
            new Form3().ShowDialog();
        }
    }
}
