using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Text;
using System.Linq;
using System.Windows.Forms;
using fulbank.Helpers;
using fulbank.Models;
using fulbank.Services;

namespace fulbank.Forms
{
    public partial class CoursForm : Form
    {
        private ListView listViewCours;
        private Button btnActualiser, btnFermer;
        private Panel panelChart;
        private Button btnBTC, btnETH, btnUSDT, btnBNB;
        private Label lblChartTitle, lblChartPrice, lblChartVariation;
        private string _selectedCrypto = "BTC";
        private List<Cours> _historiqueData = new();
        private Button? _activeButton;
        private ToolTip _chartTooltip;
        private int _hoveredPointIndex = -1;

        public CoursForm()
        {
            InitializeComponent();
            LoadCours();
            SelectCryptoButton(btnBTC, "BTC");
        }

        private void LoadCours()
        {
            listViewCours.Items.Clear();
            var cours = DataService.GetCours();
            int idx = 0;

            foreach (var c in cours)
            {
                var item = new ListViewItem(c.Cryptomonnaie);
                item.SubItems.Add($"{c.Taux:N2} €");

                string varSign = c.Variation24h >= 0 ? "+" : "";
                item.SubItems.Add($"{varSign}{c.Variation24h:0.00}%");
                item.SubItems.Add($"{c.Volume24h / 1000000:N0} M€");
                item.SubItems.Add(c.DateHeure.ToString("HH:mm:ss"));

                if (c.Variation24h > 0)
                    item.ForeColor = UITheme.Success;
                else if (c.Variation24h < 0)
                    item.ForeColor = UITheme.Danger;

                if (idx % 2 == 1)
                    item.BackColor = Color.FromArgb(248, 249, 252);

                listViewCours.Items.Add(item);
                idx++;
            }

            LoadChartData();
        }

        private void LoadChartData()
        {
            _historiqueData = DataService.GetHistoriqueCours(_selectedCrypto, 50);

            var coursActuel = DataService.GetCoursCrypto(_selectedCrypto);
            if (coursActuel != null)
            {
                if (_historiqueData.Count == 0 || _historiqueData.Last().DateHeure != coursActuel.DateHeure)
                    _historiqueData.Add(coursActuel);

                lblChartPrice.Text = $"{coursActuel.Taux:N2} €";
                string sign = coursActuel.Variation24h >= 0 ? "▲ +" : "▼ ";
                lblChartVariation.Text = $"{sign}{coursActuel.Variation24h:0.00}%";
                lblChartVariation.ForeColor = coursActuel.Variation24h >= 0 ? UITheme.Success : UITheme.Danger;
            }
            else
            {
                lblChartPrice.Text = "— €";
                lblChartVariation.Text = "";
            }

            string name = _selectedCrypto switch
            {
                "BTC" => "Bitcoin",
                "ETH" => "Ethereum",
                "USDT" => "Tether",
                "BNB" => "Binance Coin",
                _ => _selectedCrypto
            };
            lblChartTitle.Text = $"{name} ({_selectedCrypto})";

            panelChart.Invalidate();
        }

        private void SelectCryptoButton(Button btn, string crypto)
        {
            _selectedCrypto = crypto;

            foreach (var b in new[] { btnBTC, btnETH, btnUSDT, btnBNB })
            {
                b.BackColor = Color.FromArgb(55, 65, 81);
                b.ForeColor = Color.FromArgb(200, 210, 220);
                b.FlatAppearance.BorderColor = Color.FromArgb(75, 85, 99);
            }

            btn.BackColor = UITheme.Accent;
            btn.ForeColor = Color.White;
            btn.FlatAppearance.BorderColor = UITheme.Accent;
            _activeButton = btn;

            LoadChartData();
        }

        private void btnActualiser_Click(object? sender, EventArgs e)
        {
            btnActualiser.Enabled = false;
            btnActualiser.Text = "⏳  Chargement...";
            Application.DoEvents();

            try { LoadCours(); }
            finally
            {
                btnActualiser.Text = "⟳  Actualiser";
                btnActualiser.Enabled = true;
            }
        }

