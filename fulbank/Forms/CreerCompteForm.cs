using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using fulbank.Helpers;
using fulbank.Models;
using fulbank.Services;

namespace fulbank.Forms
{
    public partial class CreerCompteForm : Form
    {
        private Utilisateur? _utilisateur;
        private ComboBox cmbTypeCompte;
        private Label lblInfo;
        private Button btnCreer, btnAnnuler;

        public CreerCompteForm()
        {
            InitializeComponent();
            LoadData();
        }

        private void LoadData()
        {
            _utilisateur = AuthenticationService.GetUtilisateurConnecte();
            if (_utilisateur == null) { this.Close(); return; }
        }

        private void cmbTypeCompte_SelectedIndexChanged(object? sender, EventArgs e)
        {
            string info = cmbTypeCompte.SelectedIndex switch
            {
                0 => "Compte pour les opérations quotidiennes.\nPas de plafond de dépôt.",
                1 => "Compte épargne rémunéré.\nTaux : 0.5% / an.",
                2 => "Livret réglementé.\nPlafond : 22 950 €. Taux : 3%.",
                3 => "Réservé aux 12-25 ans.\nPlafond : 1 600 €. Taux : 4%.",
                4 => "Plan Épargne Logement.\nDurée min. 4 ans. Taux : 2%.",
                5 => "Compte professionnel.\nSans plafond.",
                _ => ""
            };
            lblInfo.Text = info;
        }

        private void btnCreer_Click(object? sender, EventArgs e)
        {
            if (_utilisateur == null || cmbTypeCompte.SelectedIndex < 0)
            {
                MessageBox.Show("Veuillez sélectionner un type de compte.", "Erreur",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            TypeCompte type = cmbTypeCompte.SelectedIndex switch
            {
                0 => TypeCompte.Courant,
                1 => TypeCompte.Epargne,
                2 => TypeCompte.LivretA,
                3 => TypeCompte.LivretJeune,
                4 => TypeCompte.PEL,
                5 => TypeCompte.Entreprise,
                _ => TypeCompte.Courant
            };

            var compte = new CompteBancaire
            {
                IBAN = DataService.GenererIBAN(),
                Type = type,
                Solde = 0,
                Devise = "EUR",
                DateOuverture = DateTime.Now,
                EstActif = true,
                UtilisateurId = _utilisateur.Id
            };

            if (DataService.AjouterCompte(compte))
            {
                MessageBox.Show(
                    $"Compte {compte.TypeLibelle} créé avec succès !\n\nIBAN : {compte.IBAN}",
                    "Compte créé", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            else
            {
                MessageBox.Show("Erreur lors de la création du compte.", "Erreur",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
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
            UITheme.StyleDialogForm(this, "Nouveau Compte", 500, 420);

            var header = UITheme.CreateDialogHeader("Ouvrir un compte", "Choisissez le type de compte à créer");
            this.Controls.Add(header);

            var card = new Panel
            {
                Location = new Point(20, 95),
                Size = new Size(460, 300),
                BackColor = UITheme.CardBackground,
                Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right,
            };
            card.Paint += (s, e) => {
                var g = e.Graphics;
                using var shadowPen = new Pen(Color.FromArgb(12, 0, 0, 0), 1);
                g.DrawRectangle(shadowPen, 1, 1, card.Width - 2, card.Height - 2);
                using var pen = new Pen(UITheme.CardBorder, 1);
                g.DrawRectangle(pen, 0, 0, card.Width - 1, card.Height - 1);
                using var accentBrush = new LinearGradientBrush(
                    new Rectangle(0, 0, card.Width, 3), UITheme.Primary, UITheme.Accent,
                    LinearGradientMode.Horizontal);
                g.FillRectangle(accentBrush, 0, 0, card.Width, 3);
            };
            this.Controls.Add(card);

            int y = 20, x = 30, w = 400;

            var lblType = new Label { Text = "TYPE DE COMPTE", Font = UITheme.FontLabel, ForeColor = UITheme.TextSecondary, Location = new Point(x, y), AutoSize = true };
            card.Controls.Add(lblType);
            y += 20;

            this.cmbTypeCompte = new ComboBox
            {
                Font = UITheme.FontInput,
                Location = new Point(x, y),
                Size = new Size(w, 30),
                DropDownStyle = ComboBoxStyle.DropDownList,
                Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right
            };
            cmbTypeCompte.Items.AddRange(new string[] {
                "Compte Courant",
                "Compte Épargne",
                "Livret A",
                "Livret Jeune",
                "PEL (Plan Épargne Logement)",
                "Compte Entreprise"
            });
            cmbTypeCompte.SelectedIndexChanged += cmbTypeCompte_SelectedIndexChanged;
            card.Controls.Add(cmbTypeCompte);
            y += 45;

            this.lblInfo = new Label
            {
                Text = "Sélectionnez un type de compte pour voir les détails.",
                Font = UITheme.FontBody,
                ForeColor = UITheme.TextSecondary,
                Location = new Point(x, y),
                Size = new Size(w, 60),
            };
            card.Controls.Add(lblInfo);
            y += 75;

            this.btnCreer = new Button { Text = "Créer le compte", Location = new Point(x, y) };
            UITheme.StyleSuccessButton(btnCreer, 200, 44);
            btnCreer.Font = UITheme.FontButtonLarge;
            btnCreer.Click += btnCreer_Click;
            card.Controls.Add(btnCreer);

            this.btnAnnuler = new Button { Text = "Annuler", Location = new Point(x + 220, y) };
            UITheme.StyleSecondaryButton(btnAnnuler, 150, 44);
            btnAnnuler.Click += btnAnnuler_Click;
            card.Controls.Add(btnAnnuler);

            this.ResumeLayout(false);
        }
    }
}
