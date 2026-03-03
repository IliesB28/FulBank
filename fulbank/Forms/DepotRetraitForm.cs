using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using fulbank.Helpers;
using fulbank.Models;
using fulbank.Services;

namespace fulbank.Forms
{
    public partial class DepotRetraitForm : Form
    {
        private Utilisateur? _utilisateur;
        private TypeTransaction _typeOperation;
        private Label lblSoldeActuel;
        private ComboBox cmbCompte;
        private TextBox txtMontant;
        private Button btnValider, btnAnnuler;

        public DepotRetraitForm(TypeTransaction typeOperation)
        {
            _typeOperation = typeOperation;
            InitializeComponent();
            LoadData();
        }

        private void LoadData()
        {
            _utilisateur = AuthenticationService.GetUtilisateurConnecte();
            if (_utilisateur == null) { this.Close(); return; }

            var comptes = DataService.GetComptesUtilisateur(_utilisateur.Id);
            cmbCompte.DataSource = comptes;
            cmbCompte.DisplayMember = "IBAN";
            cmbCompte.ValueMember = "Id";
        }

        private void btnValider_Click(object? sender, EventArgs e)
        {
            if (cmbCompte.SelectedItem == null || !decimal.TryParse(txtMontant.Text, out decimal montant) || montant <= 0)
            {
                MessageBox.Show("Veuillez saisir un montant valide.", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var compte = (CompteBancaire)cmbCompte.SelectedItem;
            var (success, message) = _typeOperation == TypeTransaction.Depot
                ? BankingService.EffectuerDepot(compte.Id, montant)
                : BankingService.EffectuerRetrait(compte.Id, montant);

            MessageBox.Show(message, success ? "Succès" : "Erreur", MessageBoxButtons.OK, success ? MessageBoxIcon.Information : MessageBoxIcon.Error);
            if (success) { this.DialogResult = DialogResult.OK; this.Close(); }
        }

        private void btnAnnuler_Click(object? sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }

        private void cmbCompte_SelectedIndexChanged(object? sender, EventArgs e)
        {
            if (cmbCompte.SelectedItem is CompteBancaire compte)
                lblSoldeActuel.Text = $"Solde actuel : {compte.Solde:N2} €";
        }

        private void InitializeComponent()
        {
            this.SuspendLayout();

            bool isDepot = _typeOperation == TypeTransaction.Depot;
            string titre = isDepot ? "Dépôt" : "Retrait";
            string subtitle = isDepot ? "Ajouter des fonds à votre compte" : "Retirer des fonds de votre compte";

            UITheme.StyleDialogForm(this, titre, 480, 400);

            var header = UITheme.CreateDialogHeader(titre, subtitle);
            this.Controls.Add(header);

            var card = new Panel
            {
                Location = new Point(20, 95),
                Size = new Size(440, 280),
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

            int y = 20, x = 30, w = 380;

            var lblC = new Label { Text = "COMPTE", Font = UITheme.FontLabel, ForeColor = UITheme.TextSecondary, Location = new Point(x, y), AutoSize = true };
            card.Controls.Add(lblC);
            y += 20;

            this.cmbCompte = new ComboBox { Font = UITheme.FontInput, Location = new Point(x, y), Size = new Size(w, 30), DropDownStyle = ComboBoxStyle.DropDownList, Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right };
            cmbCompte.SelectedIndexChanged += cmbCompte_SelectedIndexChanged;
            card.Controls.Add(cmbCompte);
            y += 38;

            this.lblSoldeActuel = new Label { Text = "Solde actuel : —", Font = UITheme.FontBodyBold, ForeColor = UITheme.Accent, Location = new Point(x, y), AutoSize = true };
            card.Controls.Add(lblSoldeActuel);
            y += 35;

            var lblM = new Label { Text = "MONTANT (€)", Font = UITheme.FontLabel, ForeColor = UITheme.TextSecondary, Location = new Point(x, y), AutoSize = true };
            card.Controls.Add(lblM);
            y += 20;

            this.txtMontant = new TextBox { Font = UITheme.FontInput, Location = new Point(x, y), Size = new Size(w, UITheme.InputHeight), BorderStyle = BorderStyle.FixedSingle, Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right };
            card.Controls.Add(txtMontant);
            y += 55;

            this.btnValider = new Button { Text = isDepot ? "Déposer" : "Retirer", Location = new Point(x, y) };
            if (isDepot)
                UITheme.StyleSuccessButton(btnValider, 180, 44);
            else
                UITheme.StyleDangerButton(btnValider, 180, 44);
            btnValider.Font = UITheme.FontButtonLarge;
            btnValider.Click += btnValider_Click;
            card.Controls.Add(btnValider);

            this.btnAnnuler = new Button { Text = "Annuler", Location = new Point(x + 200, y) };
            UITheme.StyleSecondaryButton(btnAnnuler, 140, 44);
            btnAnnuler.Click += btnAnnuler_Click;
            card.Controls.Add(btnAnnuler);

            this.ResumeLayout(false);
        }
    }
}