        private void btnFermer_Click(object? sender, EventArgs e)
        {
            this.Close();
        }

        // ═══════════════════════════════════════════════════
        //  DESSIN DU GRAPHIQUE GDI+
        // ═══════════════════════════════════════════════════
        private void PanelChart_Paint(object? sender, PaintEventArgs e)
        {
            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = TextRenderingHint.ClearTypeGridFit;

            int w = panelChart.Width;
            int h = panelChart.Height;

            // Fond sombre avec léger dégradé
            using (var bgBrush = new LinearGradientBrush(
                new Rectangle(0, 0, w, h),
                Color.FromArgb(15, 20, 35),
                Color.FromArgb(22, 28, 45),
                LinearGradientMode.Vertical))
            {
                g.FillRectangle(bgBrush, 0, 0, w, h);
            }

            if (_historiqueData.Count < 2)
            {
                using var noDataFont = new Font("Segoe UI", 11F, FontStyle.Regular);
                using var noDataBrush = new SolidBrush(Color.FromArgb(110, 140, 170));
                string msg = _historiqueData.Count == 0
                    ? "📊 Aucune donnée historique disponible.\nCliquez sur « Actualiser » plusieurs fois pour construire l'historique."
                    : "📊 Encore une actualisation pour afficher la courbe…";
                var sf = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };
                g.DrawString(msg, noDataFont, noDataBrush, new RectangleF(0, 0, w, h), sf);
                return;
            }

            // Marges
            int mL = 80, mR = 25, mT = 15, mB = 35;
            int cW = w - mL - mR;
            int cH = h - mT - mB;
            if (cW <= 0 || cH <= 0) return;

            // Plage des prix
            decimal minP = _historiqueData.Min(c => c.Taux);
            decimal maxP = _historiqueData.Max(c => c.Taux);
            decimal range = maxP - minP;
            if (range == 0) range = maxP * 0.02m;
            decimal pad = range * 0.12m;
            minP -= pad; maxP += pad;
            range = maxP - minP;

            // Grille horizontale + labels prix
            using var gridPen = new Pen(Color.FromArgb(20, 255, 255, 255), 1) { DashStyle = DashStyle.Dot };
            using var gridFont = new Font("Consolas", 8F);
            using var gridBrush = new SolidBrush(Color.FromArgb(90, 160, 185, 210));

            int nbGrid = 5;
            for (int i = 0; i <= nbGrid; i++)
            {
                float yr = (float)i / nbGrid;
                float yp = mT + yr * cH;
                g.DrawLine(gridPen, mL, yp, w - mR, yp);

                decimal price = maxP - (decimal)yr * range;
                string lbl = price >= 10000 ? $"{price:N0}" : price >= 1 ? $"{price:N2}" : $"{price:N4}";
                g.DrawString(lbl + " €", gridFont, gridBrush, 2, yp - 7);
            }

            // Convertir en points graphiques
            var points = new PointF[_historiqueData.Count];
            for (int i = 0; i < _historiqueData.Count; i++)
            {
                float xr = (float)i / (_historiqueData.Count - 1);
                float x = mL + xr * cW;
                float yr = (float)((maxP - _historiqueData[i].Taux) / range);
                float y = mT + yr * cH;
                points[i] = new PointF(x, y);
            }

            // Tendance : hausse ou baisse
            bool isUp = _historiqueData.Last().Taux >= _historiqueData.First().Taux;
            Color lineCol = isUp ? Color.FromArgb(52, 211, 153) : Color.FromArgb(248, 113, 113);
            Color glowCol = isUp ? Color.FromArgb(34, 197, 94) : Color.FromArgb(239, 68, 68);

            // Remplissage gradient sous la courbe
            using (var fillPath = new GraphicsPath())
            {
                fillPath.AddLines(points);
                fillPath.AddLine(points[^1].X, points[^1].Y, points[^1].X, mT + cH);
                fillPath.AddLine(points[^1].X, mT + cH, points[0].X, mT + cH);
                fillPath.CloseFigure();

                using var fillBrush = new LinearGradientBrush(
                    new Rectangle(0, mT, w, cH),
                    Color.FromArgb(35, lineCol.R, lineCol.G, lineCol.B),
                    Color.FromArgb(2, lineCol.R, lineCol.G, lineCol.B),
                    LinearGradientMode.Vertical);
                g.FillPath(fillBrush, fillPath);
            }

