using System.Drawing;
using System.Windows.Forms;

namespace PersonalFinanceDashboard
{
    public class ModernCardPanel : Panel
    {
        public ModernCardPanel()
        {
            BackColor = Color.White;
            Padding = new Padding(14);
            Margin = new Padding(0);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            using Pen borderPen = new Pen(Color.FromArgb(222, 228, 236));
            Rectangle border = new Rectangle(0, 0, Width - 1, Height - 1);
            e.Graphics.DrawRectangle(borderPen, border);
        }
    }
}
