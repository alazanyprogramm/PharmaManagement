using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PharmaManagement.Data.Models
{
    public static class UIHelper
    {
//        using System;
//using System.Drawing;
//using System.Windows.Forms;

//public static class UIHelper
//    {
        // ألوان الهوية البصرية
        public static Color ColorPrimary = Color.SeaGreen;
        public static Color ColorBackground = Color.FromArgb(45, 45, 48);
        public static Color ColorGlass = Color.FromArgb(40, 0, 0, 0); // شفافية داكنة
        public static Color ColorText = Color.White;

        // تنسيق الجداول الزجاجية
        public static void StyleGlassGrid(DataGridView dgv)
        {
            dgv.BackgroundColor = Color.FromArgb(30, 30, 30);
            dgv.BorderStyle = BorderStyle.None;
            dgv.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgv.GridColor = Color.FromArgb(60, 60, 60);
            dgv.RowHeadersVisible = false;
            dgv.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgv.RowTemplate.Height = 35;
            dgv.EnableHeadersVisualStyles = false;
            dgv.RightToLeft = RightToLeft.Yes;

            // Header
            dgv.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dgv.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(50, 50, 50);
            dgv.ColumnHeadersDefaultCellStyle.ForeColor = ColorPrimary;
            dgv.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            dgv.ColumnHeadersHeight = 45;

            // Rows
            dgv.DefaultCellStyle.BackColor = Color.FromArgb(40, 40, 40);
            dgv.DefaultCellStyle.ForeColor = ColorText;
            dgv.DefaultCellStyle.Font = new Font("Segoe UI", 9, FontStyle.Regular);
            dgv.DefaultCellStyle.SelectionBackColor = ColorPrimary;
            dgv.DefaultCellStyle.SelectionForeColor = ColorText;
        }

        // إنشاء زر مسطح حديث
        public static Button CreateFlatButton(string text, Color bgColor, string icon = "")
        {
            Button btn = new Button();
            btn.Text = icon + " " + text;
            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 0;
            btn.BackColor = bgColor;
            btn.ForeColor = Color.White;
            btn.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            btn.Cursor = Cursors.Hand;
            btn.Height = 40;
            btn.AutoSize = true;
            btn.Padding = new Padding(10, 0, 10, 0);

            // Hover Animation Simple
            btn.MouseEnter += (s, e) => btn.BackColor = ControlPaint.Light(bgColor);
            btn.MouseLeave += (s, e) => btn.BackColor = bgColor;

            return btn;
        }

        // تفعيل Double Buffering للأداء
        public static void SetDoubleBuffered(Control c)
        {
            if (System.Windows.Forms.SystemInformation.TerminalServerSession) return;
            System.Reflection.PropertyInfo p = typeof(Control).GetProperty("DoubleBuffered", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
            p.SetValue(c, true, null);
        }
    }
}

