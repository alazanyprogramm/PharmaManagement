using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PharmaManagement.Data
{
    //i
    using System;
    using System.Drawing;
    using System.Windows.Forms;

    public class GlassPanel : Panel
    {
        // درجة الشفافية (0-255)
        // 100 تعطي شفافية متوسطة جميلة
        private int opacity = 125;

        public GlassPanel()
        {
            // تفعيل دعم الشفافية
            this.SetStyle(ControlStyles.SupportsTransparentBackColor, true);
            this.SetStyle(ControlStyles.Opaque, true);
            this.SetStyle(ControlStyles.ResizeRedraw, true);
            this.BackColor = Color.Transparent;
        }

        protected override CreateParams CreateParams
        {
            get
            {
                CreateParams cp = base.CreateParams;
                cp.ExStyle |= 0x00000020; // WS_EX_TRANSPARENT
                return cp;
            }
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            using (var brush = new SolidBrush(Color.FromArgb(opacity, 0, 0, 0))) // لون أسود شفاف
            {
                e.Graphics.FillRectangle(brush, this.ClientRectangle);
            }
            base.OnPaint(e);
        }
    }
}