            // Glow derrière la ligne
            using (var glowPen = new Pen(Color.FromArgb(40, glowCol.R, glowCol.G, glowCol.B), 8))
            {
                g.DrawLines(glowPen, points);
            }

            // Ligne principale
            using var linePen = new Pen(lineCol, 2.5f) { LineJoin = LineJoin.Round };
            g.DrawLines(linePen, points);

            // Point survolé (hover)
            if (_hoveredPointIndex >= 0 && _hoveredPointIndex < points.Length)
            {
                var hp = points[_hoveredPointIndex];
                // Ligne verticale pointillée
                using var vPen = new Pen(Color.FromArgb(60, 255, 255, 255), 1) { DashStyle = DashStyle.Dash };
                g.DrawLine(vPen, hp.X, mT, hp.X, mT + cH);
                // Point
                using var hBrush = new SolidBrush(lineCol);
                g.FillEllipse(hBrush, hp.X - 5, hp.Y - 5, 10, 10);
                using var hPen = new Pen(Color.White, 2);
                g.DrawEllipse(hPen, hp.X - 5, hp.Y - 5, 10, 10);
                // Bulle prix
                var hCours = _historiqueData[_hoveredPointIndex];
                string hText = $"{hCours.Taux:N2} € — {hCours.DateHeure:HH:mm:ss}";
                using var hFont = new Font("Consolas", 9F, FontStyle.Bold);
                var hSize = g.MeasureString(hText, hFont);
                float bx = Math.Max(mL, Math.Min(hp.X - hSize.Width / 2, w - mR - hSize.Width - 10));
                float by = hp.Y - 28;
                if (by < mT) by = hp.Y + 12;
                using var bubbleBg = new SolidBrush(Color.FromArgb(220, 30, 35, 55));
                g.FillRoundedRectangle(bubbleBg, bx - 6, by - 3, hSize.Width + 12, hSize.Height + 6, 4);
                using var bubbleBorder = new Pen(Color.FromArgb(80, lineCol.R, lineCol.G, lineCol.B), 1);
                g.DrawRoundedRectangle(bubbleBorder, bx - 6, by - 3, hSize.Width + 12, hSize.Height + 6, 4);
                using var hTextBrush = new SolidBrush(Color.White);
                g.DrawString(hText, hFont, hTextBrush, bx, by);
            }

            // Dernier point avec halo animé
            var last = points[^1];
            using (var haloBrush = new SolidBrush(Color.FromArgb(35, lineCol.R, lineCol.G, lineCol.B)))
            {
                g.FillEllipse(haloBrush, last.X - 10, last.Y - 10, 20, 20);
            }
            using (var dotBrush = new SolidBrush(lineCol))
            {
                g.FillEllipse(dotBrush, last.X - 4.5f, last.Y - 4.5f, 9, 9);
            }
            using (var dotPen = new Pen(Color.White, 1.8f))
            {
                g.DrawEllipse(dotPen, last.X - 4.5f, last.Y - 4.5f, 9, 9);
            }

            // Labels temporels
            using var dateFont = new Font("Segoe UI", 7.5F);
            using var dateBrush = new SolidBrush(Color.FromArgb(70, 160, 185, 210));
            int nbDates = Math.Min(6, _historiqueData.Count);
            for (int i = 0; i < nbDates; i++)
            {
                int di = (int)((float)i / (nbDates - 1) * (_historiqueData.Count - 1));
                float xp = points[di].X;
                string dl = _historiqueData[di].DateHeure.ToString("HH:mm");
                var ds = g.MeasureString(dl, dateFont);
                g.DrawString(dl, dateFont, dateBrush, xp - ds.Width / 2, h - mB + 10);
                g.DrawLine(gridPen, xp, mT + cH, xp, mT + cH + 4);
            }
        }

