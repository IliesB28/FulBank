using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace fulbank.Forms
{
    public class ModernButton : Button
    {
        private int borderRadius = 10;
        private Color hoverBackColor = Color.FromArgb(100, 170, 220);
        private bool isHovered = false;

        public int BorderRadius
        {
            get => borderRadius;
            set { borderRadius = value; Invalidate(); }
        }

        public Color HoverBackColor
        {
            get => hoverBackColor;
            set => hoverBackColor = value;
        }

        public ModernButton()
        {
            FlatStyle = FlatStyle.Flat;
            FlatAppearance.BorderSize = 0;
            BackColor = Color.FromArgb(128, 194, 236);
            ForeColor = Color.FromArgb(34, 67, 153);
            Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            Cursor = Cursors.Hand;
        }

        protected override void OnMouseEnter(EventArgs e)
        {
            base.OnMouseEnter(e);
            isHovered = true;
            Invalidate();
        }

        protected override void OnMouseLeave(EventArgs e)
        {
            base.OnMouseLeave(e);
            isHovered = false;
            Invalidate();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            
            var rectSurface = ClientRectangle;
            var rectBorder = Rectangle.Inflate(rectSurface, -1, -1);
            
            using (var pathSurface = GetRoundedPath(rectSurface, borderRadius))
            using (var pathBorder = GetRoundedPath(rectBorder, borderRadius - 1))
            using (var penSurface = new Pen(Parent.BackColor, 2))
            using (var brushSurface = new SolidBrush(isHovered ? hoverBackColor : BackColor))
            {
                e.Graphics.FillPath(brushSurface, pathSurface);
                e.Graphics.DrawPath(penSurface, pathBorder);
            }

            TextRenderer.DrawText(e.Graphics, Text, Font, ClientRectangle, ForeColor,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
        }

        private GraphicsPath GetRoundedPath(Rectangle rect, int radius)
        {
            var path = new GraphicsPath();
            float curveSize = radius * 2F;

            path.StartFigure();
            path.AddArc(rect.X, rect.Y, curveSize, curveSize, 180, 90);
            path.AddArc(rect.Right - curveSize, rect.Y, curveSize, curveSize, 270, 90);
            path.AddArc(rect.Right - curveSize, rect.Bottom - curveSize, curveSize, curveSize, 0, 90);
            path.AddArc(rect.X, rect.Bottom - curveSize, curveSize, curveSize, 90, 90);
            path.CloseFigure();
            
            return path;
        }
    }

    public class ModernTextBox : TextBox
    {
        private Color borderColor = Color.FromArgb(128, 194, 236);
        private int borderSize = 2;
        private bool underlineStyle = false;

        public Color BorderColor
        {
            get => borderColor;
            set { borderColor = value; Invalidate(); }
        }

        public int BorderSize
        {
            get => borderSize;
            set { borderSize = value; Invalidate(); }
        }

        public bool UnderlineStyle
        {
            get => underlineStyle;
            set { underlineStyle = value; Invalidate(); }
        }

        public ModernTextBox()
        {
            BorderStyle = BorderStyle.None;
            Font = new Font("Segoe UI", 11F);
            Padding = new Padding(7);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            
            using (var pen = new Pen(borderColor, borderSize))
            {
                pen.Alignment = PenAlignment.Inset;
                
                if (underlineStyle)
                {
                    e.Graphics.DrawLine(pen, 0, Height - 1, Width, Height - 1);
                }
                else
                {
                    e.Graphics.DrawRectangle(pen, 0, 0, Width - 0.5F, Height - 0.5F);
                }
            }
        }

        protected override void WndProc(ref Message m)
        {
            base.WndProc(ref m);
            
            if (m.Msg == 0xF) // WM_PAINT
            {
                using (var g = Graphics.FromHwnd(Handle))
                using (var pen = new Pen(borderColor, borderSize))
                {
                    pen.Alignment = PenAlignment.Inset;
                    
                    if (underlineStyle)
                    {
                        g.DrawLine(pen, 0, Height - 1, Width, Height - 1);
                    }
                    else
                    {
                        g.DrawRectangle(pen, 0, 0, Width - 1, Height - 1);
                    }
                }
            }
        }
    }

    public class ModernPanel : Panel
    {
        private int borderRadius = 15;
        private Color gradientTop = Color.FromArgb(34, 67, 153);
        private Color gradientBottom = Color.FromArgb(45, 85, 180);
        private bool useGradient = false;

        public int BorderRadius
        {
            get => borderRadius;
            set { borderRadius = value; Invalidate(); }
        }

        public Color GradientTop
        {
            get => gradientTop;
            set { gradientTop = value; Invalidate(); }
        }

        public Color GradientBottom
        {
            get => gradientBottom;
            set { gradientBottom = value; Invalidate(); }
        }

        public bool UseGradient
        {
            get => useGradient;
            set { useGradient = value; Invalidate(); }
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            
            var rectSurface = ClientRectangle;
            
            using (var pathSurface = GetRoundedPath(rectSurface, borderRadius))
            {
                if (useGradient)
                {
                    using (var brush = new LinearGradientBrush(rectSurface, gradientTop, gradientBottom, 90F))
                    {
                        e.Graphics.FillPath(brush, pathSurface);
                    }
                }
                else
                {
                    using (var brush = new SolidBrush(BackColor))
                    {
                        e.Graphics.FillPath(brush, pathSurface);
                    }
                }
            }
        }

        private GraphicsPath GetRoundedPath(Rectangle rect, int radius)
        {
            var path = new GraphicsPath();
            float curveSize = radius * 2F;

            path.StartFigure();
            path.AddArc(rect.X, rect.Y, curveSize, curveSize, 180, 90);
            path.AddArc(rect.Right - curveSize, rect.Y, curveSize, curveSize, 270, 90);
            path.AddArc(rect.Right - curveSize, rect.Bottom - curveSize, curveSize, curveSize, 0, 90);
            path.AddArc(rect.X, rect.Bottom - curveSize, curveSize, curveSize, 90, 90);
            path.CloseFigure();
            
            return path;
        }
    }
}
