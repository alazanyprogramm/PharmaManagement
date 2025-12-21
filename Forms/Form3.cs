using PharmaManagement.Data;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Configuration;
using System.Data;
using System.Drawing;
//using static System.Net.Mime.MediaTypeNames;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
//using static System.Net.Mime.MediaTypeNames;
//using static System.Net.Mime.MediaTypeNames;

namespace PharmaManagement.Forms
{
    public partial class Form3 : Form
    {
        private GlassPanel sidebarContainer;
        private GlassPanel headerPanel;
        private Button btns;
        //private    ToolStrip tool = new ToolStrip();
        
        public Form3()
        {
            InitializeComponent();
            ConfigureForm();
            
            //FormTool.ContentPanel.BackColor = Color.Transparent;
            //FormTool.LeftToolStripPanel.BackColor = Color.Transparent;
            InitaialLout();

        }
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
                Padding = new Padding(5,5,0,0),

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
                Padding= new Padding(5, 8, 5, 8),
                //Padding = new Padding(10, 50, 10, 10), // ترك مسافة من الأعلى أسفل الترويسة الوهمية
                WrapContents = false,
                AutoScroll = true,
                BackColor = Color.Transparent // مهم جداً للشفافية
            };
            sidebarContainer.Controls.Add(sidebarFlow);

            // إضافة الأزرار
            CreateSideBarButton(sidebarFlow,"Administration");
            CreateSideBarButton(sidebarFlow,"Products");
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
            btn.Image =Image.FromFile("C:\\Users\\Lenovo\\source\\repos\\PharmaManagement\\Resources\\" + text + ".png");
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
           else if(btn.Text == "Products")
            {
                new ProductPharma().ShowDialog();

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
        //private void SetupLeftSidebar()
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
        //    FormTool.LeftToolStripPanel.Controls.Add(sidebarPanel);

        //    // إضافة الأزرار المطلوبة مع أيقونات (باستخدام رموز Unicode أو Emojis كبديل سريع للأيقونات)
        //    CreateSideBarButton(sidebarPanel, "إدارة", "🛠️");
        //    CreateSideBarButton(sidebarPanel, "المنتجات", "💊");
        //    CreateSideBarButton(sidebarPanel, "المبيعات", "🛒");
        //    CreateSideBarButton(sidebarPanel, "التقارير", "📊");
        //}
        //private void CreateSideBarButton(FlowLayoutPanel parent, string text, string icon)
        //{
        //    // زر مخصص بتصميم عصري
        //    Button btn = new Button
        //    {
        //        Text = $"{icon} {text}",
        //        TextAlign = ContentAlignment.MiddleRight, // محاذاة النص لليمين
        //        Width = 180,
        //        Height = 45,
        //        Margin = new Padding(5, 8, 5, 8),
        //        FlatStyle = FlatStyle.Flat,
        //        //FlatAppearance.BorderSize = 0,
        //        Font = new Font("Segoe UI", 10, FontStyle.Bold),
        //        ForeColor = Color.White,
        //        // لون خلفية الزر يكون شفافاً أو لون مميز عند التفاعل
        //        BackColor = Color.FromArgb(50, 50, 50)
        //    };

        //    btn.FlatAppearance.MouseOverBackColor = Color.SeaGreen;
        //    btn.FlatAppearance.MouseDownBackColor = Color.DarkSeaGreen;

        //    // ربط الحدث (هنا يمكنك إضافة الـ Logic الخاص بالانتقال بين الواجهات)
        //    btn.Click += (s, e) => MessageBox.Show($"تم النقر على: {text}");

        //    parent.Controls.Add(btn);
        //}
        //private void AddMenuButton(string text,ToolStrip tools)
        //{
        //    var btn = new ToolStripButton(text);
        //    btn.Text = text;
        //    btn.Dock = DockStyle.Top;
        //    btn.Width = 180;
        //    btn.Height = 120;
        //    //btn.FlatStyle = FlatStyle.Flat;
        //    //btn.FlatAppearance.BorderSize = 0;
        //    //btn.FlatAppearance.MouseOverBackColor = Color.FromArgb(50, 255, 255, 255); // لون عند التمرير
        //    //btn.FlatAppearance.MouseDownBackColor = Color.FromArgb(100, 46, 204, 113); // لون عند الضغط
        //    btn.BackColor = Color.Transparent;
        //    btn.ForeColor = Color.Black;
        //    btn.Font = new Font("Segoe UI", 12, FontStyle.Bold);
        //    btn.TextImageRelation = TextImageRelation.ImageAboveText;
        //    btn.ImageAlign = ContentAlignment.TopCenter;
        //    btn.TextAlign = ContentAlignment.BottomCenter;
        //    btn.Image = Image.FromFile("C:\\Users\\Lenovo\\source\\repos\\PharmaManagement\\Resources\\ahmed.png");

        //    //btn.TextAlign = ContentAlignment.MiddleLeft;
        //    btn.Padding = new Padding(10, 0, 0, 0); // مسافة بادئة للنص
        //    //btn.Cursor = Cursors.Hand;

        //    // إضافة حدث عند الضغط (اختياري)
        //    btn.Click += (s, e) => { if (btn.Text =="المبيعات") { MessageBox.Show($"تم اختيار: {text}"); new Form2().ShowDialog(); } };

        //    //الصيدلية الحديثة
        //    //Pharmacy POS




        //    // نضيف الزر للوحة، ونستخدم BringToFront لعكس الترتيب لأن Dock=Top يرتب عكسياً
        //    //parentPanel.Controls.Add(btn);
        //    //tool.Items.AddRange(parentPanel);
        //    tools.Items.Add(btn);


        //    FormTool.LeftToolStripPanel.Controls.Add(tools);

        //    //btn.BringToFront();
        //}
    }
}
