using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Reflection;
using System.Windows.Forms;

namespace fulbank.Helpers
{
    /// <summary>
    /// Thème centralisé pour toute l'application FULBANK.
    /// Fournit couleurs, polices et méthodes de style cohérentes.
    /// </summary>
    public static class UITheme
    {
        // ═══════════════════════════════════════════
        //  PALETTE DE COULEURS
        // ═══════════════════════════════════════════
        public static readonly Color Primary = Color.FromArgb(26, 35, 126);         // Indigo profond
        public static readonly Color PrimaryDark = Color.FromArgb(18, 25, 90);      // Header / sidebar
        public static readonly Color PrimaryLight = Color.FromArgb(48, 63, 159);    // Hover sidebar
        public static readonly Color Accent = Color.FromArgb(66, 133, 244);         // Bleu Google-like
        public static readonly Color AccentLight = Color.FromArgb(100, 181, 246);   // Hover accent
        public static readonly Color AccentSoft = Color.FromArgb(227, 242, 253);    // Fond sélection légère

        public static readonly Color Background = Color.FromArgb(243, 245, 249);    // Gris très clair
        public static readonly Color CardBackground = Color.White;
        public static readonly Color CardBorder = Color.FromArgb(228, 231, 236);    // Bordure carte
        public static readonly Color SidebarBg = Color.FromArgb(23, 30, 96);        // Sidebar sombre

        public static readonly Color TextPrimary = Color.FromArgb(33, 37, 41);      // Texte principal
        public static readonly Color TextSecondary = Color.FromArgb(108, 117, 125); // Texte secondaire
        public static readonly Color TextMuted = Color.FromArgb(173, 181, 189);     // Texte discret
        public static readonly Color TextOnPrimary = Color.White;
        public static readonly Color TextOnPrimaryMuted = Color.FromArgb(167, 176, 224); // Texte clair sur fond sombre

        public static readonly Color Success = Color.FromArgb(40, 167, 69);         // Vert succès
        public static readonly Color Warning = Color.FromArgb(255, 193, 7);         // Jaune avertissement
        public static readonly Color Danger = Color.FromArgb(220, 53, 69);          // Rouge erreur
        public static readonly Color Info = Color.FromArgb(23, 162, 184);           // Bleu info

        public static readonly Color InputBorder = Color.FromArgb(206, 212, 218);   // Bordure input
        public static readonly Color InputFocusBorder = Color.FromArgb(66, 133, 244); // Bordure focus
        public static readonly Color InputBackground = Color.White;

        public static readonly Color BtnPrimary = Color.FromArgb(66, 133, 244);
        public static readonly Color BtnPrimaryHover = Color.FromArgb(53, 112, 212);
        public static readonly Color BtnSecondary = Color.FromArgb(108, 117, 125);
        public static readonly Color BtnSuccess = Color.FromArgb(40, 167, 69);
        public static readonly Color BtnDanger = Color.FromArgb(220, 53, 69);

        // ═══════════════════════════════════════════
        //  POLICES
        // ═══════════════════════════════════════════
        public static Font FontTitle => new Font("Segoe UI", 24F, FontStyle.Bold);
        public static Font FontSubtitle => new Font("Segoe UI", 14F, FontStyle.Regular);
        public static Font FontHeading => new Font("Segoe UI", 16F, FontStyle.Bold);
        public static Font FontHeading2 => new Font("Segoe UI Semibold", 13F, FontStyle.Bold);
        public static Font FontBody => new Font("Segoe UI", 10F, FontStyle.Regular);
        public static Font FontBodyBold => new Font("Segoe UI", 10F, FontStyle.Bold);
        public static Font FontSmall => new Font("Segoe UI", 9F, FontStyle.Regular);
        public static Font FontInput => new Font("Segoe UI", 11F, FontStyle.Regular);
        public static Font FontButton => new Font("Segoe UI Semibold", 10F, FontStyle.Bold);
        public static Font FontButtonLarge => new Font("Segoe UI Semibold", 12F, FontStyle.Bold);
        public static Font FontSidebarItem => new Font("Segoe UI", 10F, FontStyle.Regular);
        public static Font FontClock => new Font("Segoe UI", 16F, FontStyle.Bold);
        public static Font FontMega => new Font("Segoe UI", 28F, FontStyle.Bold);
        public static Font FontLabel => new Font("Segoe UI Semibold", 9F, FontStyle.Bold);

