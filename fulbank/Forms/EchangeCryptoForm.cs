using System;
using System.Drawing;
using System.Windows.Forms;
using fulbank.Helpers;
using fulbank.Models;
using fulbank.Services;

namespace fulbank.Forms
{
    public partial class EchangeCryptoForm : Form
    {
        private Utilisateur? _utilisateur;
        private PortefeuilleCrypto? _portefeuille;
        private Label lblSoldeCrypto;
        private ComboBox cmbCryptoSource, cmbCryptoDestination;
        private TextBox txtQuantite;
        private Button btnValider, btnAnnuler;

        public EchangeCryptoForm()
        {
            InitializeComponent();
            LoadData();
        }

        private void LoadData()
        {
            _utilisateur = AuthenticationService.GetUtilisateurConnecte();
            if (_utilisateur == null) { this.Close(); return; }

            _portefeuille = DataService.GetPortefeuilleUtilisateur(_utilisateur.Id);
            cmbCryptoSource.Items.AddRange(new string[] { "BTC", "ETH", "USDT", "BNB" });
            cmbCryptoDestination.Items.AddRange(new string[] { "BTC", "ETH", "USDT", "BNB" });
            cmbCryptoSource.SelectedIndex = 0;
            cmbCryptoDestination.SelectedIndex = 1;
        }

        private void btnValider_Click(object? sender, EventArgs e)
        {
            if (cmbCryptoSource.SelectedItem == null || cmbCryptoDestination.SelectedItem == null ||
                !decimal.TryParse(txtQuantite.Text, out decimal quantite) || quantite <= 0)
            {
                MessageBox.Show("Veuillez remplir tous les champs correctement.", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (cmbCryptoSource.SelectedItem.ToString() == cmbCryptoDestination.SelectedItem.ToString())
            {
                MessageBox.Show("Veuillez sélectionner des cryptomonnaies différentes.", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var (success, message) = CryptoService.EchangerCrypto(
                _utilisateur.Id,
                cmbCryptoSource.SelectedItem.ToString(),
                cmbCryptoDestination.SelectedItem.ToString(),
                quantite);

            MessageBox.Show(message, success ? "Succès" : "Erreur", MessageBoxButtons.OK, success ? MessageBoxIcon.Information : MessageBoxIcon.Error);
            if (success) { this.DialogResult = DialogResult.OK; this.Close(); }
        }

        private void btnAnnuler_Click(object? sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }

        private void cmbCryptoSource_SelectedIndexChanged(object? sender, EventArgs e)
        {
            UpdateSoldeDisplay();
        }

        private void UpdateSoldeDisplay()
        {
            if (cmbCryptoSource.SelectedItem != null && _portefeuille != null)
            {
                string crypto = cmbCryptoSource.SelectedItem.ToString();
                decimal solde = crypto switch
                {
                    "BTC" => _portefeuille.SoldeBTC,
                    "ETH" => _portefeuille.SoldeETH,
                    "USDT" => _portefeuille.SoldeUSDT,
                    "BNB" => _portefeuille.SoldeBNB,
                    _ => 0
                };
                lblSoldeCrypto.Text = $"Disponible : {solde:F8} {crypto}";
            }
        }

        private void InitializeComponent()
        {
            this.SuspendLayout();
            UITheme.StyleDialogForm(this, "Échanger Crypto", 500, 470);

            var header = UITheme.CreateDialogHeader("Échanger Crypto", "Convertir entre cryptomonnaies");
            this.Controls.Add(header);

            var card = new Panel
            {
                Location = new Point(20, 95),
                Size = new Size(460, 350),
                BackColor = UITheme.CardBackground,
                Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right,
            };
            card.Paint += (s, e) => {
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
            this.Controls.Add(card);

            int y = 20, x = 30, w = 400;

            var lblSrc = new Label { Text = "CRYPTO SOURCE", Font = UITheme.FontLabel, ForeColor = UITheme.TextSecondary, Location = new Point(x, y), AutoSize = true };
            card.Controls.Add(lblSrc);
            y += 20;

            this.cmbCryptoSource = new ComboBox { Font = UITheme.FontInput, Location = new Point(x, y), Size = new Size(w, 30), DropDownStyle = ComboBoxStyle.DropDownList, Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right };
            cmbCryptoSource.SelectedIndexChanged += cmbCryptoSource_SelectedIndexChanged;
            card.Controls.Add(cmbCryptoSource);
            y += 38;

            this.lblSoldeCrypto = new Label { Text = "Disponible : —", Font = UITheme.FontBodyBold, ForeColor = UITheme.Success, Location = new Point(x, y), AutoSize = true };
            card.Controls.Add(lblSoldeCrypto);
            y += 35;

            var lblQ = new Label { Text = "QUANTITÉ À ÉCHANGER", Font = UITheme.FontLabel, ForeColor = UITheme.TextSecondary, Location = new Point(x, y), AutoSize = true };
            card.Controls.Add(lblQ);
            y += 20;

            this.txtQuantite = new TextBox { Font = UITheme.FontInput, Location = new Point(x, y), Size = new Size(w, UITheme.InputHeight), BorderStyle = BorderStyle.FixedSingle, Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right };
            card.Controls.Add(txtQuantite);
            y += 48;

            // Flèche visuelle
            var lblArrow = new Label
            {
                Text = "⟶  Convertir en",
                Font = UITheme.FontBodyBold,
                ForeColor = UITheme.Accent,
                Location = new Point(x, y),
                AutoSize = true,
            };
            card.Controls.Add(lblArrow);
            y += 28;

            var lblDest = new Label { Text = "CRYPTO DESTINATION", Font = UITheme.FontLabel, ForeColor = UITheme.TextSecondary, Location = new Point(x, y), AutoSize = true };
            card.Controls.Add(lblDest);
            y += 20;

            this.cmbCryptoDestination = new ComboBox { Font = UITheme.FontInput, Location = new Point(x, y), Size = new Size(w, 30), DropDownStyle = ComboBoxStyle.DropDownList, Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right };
            card.Controls.Add(cmbCryptoDestination);
            y += 48;

            this.btnValider = new Button { Text = "Échanger", Location = new Point(x, y) };
            UITheme.StylePrimaryButton(btnValider, 190, 44);
            btnValider.Font = UITheme.FontButtonLarge;
            btnValider.Click += btnValider_Click;
            card.Controls.Add(btnValider);

            this.btnAnnuler = new Button { Text = "Annuler", Location = new Point(x + 210, y) };
            UITheme.StyleSecondaryButton(btnAnnuler, 150, 44);
            btnAnnuler.Click += btnAnnuler_Click;
            card.Controls.Add(btnAnnuler);

            this.ResumeLayout(false);
        }
    }
}
