using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using fulbank.Helpers;
using fulbank.Services;

namespace fulbank.Forms
{
    public partial class InscriptionForm : Form
    {
        private Panel panelHeader;
        private Panel panelContent;
        private Label lblNomLabel, lblPrenomLabel, lblEmailLabel, lblTelLabel, lblMdpLabel, lblConfirmLabel;
        private TextBox txtNom, txtPrenom, txtEmail, txtTelephone, txtMotDePasse, txtConfirmMotDePasse;
        private Button btnInscrire, btnAnnuler;

        public InscriptionForm()
        {
            InitializeComponent();
        }

        private void btnInscrire_Click(object? sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtNom.Text))
            {
                MessageBox.Show("Veuillez saisir votre nom.", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtNom.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(txtPrenom.Text))
            {
                MessageBox.Show("Veuillez saisir votre prénom.", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtPrenom.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(txtEmail.Text) || !txtEmail.Text.Contains("@"))
            {
                MessageBox.Show("Veuillez saisir une adresse email valide.", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtEmail.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(txtTelephone.Text))
            {
                MessageBox.Show("Veuillez saisir votre numéro de téléphone.", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtTelephone.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(txtMotDePasse.Text) || txtMotDePasse.Text.Length < 6)
            {
                MessageBox.Show("Le mot de passe doit contenir au moins 6 caractères.", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtMotDePasse.Focus();
                return;
            }

            if (txtMotDePasse.Text != txtConfirmMotDePasse.Text)
            {
                MessageBox.Show("Les mots de passe ne correspondent pas.", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtConfirmMotDePasse.Focus();
                return;
            }

            var authService = new AuthenticationService();
            var (success, message) = authService.Inscription(
                txtNom.Text.Trim(),
                txtPrenom.Text.Trim(),
                txtEmail.Text.Trim(),
                txtTelephone.Text.Trim(),
                txtMotDePasse.Text
            );

            if (success)
            {
                MessageBox.Show("Votre compte a été créé avec succès !\nVous pouvez maintenant vous connecter.",
                    "Inscription réussie", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            else
            {
                MessageBox.Show(message, "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtEmail.Focus();
            }
        }

        private void btnAnnuler_Click(object? sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }

        private void InitializeComponent()
        {
            this.SuspendLayout();

            UITheme.StyleDialogForm(this, "Inscription", 560, 640);

            // Header
            this.panelHeader = UITheme.CreateDialogHeader("Créer votre compte", "Rejoignez FULBANK en quelques secondes");
            this.Controls.Add(panelHeader);

            // Zone de contenu
            this.panelContent = new Panel
            {
                Location = new Point(0, 80),
                Size = new Size(560, 560),
                BackColor = UITheme.Background,
                Padding = new Padding(30),
                AutoScroll = true,
                Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right | AnchorStyles.Bottom,
            };
            this.Controls.Add(panelContent);

            // Carte blanche
            var card = new Panel
            {
                Location = new Point(30, 20),
                Size = new Size(500, 500),
                BackColor = UITheme.CardBackground,
                Padding = new Padding(30),
                Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right | AnchorStyles.Bottom,
            };
            card.Paint += (s, e) =>
            {
                var g = e.Graphics;
                using var shadowPen = new Pen(Color.FromArgb(12, 0, 0, 0), 1);
                g.DrawRectangle(shadowPen, 1, 1, card.Width - 2, card.Height - 2);
                using var pen = new Pen(UITheme.CardBorder, 1);
                g.DrawRectangle(pen, 0, 0, card.Width - 1, card.Height - 1);
                using var accentBrush = new System.Drawing.Drawing2D.LinearGradientBrush(
                    new Rectangle(0, 0, card.Width, 3), UITheme.Primary, UITheme.Accent,
                    System.Drawing.Drawing2D.LinearGradientMode.Horizontal);
                g.FillRectangle(accentBrush, 0, 0, card.Width, 3);
            };
            panelContent.Controls.Add(card);

            int y = 20;
            int inputWidth = 200;
            int leftCol = 25;
            int rightCol = 250;

            // Nom + Prénom côte à côte
            this.lblNomLabel = new Label { Text = "NOM", Font = UITheme.FontLabel, ForeColor = UITheme.TextSecondary, Location = new Point(leftCol, y), AutoSize = true };
            card.Controls.Add(lblNomLabel);

            this.lblPrenomLabel = new Label { Text = "PRÉNOM", Font = UITheme.FontLabel, ForeColor = UITheme.TextSecondary, Location = new Point(rightCol, y), AutoSize = true };
            card.Controls.Add(lblPrenomLabel);

            y += 20;
            this.txtNom = new TextBox { Font = UITheme.FontInput, Location = new Point(leftCol, y), Size = new Size(inputWidth, UITheme.InputHeight), BorderStyle = BorderStyle.FixedSingle };
            card.Controls.Add(txtNom);

            this.txtPrenom = new TextBox { Font = UITheme.FontInput, Location = new Point(rightCol, y), Size = new Size(inputWidth, UITheme.InputHeight), BorderStyle = BorderStyle.FixedSingle };
            card.Controls.Add(txtPrenom);

            y += 55;
            this.lblEmailLabel = new Label { Text = "ADRESSE EMAIL", Font = UITheme.FontLabel, ForeColor = UITheme.TextSecondary, Location = new Point(leftCol, y), AutoSize = true };
            card.Controls.Add(lblEmailLabel);

            y += 20;
            this.txtEmail = new TextBox { Font = UITheme.FontInput, Location = new Point(leftCol, y), Size = new Size(425, UITheme.InputHeight), BorderStyle = BorderStyle.FixedSingle, Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right };
            card.Controls.Add(txtEmail);

            y += 55;
            this.lblTelLabel = new Label { Text = "TÉLÉPHONE", Font = UITheme.FontLabel, ForeColor = UITheme.TextSecondary, Location = new Point(leftCol, y), AutoSize = true };
            card.Controls.Add(lblTelLabel);

            y += 20;
            this.txtTelephone = new TextBox { Font = UITheme.FontInput, Location = new Point(leftCol, y), Size = new Size(425, UITheme.InputHeight), BorderStyle = BorderStyle.FixedSingle, Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right };
            card.Controls.Add(txtTelephone);

            y += 55;
            this.lblMdpLabel = new Label { Text = "MOT DE PASSE", Font = UITheme.FontLabel, ForeColor = UITheme.TextSecondary, Location = new Point(leftCol, y), AutoSize = true };
            card.Controls.Add(lblMdpLabel);

            this.lblConfirmLabel = new Label { Text = "CONFIRMER", Font = UITheme.FontLabel, ForeColor = UITheme.TextSecondary, Location = new Point(rightCol, y), AutoSize = true };
            card.Controls.Add(lblConfirmLabel);

            y += 20;
            this.txtMotDePasse = new TextBox { Font = UITheme.FontInput, Location = new Point(leftCol, y), Size = new Size(inputWidth, UITheme.InputHeight), BorderStyle = BorderStyle.FixedSingle, PasswordChar = '●' };
            card.Controls.Add(txtMotDePasse);

            this.txtConfirmMotDePasse = new TextBox { Font = UITheme.FontInput, Location = new Point(rightCol, y), Size = new Size(inputWidth, UITheme.InputHeight), BorderStyle = BorderStyle.FixedSingle, PasswordChar = '●' };
            card.Controls.Add(txtConfirmMotDePasse);

            y += 60;
            // Boutons
            this.btnInscrire = new Button { Text = "S'inscrire", Location = new Point(leftCol, y), Anchor = AnchorStyles.Bottom | AnchorStyles.Left };
            UITheme.StyleSuccessButton(btnInscrire, 200, 44);
            btnInscrire.Font = UITheme.FontButtonLarge;
            btnInscrire.Click += btnInscrire_Click;
            card.Controls.Add(btnInscrire);

            this.btnAnnuler = new Button { Text = "Annuler", Location = new Point(rightCol + 30, y), Anchor = AnchorStyles.Bottom | AnchorStyles.Left };
            UITheme.StyleSecondaryButton(btnAnnuler, 160, 44);
            btnAnnuler.Click += btnAnnuler_Click;
            card.Controls.Add(btnAnnuler);

            this.ResumeLayout(false);
        }
    }
}
