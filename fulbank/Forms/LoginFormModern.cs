using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using fulbank.Helpers;
using fulbank.Services;

namespace fulbank.Forms
{
    public partial class LoginFormModern : Form
    {
        private Panel panelLeft;
        private Panel panelRight;
        private Panel panelCard;
        private Label lblBrand, lblTagline, lblWelcome, lblSubWelcome;
        private Label lblEmail, lblMotDePasse;
        private TextBox txtEmail, txtMotDePasse;
        private Button btnConnexion, btnInscrire;
        private Label lblVersion;
        private CheckBox chkShowPassword;

        public LoginFormModern()
        {
            InitializeComponent();
            this.KeyPreview = true;
        }

        private void LoginForm_KeyPress(object? sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == (char)Keys.Enter)
            {
                btnConnexion_Click(sender, e);
            }
        }

        private void btnConnexion_Click(object? sender, EventArgs e)
        {
            string email = txtEmail.Text.Trim();
            string motDePasse = txtMotDePasse.Text;

            if (string.IsNullOrWhiteSpace(email))
            {
                ShowError("Veuillez saisir votre adresse email.");
                txtEmail.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(motDePasse))
            {
                ShowError("Veuillez saisir votre mot de passe.");
                txtMotDePasse.Focus();
                return;
            }

            btnConnexion.Enabled = false;
            btnConnexion.Text = "Connexion en cours...";
            Application.DoEvents();

            try
            {
                var authService = new AuthenticationService();
                bool success = authService.Connexion(email, motDePasse);

                if (success)
                {
                    var dashboardForm = new DashboardForm();
                    dashboardForm.FormClosed += (s, args) =>
                    {
                        authService.Deconnexion();
                        txtMotDePasse.Clear();
                        this.Show();
                    };
                    this.Hide();
                    dashboardForm.Show();
                }
                else
                {
                    ShowError("Email ou mot de passe incorrect.");
                    txtMotDePasse.Clear();
                    txtMotDePasse.Focus();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erreur lors de la connexion :\n{ex.Message}",
                    "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                btnConnexion.Enabled = true;
                btnConnexion.Text = "Se connecter";
            }
        }

        private void ShowError(string message)
        {
            MessageBox.Show(message, "Attention", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        private void btnInscrire_Click(object? sender, EventArgs e)
        {
            var inscriptionForm = new InscriptionForm();
            inscriptionForm.ShowDialog();
        }

        private void chkShowPassword_CheckedChanged(object? sender, EventArgs e)
        {
            txtMotDePasse.PasswordChar = chkShowPassword.Checked ? '\0' : '●';
        }

        protected override void OnResize(EventArgs e)
        {
            base.OnResize(e);
            if (panelCard == null || panelRight == null) return;

            // Centrer la carte dans le panneau droit
            int cardX = Math.Max(20, (panelRight.ClientSize.Width - panelCard.Width) / 2);
            int cardY = Math.Max(20, (panelRight.ClientSize.Height - panelCard.Height) / 2);
            panelCard.Location = new Point(cardX, cardY);

            // Centrer le branding dans le panneau gauche
            if (lblBrand != null && panelLeft != null && panelLeft.ClientSize.Height > 100)
            {
                int brandY = Math.Max(80, (panelLeft.ClientSize.Height - 200) / 2);
                lblBrand.Location = new Point(50, brandY);
                lblTagline.Location = new Point(50, brandY + 65);
            }
        }

        private void InitializeComponent()
        {
            this.SuspendLayout();

            // ═══════════════════════════════════════════
            //  PANNEAU GAUCHE — Branding
            // ═══════════════════════════════════════════
            this.panelLeft = new Panel
            {
                Dock = DockStyle.Left,
                Width = 380,
                BackColor = UITheme.Primary,
            };
            this.panelLeft.Paint += (s, e) =>
            {
                using var brush = new LinearGradientBrush(
                    panelLeft.ClientRectangle,
                    Color.FromArgb(235, 245, 255),
                    Color.FromArgb(180, 210, 240),
                    LinearGradientMode.ForwardDiagonal);
                e.Graphics.FillRectangle(brush, panelLeft.ClientRectangle);
            };

            // Logo image — centré, grande taille
            var logoImg = UITheme.GetLogo();
            if (logoImg != null)
            {
                var picLogo = new PictureBox
                {
                    Image = logoImg,
                    SizeMode = PictureBoxSizeMode.Zoom,
                    Size = new Size(320, 180),
                    Location = new Point(30, 120),
                    BackColor = Color.Transparent,
                };
                this.panelLeft.Controls.Add(picLogo);
            }

            this.lblBrand = new Label
            {
                Text = logoImg != null ? "" : "FULBANK",
                Font = new Font("Segoe UI", 36F, FontStyle.Bold),
                ForeColor = Color.White,
                BackColor = Color.Transparent,
                Location = new Point(50, logoImg != null ? 290 : 200),
                AutoSize = true,
                Visible = logoImg == null,
            };
            this.panelLeft.Controls.Add(lblBrand);

            this.lblTagline = new Label
            {
                Text = "Votre banque numérique\nintelligente et sécurisée",
                Font = new Font("Segoe UI", 12F),
                ForeColor = Color.FromArgb(60, 80, 120),
                BackColor = Color.Transparent,
                Location = new Point(50, logoImg != null ? 295 : 265),
                Size = new Size(280, 50),
            };
            this.panelLeft.Controls.Add(lblTagline);

            var lblDecor = new Label
            {
                Text = "━━━━━━━━━━━━",
                Font = new Font("Segoe UI", 10F),
                ForeColor = Color.FromArgb(80, 34, 67, 153),
                BackColor = Color.Transparent,
                Location = new Point(50, 360),
                AutoSize = true,
            };
            this.panelLeft.Controls.Add(lblDecor);

            this.lblVersion = new Label
            {
                Text = "v1.0 — © 2025 FULBANK",
                Font = UITheme.FontSmall,
                ForeColor = Color.FromArgb(100, 34, 67, 153),
                BackColor = Color.Transparent,
                Location = new Point(50, 520),
                AutoSize = true,
                Anchor = AnchorStyles.Bottom | AnchorStyles.Left,
            };
            this.panelLeft.Controls.Add(lblVersion);

            // ═══════════════════════════════════════════
            //  PANNEAU DROIT — Formulaire
            // ═══════════════════════════════════════════
            this.panelRight = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = UITheme.Background,
                Padding = new Padding(60, 0, 60, 0),
            };

            this.panelCard = new Panel
            {
                Location = new Point(60, 80),
                Size = new Size(380, 430),
                BackColor = UITheme.CardBackground,
                Padding = new Padding(40),
            };
            panelCard.Paint += (s, e) =>
            {
                using var pen = new Pen(UITheme.CardBorder, 1);
                e.Graphics.DrawRectangle(pen, 0, 0, panelCard.Width - 1, panelCard.Height - 1);
            };
            this.panelRight.Controls.Add(panelCard);

            this.lblWelcome = new Label
            {
                Text = "Connexion",
                Font = UITheme.FontTitle,
                ForeColor = UITheme.TextPrimary,
                Location = new Point(40, 30),
                AutoSize = true,
            };
            panelCard.Controls.Add(lblWelcome);

            this.lblSubWelcome = new Label
            {
                Text = "Accédez à votre espace bancaire",
                Font = UITheme.FontBody,
                ForeColor = UITheme.TextSecondary,
                Location = new Point(42, 72),
                AutoSize = true,
            };
            panelCard.Controls.Add(lblSubWelcome);

            this.lblEmail = new Label
            {
                Text = "ADRESSE EMAIL",
                Font = UITheme.FontLabel,
                ForeColor = UITheme.TextSecondary,
                Location = new Point(40, 115),
                AutoSize = true,
            };
            panelCard.Controls.Add(lblEmail);

            this.txtEmail = new TextBox
            {
                Font = UITheme.FontInput,
                Location = new Point(40, 137),
                Size = new Size(300, UITheme.InputHeight),
                BorderStyle = BorderStyle.FixedSingle,
                BackColor = UITheme.InputBackground,
            };
            panelCard.Controls.Add(txtEmail);

            this.lblMotDePasse = new Label
            {
                Text = "MOT DE PASSE",
                Font = UITheme.FontLabel,
                ForeColor = UITheme.TextSecondary,
                Location = new Point(40, 188),
                AutoSize = true,
            };
            panelCard.Controls.Add(lblMotDePasse);

            this.txtMotDePasse = new TextBox
            {
                Font = UITheme.FontInput,
                Location = new Point(40, 210),
                Size = new Size(300, UITheme.InputHeight),
                BorderStyle = BorderStyle.FixedSingle,
                BackColor = UITheme.InputBackground,
                PasswordChar = '●',
            };
            panelCard.Controls.Add(txtMotDePasse);

            this.chkShowPassword = new CheckBox
            {
                Text = "Afficher le mot de passe",
                Font = UITheme.FontSmall,
                ForeColor = UITheme.TextMuted,
                Location = new Point(40, 252),
                AutoSize = true,
                Cursor = Cursors.Hand,
            };
            chkShowPassword.CheckedChanged += chkShowPassword_CheckedChanged;
            panelCard.Controls.Add(chkShowPassword);

            this.btnConnexion = new Button
            {
                Text = "Se connecter",
                Location = new Point(40, 295),
            };
            UITheme.StylePrimaryButton(btnConnexion, 300, 46);
            btnConnexion.Font = UITheme.FontButtonLarge;
            btnConnexion.Click += btnConnexion_Click;
            panelCard.Controls.Add(btnConnexion);

            this.btnInscrire = new Button
            {
                Text = "Créer un compte",
                Location = new Point(40, 353),
            };
            UITheme.StyleSecondaryButton(btnInscrire, 300, 42);
            btnInscrire.Click += btnInscrire_Click;
            panelCard.Controls.Add(btnInscrire);

            // ═══════════════════════════════════════════
            //  FORMULAIRE
            // ═══════════════════════════════════════════
            this.ClientSize = new Size(880, 580);
            this.Controls.Add(this.panelRight);
            this.Controls.Add(this.panelLeft);
            this.FormBorderStyle = FormBorderStyle.Sizable;
            this.MinimumSize = new Size(760, 500);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "FULBANK — Connexion";
            this.BackColor = UITheme.Background;
            this.KeyPress += LoginForm_KeyPress;

            this.ResumeLayout(false);
        }
    }
}