        // ═══════════════════════════════════════════
        //  LOGO
        // ═══════════════════════════════════════════
        private static Image? _logoCache;

        /// <summary>
        /// Charge le logo embarqué (Resources/logo.png). Retourne null si introuvable.
        /// </summary>
        public static Image? GetLogo()
        {
            if (_logoCache != null) return _logoCache;
            try
            {
                var asm = Assembly.GetExecutingAssembly();
                var stream = asm.GetManifestResourceStream("fulbank.Resources.logo.png");
                if (stream != null)
                    _logoCache = Image.FromStream(stream);
            }
            catch { }
            return _logoCache;
        }

        // ═══════════════════════════════════════════
        //  DIMENSIONS
        // ═══════════════════════════════════════════
        public const int SidebarWidth = 240;
        public const int HeaderHeight = 70;
        public const int CardRadius = 12;
        public const int CardPadding = 20;
        public const int InputHeight = 38;
        public const int ButtonHeight = 42;
        public const int ButtonRadius = 8;
        public const int Spacing = 12;
        public const int SpacingLarge = 24;

        // ═══════════════════════════════════════════
        //  MÉTHODES DE STYLE
        // ═══════════════════════════════════════════

        /// <summary>Applique le style de bouton principal (bleu accent)</summary>
        public static void StylePrimaryButton(Button btn, int width = 160, int height = 42)
        {
            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 0;
            btn.BackColor = BtnPrimary;
            btn.ForeColor = Color.White;
            btn.Font = FontButton;
            btn.Size = new Size(width, height);
            btn.Cursor = Cursors.Hand;
            btn.MouseEnter += (s, e) => btn.BackColor = BtnPrimaryHover;
            btn.MouseLeave += (s, e) => btn.BackColor = BtnPrimary;
        }

        /// <summary>Applique le style de bouton secondaire (gris outline)</summary>
        public static void StyleSecondaryButton(Button btn, int width = 160, int height = 42)
        {
            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderColor = CardBorder;
            btn.FlatAppearance.BorderSize = 1;
            btn.BackColor = Color.White;
            btn.ForeColor = TextSecondary;
            btn.Font = FontButton;
            btn.Size = new Size(width, height);
            btn.Cursor = Cursors.Hand;
            btn.MouseEnter += (s, e) => { btn.BackColor = Background; };
            btn.MouseLeave += (s, e) => { btn.BackColor = Color.White; };
        }

        /// <summary>Applique le style de bouton succès (vert)</summary>
        public static void StyleSuccessButton(Button btn, int width = 160, int height = 42)
        {
            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 0;
            btn.BackColor = BtnSuccess;
            btn.ForeColor = Color.White;
            btn.Font = FontButton;
            btn.Size = new Size(width, height);
            btn.Cursor = Cursors.Hand;
            btn.MouseEnter += (s, e) => btn.BackColor = Color.FromArgb(33, 140, 57);
            btn.MouseLeave += (s, e) => btn.BackColor = BtnSuccess;
        }

        /// <summary>Applique le style de bouton danger (rouge)</summary>
        public static void StyleDangerButton(Button btn, int width = 160, int height = 42)
        {
            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 0;
            btn.BackColor = BtnDanger;
            btn.ForeColor = Color.White;
            btn.Font = FontButton;
            btn.Size = new Size(width, height);
            btn.Cursor = Cursors.Hand;
            btn.MouseEnter += (s, e) => btn.BackColor = Color.FromArgb(185, 43, 56);
            btn.MouseLeave += (s, e) => btn.BackColor = BtnDanger;
        }

        /// <summary>Crée un panel de type "carte" avec fond blanc, ombre et bordure subtile</summary>
        public static Panel CreateCard(int x, int y, int width, int height)
        {
            var card = new Panel
            {
                Location = new Point(x, y),
                Size = new Size(width, height),
                BackColor = CardBackground,
                Padding = new Padding(CardPadding),
            };
            card.Paint += (s, e) =>
            {
                var g = e.Graphics;
                g.SmoothingMode = SmoothingMode.AntiAlias;
                using var shadowPen = new Pen(Color.FromArgb(12, 0, 0, 0), 1);
                g.DrawRectangle(shadowPen, 1, 1, card.Width - 2, card.Height - 2);
                using var pen = new Pen(CardBorder, 1);
                g.DrawRectangle(pen, 0, 0, card.Width - 1, card.Height - 1);
            };
            return card;
        }

