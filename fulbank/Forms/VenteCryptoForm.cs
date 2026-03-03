using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using fulbank.Helpers;
using fulbank.Models;
using fulbank.Services;

namespace fulbank.Forms
{
    public partial class VenteCryptoForm : Form
    {
        private Utilisateur? _utilisateur;
        private PortefeuilleCrypto? _portefeuille;
        private Label lblSoldeCrypto, lblCoursActuel;
        private ComboBox cmbCrypto, cmbCompteDestination;
        private TextBox txtQuantite;
        private Button btnValider, btnAnnuler, btnMax;

        public VenteCryptoForm()
        {
            InitializeComponent();
            LoadData();
        }

        private void LoadData()
        {
            _utilisateur = AuthenticationService.GetUtilisateurConnecte();
            if (_utilisateur == null) { this.Close(); return; }

            var comptes = DataService.GetComptesUtilisateur(_utilisateur.Id);
            cmbCompteDestination.DataSource = comptes;
            cmbCompteDestination.DisplayMember = "IBAN";
            cmbCompteDestination.ValueMember = "Id";

            _portefeuille = DataService.GetPortefeuilleUtilisateur(_utilisateur.Id);
            cmbCrypto.Items.AddRange(new string[] { "BTC", "ETH", "USDT", "BNB" });
            cmbCrypto.SelectedIndex = 0;
        }

        private void btnValider_Click(object? sender, EventArgs e)
        {
            if (cmbCompteDestination.SelectedItem == null || cmbCrypto.SelectedItem == null ||
                !decimal.TryParse(txtQuantite.Text, out decimal quantite) || quantite <= 0)
            {
                MessageBox.Show("Veuillez remplir tous les champs correctement.", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var compte = (CompteBancaire)cmbCompteDestination.SelectedItem;
            var (success, message) = CryptoService.VendreCrypto(_utilisateur.Id, compte.Id, cmbCrypto.SelectedItem.ToString(), quantite);

            MessageBox.Show(message, success ? "Succès" : "Erreur", MessageBoxButtons.OK, success ? MessageBoxIcon.Information : MessageBoxIcon.Error);
            if (success) { this.DialogResult = DialogResult.OK; this.Close(); }
        }

        private void btnAnnuler_Click(object? sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }

        private void btnMax_Click(object? sender, EventArgs e)
        {
            if (cmbCrypto.SelectedItem != null && _portefeuille != null)
            {
                string crypto = cmbCrypto.SelectedItem.ToString();
                decimal solde = crypto switch
                {
                    "BTC" => _portefeuille.SoldeBTC,
                    "ETH" => _portefeuille.SoldeETH,
                    "USDT" => _portefeuille.SoldeUSDT,
                    "BNB" => _portefeuille.SoldeBNB,
                    _ => 0
                };
                txtQuantite.Text = solde.ToString("F8");
            }
        }

        private void cmbCrypto_SelectedIndexChanged(object? sender, EventArgs e)
        {
            if (cmbCrypto.SelectedItem != null && _portefeuille != null)
            {
                string crypto = cmbCrypto.SelectedItem.ToString();
                decimal solde = crypto switch
                {
                    "BTC" => _portefeuille.SoldeBTC,
                    "ETH" => _portefeuille.SoldeETH,
                    "USDT" => _portefeuille.SoldeUSDT,
                    "BNB" => _portefeuille.SoldeBNB,
                    _ => 0
                };
                lblSoldeCrypto.Text = $"Disponible : {solde:F8} {crypto}";
                var cours = DataService.GetCoursCrypto(crypto);
                if (cours != null)
                    lblCoursActuel.Text = $"Cours : {cours.Taux:N2} € / {crypto}";
                else
                    lblCoursActuel.Text = "Cours : indisponible";
            }
        }

        private void InitializeComponent()
        {
            this.SuspendLayout();
            UITheme.StyleDialogForm(this, "Vendre Crypto", 500, 520);

            var header = UITheme.CreateDialogHeader("Vendre Crypto", "Convertir vos cryptos en euros");
            this.Controls.Add(header);

            var card = new Panel
            {
                Location = new Point(20, 95),
                Size = new Size(460, 400),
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

            var lblCr = new Label { Text = "CRYPTOMONNAIE", Font = UITheme.FontLabel, ForeColor = UITheme.TextSecondary, Location = new Point(x, y), AutoSize = true };
            card.Controls.Add(lblCr);
            y += 20;

            this.cmbCrypto = new ComboBox { Font = UITheme.FontInput, Location = new Point(x, y), Size = new Size(w, 30), DropDownStyle = ComboBoxStyle.DropDownList, Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right };
            cmbCrypto.SelectedIndexChanged += cmbCrypto_SelectedIndexChanged;
            card.Controls.Add(cmbCrypto);
            y += 38;

            this.lblSoldeCrypto = new Label { Text = "Disponible : —", Font = UITheme.FontBodyBold, ForeColor = UITheme.Success, Location = new Point(x, y), AutoSize = true };
            card.Controls.Add(lblSoldeCrypto);
            y += 22;

            this.lblCoursActuel = new Label { Text = "Cours : —", Font = UITheme.FontBodyBold, ForeColor = UITheme.Warning, Location = new Point(x, y), AutoSize = true };
            card.Controls.Add(lblCoursActuel);
            y += 35;

            var lblQ = new Label { Text = "QUANTITÉ À VENDRE", Font = UITheme.FontLabel, ForeColor = UITheme.TextSecondary, Location = new Point(x, y), AutoSize = true };
            card.Controls.Add(lblQ);
            y += 20;

            this.txtQuantite = new TextBox { Font = UITheme.FontInput, Location = new Point(x, y), Size = new Size(w - 70, UITheme.InputHeight), BorderStyle = BorderStyle.FixedSingle, Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right };
            card.Controls.Add(txtQuantite);

            this.btnMax = new Button { Text = "MAX", Location = new Point(x + w - 62, y), Size = new Size(62, UITheme.InputHeight) };
            btnMax.FlatStyle = FlatStyle.Flat;
            btnMax.FlatAppearance.BorderSize = 0;
            btnMax.BackColor = UITheme.Accent;
            btnMax.ForeColor = Color.White;
            btnMax.Font = UITheme.FontButton;
            btnMax.Cursor = Cursors.Hand;
            btnMax.MouseEnter += (s, e) => btnMax.BackColor = UITheme.BtnPrimaryHover;
            btnMax.MouseLeave += (s, e) => btnMax.BackColor = UITheme.Accent;
            btnMax.Click += btnMax_Click;
            card.Controls.Add(btnMax);
            y += 48;

            var lblDest = new Label { Text = "COMPTE DE DESTINATION", Font = UITheme.FontLabel, ForeColor = UITheme.TextSecondary, Location = new Point(x, y), AutoSize = true };
            card.Controls.Add(lblDest);
            y += 20;

            this.cmbCompteDestination = new ComboBox { Font = UITheme.FontInput, Location = new Point(x, y), Size = new Size(w, 30), DropDownStyle = ComboBoxStyle.DropDownList, Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right };
            card.Controls.Add(cmbCompteDestination);
            y += 50;

            this.btnValider = new Button { Text = "Vendre", Location = new Point(x, y) };
            UITheme.StyleDangerButton(btnValider, 190, 44);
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
