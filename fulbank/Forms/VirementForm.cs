using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using fulbank.Helpers;
using fulbank.Models;
using fulbank.Services;

namespace fulbank.Forms
{
    public partial class VirementForm : Form
    {
        private Utilisateur? _utilisateur;
        private Label lblSoldeActuel;
        private ComboBox cmbCompteSource;
        private TextBox txtIBANDestination, txtMontant, txtDescription;
        private Button btnValider, btnAnnuler;

        public VirementForm()
        {
            InitializeComponent();
            LoadData();
        }

        private void LoadData()
        {
            _utilisateur = AuthenticationService.GetUtilisateurConnecte();
            if (_utilisateur == null) { this.Close(); return; }

            var comptes = DataService.GetComptesUtilisateur(_utilisateur.Id);
            cmbCompteSource.DataSource = comptes;
            cmbCompteSource.DisplayMember = "IBAN";
            cmbCompteSource.ValueMember = "Id";
        }

        private void btnValider_Click(object? sender, EventArgs e)
        {
            if (cmbCompteSource.SelectedItem == null)
            {
                MessageBox.Show("Veuillez sélectionner un compte source.", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (string.IsNullOrWhiteSpace(txtIBANDestination.Text))
            {
                MessageBox.Show("Veuillez saisir l'IBAN de destination.", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (!decimal.TryParse(txtMontant.Text, out decimal montant) || montant <= 0)
            {
                MessageBox.Show("Veuillez saisir un montant valide.", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var compteSource = (CompteBancaire)cmbCompteSource.SelectedItem;
            decimal ancienSolde = compteSource.Solde;
            string description = CensureHelper.Censurer(txtDescription.Text.Trim());
            var (success, message) = BankingService.EffectuerVirement(
                compteSource.Id, txtIBANDestination.Text.Trim(), montant, description);

            if (success)
            {
                // Récupérer le nouveau solde depuis la base
                var compteMAJ = DataService.GetCompteById(compteSource.Id);
                decimal nouveauSolde = compteMAJ?.Solde ?? (ancienSolde - montant);

                string recap = $"✅ {message}\n\n"
                    + $"━━━━ Récapitulatif ━━━━\n"
                    + $"Montant envoyé : {montant:N2} €\n"
                    + $"Ancien solde : {ancienSolde:N2} €\n"
                    + $"Nouveau solde : {nouveauSolde:N2} €\n"
                    + $"Destinataire : {txtIBANDestination.Text.Trim()}";

                MessageBox.Show(recap, "Virement effectué", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            else
            {
                MessageBox.Show(message, "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnAnnuler_Click(object? sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }

        private void cmbCompteSource_SelectedIndexChanged(object? sender, EventArgs e)
        {
            if (cmbCompteSource.SelectedItem is CompteBancaire compte)
                lblSoldeActuel.Text = $"Solde disponible : {compte.Solde:N2} €";
        }

        private void InitializeComponent()
        {
            this.SuspendLayout();
            UITheme.StyleDialogForm(this, "Virement", 520, 520);

            // Header
            var header = UITheme.CreateDialogHeader("Virement bancaire", "Transférer des fonds vers un autre compte");
            this.Controls.Add(header);

            // Carte
            var card = new Panel
            {
                Location = new Point(20, 95),
                Size = new Size(480, 400),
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

            int y = 20;
            int x = 30;
            int w = 420;

            var lblCS = new Label { Text = "COMPTE SOURCE", Font = UITheme.FontLabel, ForeColor = UITheme.TextSecondary, Location = new Point(x, y), AutoSize = true };
            card.Controls.Add(lblCS);
            y += 20;

            this.cmbCompteSource = new ComboBox { Font = UITheme.FontInput, Location = new Point(x, y), Size = new Size(w, 30), DropDownStyle = ComboBoxStyle.DropDownList, Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right };
            cmbCompteSource.SelectedIndexChanged += cmbCompteSource_SelectedIndexChanged;
            card.Controls.Add(cmbCompteSource);
            y += 38;

            this.lblSoldeActuel = new Label { Text = "Solde disponible : —", Font = UITheme.FontBodyBold, ForeColor = UITheme.Accent, Location = new Point(x, y), AutoSize = true };
            card.Controls.Add(lblSoldeActuel);
            y += 35;

            var lblIBAN = new Label { Text = "IBAN DESTINATION", Font = UITheme.FontLabel, ForeColor = UITheme.TextSecondary, Location = new Point(x, y), AutoSize = true };
            card.Controls.Add(lblIBAN);
            y += 20;

            this.txtIBANDestination = new TextBox { Font = UITheme.FontInput, Location = new Point(x, y), Size = new Size(w, UITheme.InputHeight), BorderStyle = BorderStyle.FixedSingle, Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right };
            card.Controls.Add(txtIBANDestination);
            y += 48;

            var lblM = new Label { Text = "MONTANT (€)", Font = UITheme.FontLabel, ForeColor = UITheme.TextSecondary, Location = new Point(x, y), AutoSize = true };
            card.Controls.Add(lblM);
            var lblD = new Label { Text = "DESCRIPTION (OPTIONNEL)", Font = UITheme.FontLabel, ForeColor = UITheme.TextSecondary, Location = new Point(x + 215, y), AutoSize = true };
            card.Controls.Add(lblD);
            y += 20;

            this.txtMontant = new TextBox { Font = UITheme.FontInput, Location = new Point(x, y), Size = new Size(200, UITheme.InputHeight), BorderStyle = BorderStyle.FixedSingle };
            card.Controls.Add(txtMontant);

            this.txtDescription = new TextBox { Font = UITheme.FontInput, Location = new Point(x + 215, y), Size = new Size(205, UITheme.InputHeight), BorderStyle = BorderStyle.FixedSingle };
            card.Controls.Add(txtDescription);
            y += 60;

            this.btnValider = new Button { Text = "Envoyer", Location = new Point(x, y) };
            UITheme.StylePrimaryButton(btnValider, 200, 44);
            btnValider.Font = UITheme.FontButtonLarge;
            btnValider.Click += btnValider_Click;
            card.Controls.Add(btnValider);

            this.btnAnnuler = new Button { Text = "Annuler", Location = new Point(x + 220, y) };
            UITheme.StyleSecondaryButton(btnAnnuler, 160, 44);
            btnAnnuler.Click += btnAnnuler_Click;
            card.Controls.Add(btnAnnuler);

            this.ResumeLayout(false);
        }
    }
}