        /// <summary>Crée un label de titre de section</summary>
        public static Label CreateSectionTitle(string text, int x, int y)
        {
            return new Label
            {
                Text = text,
                Font = FontHeading2,
                ForeColor = TextPrimary,
                Location = new Point(x, y),
                AutoSize = true
            };
        }

        /// <summary>Crée un label de valeur mise en évidence</summary>
        public static Label CreateValueLabel(string text, int x, int y, Color? color = null)
        {
            return new Label
            {
                Text = text,
                Font = new Font("Segoe UI", 20F, FontStyle.Bold),
                ForeColor = color ?? Primary,
                Location = new Point(x, y),
                AutoSize = true
            };
        }

        /// <summary>Crée un input stylisé avec label</summary>
        public static (Label label, TextBox textBox) CreateLabeledInput(string labelText, int x, int y, int width = 320, bool isPassword = false)
        {
            var lbl = new Label
            {
                Text = labelText,
                Font = FontLabel,
                ForeColor = TextSecondary,
                Location = new Point(x, y),
                AutoSize = true
            };

            var txt = new TextBox
            {
                Font = FontInput,
                Location = new Point(x, y + 22),
                Size = new Size(width, InputHeight),
                BorderStyle = BorderStyle.FixedSingle,
                BackColor = InputBackground,
            };

            if (isPassword) txt.PasswordChar = '●';
            return (lbl, txt);
        }

        /// <summary>Crée un ComboBox stylisé avec label</summary>
        public static (Label label, ComboBox combo) CreateLabeledCombo(string labelText, int x, int y, int width = 320)
        {
            var lbl = new Label
            {
                Text = labelText,
                Font = FontLabel,
                ForeColor = TextSecondary,
                Location = new Point(x, y),
                AutoSize = true
            };

            var cmb = new ComboBox
            {
                Font = FontInput,
                Location = new Point(x, y + 22),
                Size = new Size(width, 30),
                DropDownStyle = ComboBoxStyle.DropDownList,
                FlatStyle = FlatStyle.Flat,
                BackColor = InputBackground,
            };

            return (lbl, cmb);
        }

        /// <summary>Crée un bouton de navigation pour la sidebar</summary>
        public static Button CreateSidebarButton(string icon, string text, int yPosition, EventHandler clickHandler)
        {
            var btn = new Button
            {
                Text = $"  {icon}   {text}",
                TextAlign = ContentAlignment.MiddleLeft,
                Font = FontSidebarItem,
                ForeColor = Color.FromArgb(26, 35, 126),
                BackColor = Color.Transparent,
                FlatStyle = FlatStyle.Flat,
                Location = new Point(0, yPosition),
                Size = new Size(SidebarWidth, 44),
                Cursor = Cursors.Hand,
                Padding = new Padding(16, 0, 0, 0),
            };
            btn.FlatAppearance.BorderSize = 0;
            btn.FlatAppearance.MouseOverBackColor = Color.FromArgb(200, 220, 245);
            btn.FlatAppearance.MouseDownBackColor = Color.FromArgb(180, 210, 240);
            btn.Click += clickHandler;
            return btn;
        }

        /// <summary>Configure un ListView avec le thème moderne</summary>
        public static void StyleListView(ListView lv)
        {
            lv.View = View.Details;
            lv.FullRowSelect = true;
            lv.GridLines = false;
            lv.BorderStyle = BorderStyle.None;
            lv.Font = FontBody;
            lv.ForeColor = TextPrimary;
            lv.BackColor = CardBackground;
            lv.HeaderStyle = ColumnHeaderStyle.Nonclickable;
            lv.OwnerDraw = true;

            lv.DrawColumnHeader += (s, e) =>
            {
                using var bgBrush = new SolidBrush(Color.FromArgb(243, 245, 249));
                e.Graphics.FillRectangle(bgBrush, e.Bounds);

                using var borderPen = new Pen(CardBorder, 1);
                e.Graphics.DrawLine(borderPen, e.Bounds.Left, e.Bounds.Bottom - 1, e.Bounds.Right, e.Bounds.Bottom - 1);

                using var font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold);
                using var textBrush = new SolidBrush(Primary);
                var textRect = new Rectangle(e.Bounds.X + 6, e.Bounds.Y, e.Bounds.Width - 6, e.Bounds.Height);
                var sf = new StringFormat { LineAlignment = StringAlignment.Center };
                e.Graphics.DrawString(e.Header.Text, font, textBrush, textRect, sf);
            };