        private void PanelChart_MouseMove(object? sender, MouseEventArgs e)
        {
            if (_historiqueData.Count < 2) return;

            int mL = 80, mR = 25;
            int cW = panelChart.Width - mL - mR;
            if (cW <= 0) return;

            float relX = e.X - mL;
            if (relX < 0 || relX > cW)
            {
                if (_hoveredPointIndex != -1) { _hoveredPointIndex = -1; panelChart.Invalidate(); }
                return;
            }

            int idx = (int)Math.Round(relX / cW * (_historiqueData.Count - 1));
            idx = Math.Clamp(idx, 0, _historiqueData.Count - 1);

            if (idx != _hoveredPointIndex)
            {
                _hoveredPointIndex = idx;
                panelChart.Invalidate();
            }
        }

        private void PanelChart_MouseLeave(object? sender, EventArgs e)
        {
            if (_hoveredPointIndex != -1)
            {
                _hoveredPointIndex = -1;
                panelChart.Invalidate();
            }
        }

        // ═══════════════════════════════════════════════════
        //  INITIALISATION DU FORMULAIRE
        // ═══════════════════════════════════════════════════
        private void InitializeComponent()
        {
            this.SuspendLayout();
            UITheme.StyleDialogForm(this, "Cours Crypto", 920, 700);

            var header = UITheme.CreateDialogHeader("Cours des Cryptomonnaies", "Prix en temps réel & historique");
            this.Controls.Add(header);

            // ═══ Barre sélecteur crypto + infos prix ═══
            var panelSelector = new Panel
            {
                Location = new Point(20, 88),
                Size = new Size(880, 55),
                BackColor = Color.Transparent,
                Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right,
            };
            this.Controls.Add(panelSelector);

            int bx = 0;
            this.btnBTC = MakeCryptoButton("₿  BTC", bx, "BTC"); bx += 108;
            this.btnETH = MakeCryptoButton("Ξ  ETH", bx, "ETH"); bx += 108;
            this.btnUSDT = MakeCryptoButton("₮  USDT", bx, "USDT"); bx += 108;
            this.btnBNB = MakeCryptoButton("◆  BNB", bx, "BNB");
            panelSelector.Controls.AddRange(new Control[] { btnBTC, btnETH, btnUSDT, btnBNB });

            this.lblChartTitle = new Label
            {
                Text = "Bitcoin (BTC)",
                Font = new Font("Segoe UI Semibold", 13F, FontStyle.Bold),
                ForeColor = UITheme.TextPrimary,
                Location = new Point(460, 0),
                AutoSize = true,
            };
            panelSelector.Controls.Add(lblChartTitle);

            this.lblChartPrice = new Label
            {
                Text = "— €",
                Font = new Font("Consolas", 19F, FontStyle.Bold),
                ForeColor = UITheme.Accent,
                Location = new Point(460, 24),
                AutoSize = true,
            };
            panelSelector.Controls.Add(lblChartPrice);

            this.lblChartVariation = new Label
            {
                Text = "",
                Font = new Font("Segoe UI", 11F, FontStyle.Bold),
                ForeColor = UITheme.Success,
                Location = new Point(700, 28),
                AutoSize = true,
            };
            panelSelector.Controls.Add(lblChartVariation);

            // ═══ Panel graphique ═══
            this.panelChart = new Panel
            {
                Location = new Point(20, 150),
                Size = new Size(880, 270),
                BackColor = Color.FromArgb(18, 22, 36),
                Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right,
                Cursor = Cursors.Cross,
            };
            panelChart.Paint += PanelChart_Paint;
            panelChart.MouseMove += PanelChart_MouseMove;
            panelChart.MouseLeave += PanelChart_MouseLeave;
            // Bordure subtile
            panelChart.Paint += (s, ev) =>
            {
                using var bPen = new Pen(Color.FromArgb(35, 100, 130, 170), 1);
                ev.Graphics.DrawRectangle(bPen, 0, 0, panelChart.Width - 1, panelChart.Height - 1);
            };
            this.Controls.Add(panelChart);

            _chartTooltip = new ToolTip { InitialDelay = 200 };

            // ═══ Carte avec tableau des cours ═══
            var cardCours = new Panel
            {
                Location = new Point(20, 430),
                Size = new Size(880, 205),
                BackColor = UITheme.CardBackground,
                Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right | AnchorStyles.Bottom,
            };
            cardCours.Paint += (s, ev) => {
                var g2 = ev.Graphics;
                using var shadowPen = new Pen(Color.FromArgb(12, 0, 0, 0), 1);
                g2.DrawRectangle(shadowPen, 1, 1, cardCours.Width - 2, cardCours.Height - 2);
                using var pen = new Pen(UITheme.CardBorder, 1);
                g2.DrawRectangle(pen, 0, 0, cardCours.Width - 1, cardCours.Height - 1);
                using var accentBrush = new LinearGradientBrush(
                    new Rectangle(0, 0, cardCours.Width, 3), UITheme.Primary, UITheme.Accent,
                    LinearGradientMode.Horizontal);
                g2.FillRectangle(accentBrush, 0, 0, cardCours.Width, 3);
            };
            this.Controls.Add(cardCours);

            this.listViewCours = new ListView();
            UITheme.StyleListView(listViewCours);
            listViewCours.Location = new Point(12, 12);
            listViewCours.Size = new Size(856, 180);
            listViewCours.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right | AnchorStyles.Bottom;
            listViewCours.Columns.Add("Cryptomonnaie", 180);
            listViewCours.Columns.Add("Cours (€)", 160);
            listViewCours.Columns.Add("Variation 24h", 140);
            listViewCours.Columns.Add("Volume 24h", 140);
            listViewCours.Columns.Add("Mise à jour", 130);
            cardCours.Controls.Add(listViewCours);

            // ═══ Boutons du bas ═══
            this.btnActualiser = new Button { Text = "⟳  Actualiser", Location = new Point(20, 648), Anchor = AnchorStyles.Bottom | AnchorStyles.Left };
            UITheme.StylePrimaryButton(btnActualiser, 165, 40);
            btnActualiser.Click += btnActualiser_Click;
            this.Controls.Add(btnActualiser);

            this.btnFermer = new Button { Text = "Fermer", Location = new Point(200, 648), Anchor = AnchorStyles.Bottom | AnchorStyles.Left };
            UITheme.StyleSecondaryButton(btnFermer, 120, 40);
            btnFermer.Click += btnFermer_Click;
            this.Controls.Add(btnFermer);

            this.ResumeLayout(false);
        }