            lv.DrawItem += (s, e) => { e.DrawDefault = true; };
            lv.DrawSubItem += (s, e) => { e.DrawDefault = true; };
        }

        /// <summary>Applique le style à un formulaire dialog</summary>
        public static void StyleDialogForm(Form form, string title, int width = 520, int height = 500)
        {
            form.Text = $"FULBANK — {title}";
            form.FormBorderStyle = FormBorderStyle.Sizable;
            form.MaximizeBox = false;
            form.MinimizeBox = false;
            form.StartPosition = FormStartPosition.CenterParent;
            form.BackColor = Background;
            form.Font = FontBody;
            form.ClientSize = new Size(width, height);
            form.MinimumSize = form.Size;
        }

        /// <summary>Crée un header coloré avec gradient pour les formulaires dialog</summary>
        public static Panel CreateDialogHeader(string title, string subtitle = "")
        {
            var panel = new Panel
            {
                Dock = DockStyle.Top,
                Height = 80,
                BackColor = Primary,
                Padding = new Padding(30, 0, 0, 0),
            };
            panel.Paint += (s, e) =>
            {
                using var brush = new LinearGradientBrush(
                    panel.ClientRectangle,
                    PrimaryDark, Primary,
                    LinearGradientMode.Horizontal);
                e.Graphics.FillRectangle(brush, panel.ClientRectangle);
            };

            var lblTitle = new Label
            {
                Text = title,
                Font = FontHeading,
                ForeColor = Color.White,
                BackColor = Color.Transparent,
                Location = new Point(30, subtitle == "" ? 25 : 15),
                AutoSize = true,
            };
            panel.Controls.Add(lblTitle);

            if (subtitle != "")
            {
                var lblSub = new Label
                {
                    Text = subtitle,
                    Font = FontSmall,
                    ForeColor = TextOnPrimaryMuted,
                    BackColor = Color.Transparent,
                    Location = new Point(30, 45),
                    AutoSize = true,
                };
                panel.Controls.Add(lblSub);
            }

            return panel;
        }

        /// <summary>Crée une carte de résumé (dashboard) avec design amélioré</summary>
        public static Panel CreateSummaryCard(string title, string value, string icon, Color accentColor, int x, int y, int width = 220, int height = 100)
        {
            var card = new Panel
            {
                Location = new Point(x, y),
                Size = new Size(width, height),
                BackColor = CardBackground,
                Cursor = Cursors.Default,
            };
            card.Paint += (s, e) =>
            {
                var g = e.Graphics;
                g.SmoothingMode = SmoothingMode.AntiAlias;

                // Ombre subtile
                using var shadowPen = new Pen(Color.FromArgb(12, 0, 0, 0), 1);
                g.DrawRectangle(shadowPen, 1, 1, card.Width - 2, card.Height - 2);

                // Bordure principale
                using var pen = new Pen(CardBorder, 1);
                g.DrawRectangle(pen, 0, 0, card.Width - 1, card.Height - 1);

                // Barre de couleur à gauche (gradient)
                using var brush = new LinearGradientBrush(
                    new Rectangle(0, 0, 5, card.Height),
                    accentColor, Color.FromArgb(180, accentColor),
                    LinearGradientMode.Vertical);
                g.FillRectangle(brush, 0, 0, 5, card.Height);

                // Fond léger teinté de la couleur d'accent
                using var tintBrush = new SolidBrush(Color.FromArgb(6, accentColor));
                g.FillRectangle(tintBrush, 5, 0, card.Width - 6, card.Height);
            };

            var lblIcon = new Label
            {
                Text = icon,
                Font = new Font("Segoe UI", 24F),
                ForeColor = accentColor,
                BackColor = Color.Transparent,
                Location = new Point(16, 18),
                AutoSize = true,
            };
            card.Controls.Add(lblIcon);

            var lblTitle = new Label
            {
                Text = title.ToUpper(),
                Font = FontLabel,
                ForeColor = TextSecondary,
                BackColor = Color.Transparent,
                Location = new Point(62, 16),
                AutoSize = true,
            };
            card.Controls.Add(lblTitle);

            var lblValue = new Label
            {
                Text = value,
                Font = new Font("Segoe UI", 20F, FontStyle.Bold),
                ForeColor = Primary,
                BackColor = Color.Transparent,
                Location = new Point(62, 42),
                AutoSize = true,
                Name = "lblValue",
            };
            card.Controls.Add(lblValue);

            return card;
        }
    }
}