        private Button MakeCryptoButton(string text, int x, string crypto)
        {
            var btn = new Button
            {
                Text = text,
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(55, 65, 81),
                ForeColor = Color.FromArgb(200, 210, 220),
                Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold),
                Size = new Size(100, 40),
                Location = new Point(x, 7),
                Cursor = Cursors.Hand,
            };
            btn.FlatAppearance.BorderSize = 1;
            btn.FlatAppearance.BorderColor = Color.FromArgb(75, 85, 99);
            btn.Click += (s, e) => SelectCryptoButton(btn, crypto);
            return btn;
        }
    }

    // Extension pour dessiner des rectangles arrondis (helper GDI+)
    public static class GraphicsExtensions
    {
        public static void FillRoundedRectangle(this Graphics g, Brush brush, float x, float y, float w, float h, float r)
        {
            using var path = RoundedRectPath(x, y, w, h, r);
            g.FillPath(brush, path);
        }

        public static void DrawRoundedRectangle(this Graphics g, Pen pen, float x, float y, float w, float h, float r)
        {
            using var path = RoundedRectPath(x, y, w, h, r);
            g.DrawPath(pen, path);
        }

        private static GraphicsPath RoundedRectPath(float x, float y, float w, float h, float r)
        {
            var path = new GraphicsPath();
            float d = r * 2;
            path.AddArc(x, y, d, d, 180, 90);
            path.AddArc(x + w - d, y, d, d, 270, 90);
            path.AddArc(x + w - d, y + h - d, d, d, 0, 90);
            path.AddArc(x, y + h - d, d, d, 90, 90);
            path.CloseFigure();
            return path;
        }
    }
}
