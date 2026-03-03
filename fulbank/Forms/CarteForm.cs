using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Text;
using System.Windows.Forms;
using fulbank.Helpers;
using fulbank.Models;
using fulbank.Services;

namespace fulbank.Forms
{
    public partial class CarteForm : Form
    {
        private Utilisateur? _utilisateur;
        private Panel panelCarteVisuel;
        private ComboBox cmbCompte, cmbTypeCarte;
        private Button btnGenerer, btnSupprimer, btnFermer, btnFlouterAfficher;
        private ListView listViewCartes;
        private CarteBancaire? _carteSelectionnee;
        private bool _infosVisibles = false;

        // Dimensions carte bancaire réelle : 85.6 × 53.98 mm → ratio ≈ 1.586
        private const int CARTE_W = 480;
        private const int CARTE_H = 303;

        public CarteForm()
        {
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

            RefreshCartes();
        }

        private void RefreshCartes()
        {
            if (_utilisateur == null) return;
            listViewCartes.Items.Clear();

            var cartes = DataService.GetCartesUtilisateur(_utilisateur.Id);
            int idx = 0;
            foreach (var carte in cartes)
            {
                var item = new ListViewItem(carte.TypeLibelle);
                item.SubItems.Add(carte.NumeroMasque);
                item.SubItems.Add(carte.ExpirationFormatee);

                // Trouver le compte associé
                var compte = DataService.GetCompteById(carte.CompteId);
                item.SubItems.Add(compte != null ? compte.IBAN : "—");

                item.Tag = carte;
                if (idx % 2 == 1)
                    item.BackColor = Color.FromArgb(248, 249, 252);
                listViewCartes.Items.Add(item);
                idx++;
            }

            // Sélectionner la première carte si possible
            if (listViewCartes.Items.Count > 0)
                listViewCartes.Items[0].Selected = true;

            UpdateCarteVisuel();
            btnSupprimer.Enabled = listViewCartes.Items.Count > 0;
        }

        private void UpdateCarteVisuel()
        {
            if (listViewCartes.SelectedItems.Count > 0)
            {
                _carteSelectionnee = (CarteBancaire)listViewCartes.SelectedItems[0].Tag;
                _infosVisibles = false;
                btnFlouterAfficher.Text = "👁  Afficher les infos";
                panelCarteVisuel.Visible = true;
            }
            else
            {
                _carteSelectionnee = null;
                panelCarteVisuel.Visible = false;
            }
            panelCarteVisuel.Invalidate();
        }

        private void listViewCartes_SelectedIndexChanged(object? sender, EventArgs e)
        {
            UpdateCarteVisuel();
            btnSupprimer.Enabled = listViewCartes.SelectedItems.Count > 0;
        }

        private void btnFlouterAfficher_Click(object? sender, EventArgs e)
        {
            _infosVisibles = !_infosVisibles;
            btnFlouterAfficher.Text = _infosVisibles ? "🔒  Masquer les infos" : "👁  Afficher les infos";
            panelCarteVisuel.Invalidate();
        }

        private void btnGenerer_Click(object? sender, EventArgs e)
        {
            if (_utilisateur == null || cmbCompte.SelectedItem == null || cmbTypeCarte.SelectedIndex < 0)
            {
                MessageBox.Show("Veuillez sélectionner un compte et un type de carte.", "Erreur",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var compte = (CompteBancaire)cmbCompte.SelectedItem;
            TypeCarte typeCarte = (TypeCarte)cmbTypeCarte.SelectedIndex;

            var carte = new CarteBancaire
            {
                Numero = DataService.GenererNumeroCarte(),
                TitulaireNom = $"{_utilisateur.Prenom.ToUpper()} {_utilisateur.Nom.ToUpper()}",
                DateExpiration = new DateTime(DateTime.Now.Year + 4, DateTime.Now.Month, 1).AddMonths(1).AddDays(-1),
                CVV = DataService.GenererCVV(),
                Type = typeCarte,
                EstActive = true,
                DateCreation = DateTime.Now,
                CompteId = compte.Id,
                UtilisateurId = _utilisateur.Id
            };

            if (DataService.AjouterCarte(carte))
            {
                MessageBox.Show(
                    $"Carte {carte.TypeLibelle} générée avec succès !\n\n" +
                    $"Numéro : {carte.NumeroFormate}\n" +
                    $"Expiration : {carte.ExpirationFormatee}\n" +
                    $"CVV : {carte.CVV}",
                    "Carte générée", MessageBoxButtons.OK, MessageBoxIcon.Information);
                RefreshCartes();
            }
            else
            {
                MessageBox.Show("Erreur lors de la génération de la carte.", "Erreur",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnSupprimer_Click(object? sender, EventArgs e)
        {
            if (_carteSelectionnee == null) return;

            var result = MessageBox.Show(
                $"Voulez-vous vraiment supprimer la carte {_carteSelectionnee.NumeroMasque} ?\n\nCette action est irréversible.",
                "Supprimer la carte",
                MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

            if (result == DialogResult.Yes)
            {
                if (DataService.SupprimerCarte(_carteSelectionnee.Id))
                {
                    MessageBox.Show("Carte supprimée.", "Succès", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    RefreshCartes();
                }
                else
                {
                    MessageBox.Show("Erreur lors de la suppression.", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnFermer_Click(object? sender, EventArgs e)
        {
            this.Close();
        }

        private void InitializeComponent()
        {
            this.SuspendLayout();
            UITheme.StyleDialogForm(this, "Mes Cartes", 820, 710);

            var header = UITheme.CreateDialogHeader("Cartes Bancaires", "Générer, afficher et gérer vos cartes");
            this.Controls.Add(header);

            // ═══ Conteneur centré pour la carte ═══
            var panelCarteContainer = new Panel
            {
                Location = new Point(0, 85),
                Size = new Size(820, CARTE_H + 55),
                BackColor = Color.Transparent,
                Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right,
            };
            this.Controls.Add(panelCarteContainer);

            // ═══ Visuel carte bancaire (ratio réel 85.6 × 54 mm) ═══
            this.panelCarteVisuel = new Panel
            {
                Size = new Size(CARTE_W, CARTE_H),
                BackColor = Color.Transparent,
                Visible = false,
            };
            panelCarteVisuel.Location = new Point((panelCarteContainer.Width - CARTE_W) / 2, 5);
            panelCarteVisuel.Paint += PanelCarteVisuel_Paint;
            panelCarteContainer.Controls.Add(panelCarteVisuel);

            // Bouton flouter/afficher sous la carte
            this.btnFlouterAfficher = new Button
            {
                Text = "👁  Afficher les infos",
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(55, 65, 81),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                Size = new Size(200, 36),
                Cursor = Cursors.Hand,
            };
            btnFlouterAfficher.Location = new Point((panelCarteContainer.Width - btnFlouterAfficher.Width) / 2, CARTE_H + 14);
            btnFlouterAfficher.FlatAppearance.BorderSize = 0;
            btnFlouterAfficher.FlatAppearance.MouseOverBackColor = Color.FromArgb(75, 85, 99);
            btnFlouterAfficher.Click += btnFlouterAfficher_Click;
            panelCarteContainer.Controls.Add(btnFlouterAfficher);

            // ═══ Liste des cartes ═══
            int listeY = panelCarteContainer.Bottom + 5;
            var cardListe = new Panel
            {
                Location = new Point(20, listeY),
                Size = new Size(775, 170),
                BackColor = UITheme.CardBackground,
                Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right,
            };
            cardListe.Paint += (s, e) => {
                var g = e.Graphics;
                using var shadowPen = new Pen(Color.FromArgb(12, 0, 0, 0), 1);
                g.DrawRectangle(shadowPen, 1, 1, cardListe.Width - 2, cardListe.Height - 2);
                using var pen = new Pen(UITheme.CardBorder, 1);
                g.DrawRectangle(pen, 0, 0, cardListe.Width - 1, cardListe.Height - 1);
                using var accentBrush = new LinearGradientBrush(
                    new Rectangle(0, 0, cardListe.Width, 3), UITheme.Primary, UITheme.Accent,
                    LinearGradientMode.Horizontal);
                g.FillRectangle(accentBrush, 0, 0, cardListe.Width, 3);
            };
            this.Controls.Add(cardListe);

            this.listViewCartes = new ListView();
            UITheme.StyleListView(listViewCartes);
            listViewCartes.Location = new Point(10, 10);
            listViewCartes.Size = new Size(755, 150);
            listViewCartes.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right | AnchorStyles.Bottom;
            listViewCartes.Columns.Add("Type", 150);
            listViewCartes.Columns.Add("Numéro", 200);
            listViewCartes.Columns.Add("Expiration", 110);
            listViewCartes.Columns.Add("Compte (IBAN)", 285);
            listViewCartes.SelectedIndexChanged += listViewCartes_SelectedIndexChanged;
            cardListe.Controls.Add(listViewCartes);

            // ═══ Génération nouvelle carte ═══
            int genY = listeY + 180;
            var cardGenerer = new Panel
            {
                Location = new Point(20, genY),
                Size = new Size(775, 60),
                BackColor = UITheme.CardBackground,
                Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right,
            };
            cardGenerer.Paint += (s, e) => {
                var g = e.Graphics;
                using var pen = new Pen(UITheme.CardBorder, 1);
                g.DrawRectangle(pen, 0, 0, cardGenerer.Width - 1, cardGenerer.Height - 1);
            };
            this.Controls.Add(cardGenerer);

            var lblCompte = new Label { Text = "COMPTE", Font = UITheme.FontLabel, ForeColor = UITheme.TextSecondary, Location = new Point(10, 4), AutoSize = true };
            cardGenerer.Controls.Add(lblCompte);

            this.cmbCompte = new ComboBox { Font = UITheme.FontInput, Location = new Point(10, 22), Size = new Size(240, 30), DropDownStyle = ComboBoxStyle.DropDownList };
            cardGenerer.Controls.Add(cmbCompte);

            var lblTypeCarte = new Label { Text = "TYPE DE CARTE", Font = UITheme.FontLabel, ForeColor = UITheme.TextSecondary, Location = new Point(260, 4), AutoSize = true };
            cardGenerer.Controls.Add(lblTypeCarte);

            this.cmbTypeCarte = new ComboBox { Font = UITheme.FontInput, Location = new Point(260, 22), Size = new Size(190, 30), DropDownStyle = ComboBoxStyle.DropDownList };
            cmbTypeCarte.Items.AddRange(new string[] { "Visa", "Mastercard", "Visa Premium", "Mastercard Gold" });
            cmbTypeCarte.SelectedIndex = 0;
            cardGenerer.Controls.Add(cmbTypeCarte);

            this.btnGenerer = new Button { Text = "＋ Générer", Location = new Point(465, 18) };
            UITheme.StyleSuccessButton(btnGenerer, 140, 36);
            btnGenerer.Click += btnGenerer_Click;
            cardGenerer.Controls.Add(btnGenerer);

            this.btnSupprimer = new Button { Text = "Supprimer", Location = new Point(615, 18) };
            UITheme.StyleDangerButton(btnSupprimer, 140, 36);
            btnSupprimer.Click += btnSupprimer_Click;
            btnSupprimer.Enabled = false;
            cardGenerer.Controls.Add(btnSupprimer);

            // ═══ Bouton Fermer ═══
            int fermerY = genY + 72;
            this.btnFermer = new Button { Text = "Fermer", Location = new Point(20, fermerY), Anchor = AnchorStyles.Bottom | AnchorStyles.Left };
            UITheme.StyleSecondaryButton(btnFermer, 120, 40);
            btnFermer.Click += btnFermer_Click;
            this.Controls.Add(btnFermer);

            this.ResumeLayout(false);
        }

        // ═══════════════════════════════════════════
        //  DESSIN DE LA CARTE BANCAIRE
        // ═══════════════════════════════════════════
        private void PanelCarteVisuel_Paint(object? sender, PaintEventArgs e)
        {
            if (_carteSelectionnee == null) return;

            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = TextRenderingHint.AntiAliasGridFit;

            var rect = new Rectangle(0, 0, CARTE_W - 1, CARTE_H - 1);

            // ── Couleurs selon le type ──
            Color c1, c2;
            switch (_carteSelectionnee.Type)
            {
                case TypeCarte.Visa:
                    c1 = Color.FromArgb(15, 32, 75);
                    c2 = Color.FromArgb(25, 55, 109);
                    break;
                case TypeCarte.Mastercard:
                    c1 = Color.FromArgb(22, 22, 28);
                    c2 = Color.FromArgb(38, 38, 48);
                    break;
                case TypeCarte.VisaPremium:
                    c1 = Color.FromArgb(15, 10, 55);
                    c2 = Color.FromArgb(45, 25, 100);
                    break;
                case TypeCarte.MastercardGold:
                    c1 = Color.FromArgb(50, 35, 5);
                    c2 = Color.FromArgb(120, 85, 15);
                    break;
                default:
                    c1 = Color.FromArgb(20, 30, 60);
                    c2 = Color.FromArgb(40, 50, 90);
                    break;
            }

            // ── Fond arrondi avec dégradé ──
            using var cardPath = CreateRoundedRect(rect, 18);
            using var bgBrush = new LinearGradientBrush(rect, c1, c2, 135f);
            g.FillPath(bgBrush, cardPath);

            // Motif décoratif : cercles translucides
            using var circleBrush = new SolidBrush(Color.FromArgb(12, 255, 255, 255));
            g.FillEllipse(circleBrush, CARTE_W - 200, -60, 260, 260);
            g.FillEllipse(circleBrush, CARTE_W - 140, -30, 200, 200);

            // Ligne subtile en diagonale
            using var linePen = new Pen(Color.FromArgb(15, 255, 255, 255), 1);
            g.DrawLine(linePen, 0, CARTE_H * 0.65f, CARTE_W, CARTE_H * 0.25f);

            // ── Bordure ──
            using var borderPen = new Pen(Color.FromArgb(50, 255, 255, 255), 1);
            g.DrawPath(borderPen, cardPath);

            // ── Ombre intérieure en bas ──
            using var shadowBrush = new LinearGradientBrush(
                new Rectangle(0, CARTE_H - 80, CARTE_W, 80),
                Color.FromArgb(0, 0, 0, 0), Color.FromArgb(40, 0, 0, 0),
                LinearGradientMode.Vertical);
            g.FillRectangle(shadowBrush, 0, CARTE_H - 80, CARTE_W, 80);

            // ── Logo FULBANK (haut-droite) ──
            using var bankFont = new Font("Segoe UI", 13F, FontStyle.Bold);
            var bankSize = g.MeasureString("FULBANK", bankFont);
            using var bankBrush = new SolidBrush(Color.FromArgb(200, 255, 255, 255));
            g.DrawString("FULBANK", bankFont, bankBrush, CARTE_W - bankSize.Width - 28, 20);

            // Petit texte sous le logo
            using var subFont = new Font("Segoe UI", 7F, FontStyle.Regular);
            using var subBrush = new SolidBrush(Color.FromArgb(120, 255, 255, 255));
            g.DrawString("DEBIT", subFont, subBrush, CARTE_W - 62, 42);

            // ── Type de carte (haut-gauche) ──
            using var typeFont = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold);
            using var typeBrush = new SolidBrush(Color.FromArgb(200, 255, 255, 255));
            g.DrawString(_carteSelectionnee.TypeLibelle.ToUpper(), typeFont, typeBrush, 28, 22);

            // ── Puce EMV ──
            DrawChip(g, 32, 70, 52, 38);

            // ── Icône sans contact (NFC) ──
            DrawContactless(g, 97, 75);

            // ── Numéro de carte ──
            string numero;
            if (_infosVisibles)
                numero = _carteSelectionnee.NumeroFormate;
            else
                numero = "\u2022\u2022\u2022\u2022  \u2022\u2022\u2022\u2022  \u2022\u2022\u2022\u2022  " + _carteSelectionnee.Numero.Substring(12);

            using var numFont = new Font("Consolas", 20F, FontStyle.Bold);
            // Ombre du texte
            using var numShadow = new SolidBrush(Color.FromArgb(50, 0, 0, 0));
            g.DrawString(numero, numFont, numShadow, 30, 133);
            g.DrawString(numero, numFont, Brushes.White, 29, 132);

            // ── Titulaire ──
            using var nameFont = new Font("Segoe UI", 10.5F, FontStyle.Regular);
            string nomAffiche = _infosVisibles ? _carteSelectionnee.TitulaireNom : "\u2022\u2022\u2022\u2022\u2022\u2022\u2022 \u2022\u2022\u2022\u2022\u2022\u2022\u2022";
            using var nameBrush = new SolidBrush(Color.FromArgb(200, 220, 225, 240));
            g.DrawString(nomAffiche, nameFont, nameBrush, 29, 195);

            // ── Labels et valeurs EXP / CVV ──
            using var labelFont = new Font("Segoe UI", 7F, FontStyle.Regular);
            using var valFont = new Font("Consolas", 12F, FontStyle.Bold);
            using var labelColor = new SolidBrush(Color.FromArgb(140, 200, 210, 230));

            // VALID THRU
            g.DrawString("VALID", labelFont, labelColor, 29, 228);
            g.DrawString("THRU", labelFont, labelColor, 29, 240);
            string expAffiche = _infosVisibles ? _carteSelectionnee.ExpirationFormatee : "\u2022\u2022/\u2022\u2022";
            g.DrawString(expAffiche, valFont, Brushes.White, 60, 231);

            // CVV
            g.DrawString("CVV", labelFont, labelColor, 155, 234);
            string cvvAffiche = _infosVisibles ? _carteSelectionnee.CVV : "\u2022\u2022\u2022";
            g.DrawString(cvvAffiche, valFont, Brushes.White, 180, 231);

            // ── Logo réseau (bas-droite) ──
            DrawNetworkLogo(g, _carteSelectionnee.Type, CARTE_W - 95, CARTE_H - 65);
        }

        /// <summary>Dessine la puce EMV avec détails réalistes</summary>
        private void DrawChip(Graphics g, int x, int y, int w, int h)
        {
            var chipRect = new Rectangle(x, y, w, h);
            using var chipPath = CreateRoundedRect(chipRect, 6);

            // Fond doré dégradé
            using var chipBrush = new LinearGradientBrush(chipRect,
                Color.FromArgb(218, 195, 120), Color.FromArgb(195, 170, 90), 135f);
            g.FillPath(chipBrush, chipPath);

            // Bordure de la puce
            using var chipBorder = new Pen(Color.FromArgb(160, 140, 80), 1);
            g.DrawPath(chipBorder, chipPath);

            // Motifs de la puce (contacts)
            using var contactPen = new Pen(Color.FromArgb(70, 140, 120, 60), 1.2f);
            int cx = x + w / 2;
            int cy = y + h / 2;
            g.DrawLine(contactPen, cx, y + 4, cx, y + h - 4);
            g.DrawLine(contactPen, x + 6, cy - 5, x + w - 6, cy - 5);
            g.DrawLine(contactPen, x + 6, cy + 5, x + w - 6, cy + 5);
            using var innerPath = CreateRoundedRect(new Rectangle(x + 8, y + 6, w - 16, h - 12), 3);
            g.DrawPath(contactPen, innerPath);

            // Reflet
            using var reflectBrush = new LinearGradientBrush(
                new Rectangle(x, y, w, h / 2),
                Color.FromArgb(60, 255, 255, 200), Color.FromArgb(0, 255, 255, 200),
                LinearGradientMode.Vertical);
            using var reflectPath = CreateRoundedRect(new Rectangle(x + 1, y + 1, w - 2, h / 2 - 2), 5);
            g.FillPath(reflectBrush, reflectPath);
        }

        /// <summary>Dessine l'icône sans contact (NFC)</summary>
        private void DrawContactless(Graphics g, int x, int y)
        {
            using var pen = new Pen(Color.FromArgb(180, 220, 220, 240), 1.8f);
            g.DrawArc(pen, x, y, 14, 14, -45, 90);
            g.DrawArc(pen, x - 5, y - 3, 22, 22, -45, 90);
            g.DrawArc(pen, x - 10, y - 6, 30, 30, -45, 90);
        }

        /// <summary>Dessine le logo du réseau (Visa / Mastercard)</summary>
        private void DrawNetworkLogo(Graphics g, TypeCarte type, int x, int y)
        {
            if (type == TypeCarte.Visa || type == TypeCarte.VisaPremium)
            {
                using var visaFont = new Font("Segoe UI", 22F, FontStyle.Bold | FontStyle.Italic);
                using var visaBrush = new SolidBrush(Color.FromArgb(230, 255, 255, 255));
                g.DrawString("VISA", visaFont, visaBrush, x - 10, y - 5);
            }
            else
            {
                int r = 22;
                int overlap = 12;
                using var redBrush = new SolidBrush(Color.FromArgb(200, 235, 0, 27));
                using var orangeBrush = new SolidBrush(Color.FromArgb(200, 255, 159, 0));
                using var mixBrush = new SolidBrush(Color.FromArgb(120, 255, 100, 0));

                g.FillEllipse(redBrush, x, y, r * 2, r * 2);
                g.FillEllipse(orangeBrush, x + r * 2 - overlap - r, y, r * 2, r * 2);

                var leftCircle = new Rectangle(x, y, r * 2, r * 2);
                var rightCircle = new Rectangle(x + r * 2 - overlap - r, y, r * 2, r * 2);
                using var leftPath = new GraphicsPath();
                leftPath.AddEllipse(leftCircle);
                using var rightPath = new GraphicsPath();
                rightPath.AddEllipse(rightCircle);
                var intersect = new Region(leftPath);
                intersect.Intersect(rightPath);
                g.FillRegion(mixBrush, intersect);
                intersect.Dispose();
            }
        }

        private GraphicsPath CreateRoundedRect(Rectangle rect, int radius)
        {
            var path = new GraphicsPath();
            int d = radius * 2;
            path.AddArc(rect.X, rect.Y, d, d, 180, 90);
            path.AddArc(rect.Right - d, rect.Y, d, d, 270, 90);
            path.AddArc(rect.Right - d, rect.Bottom - d, d, d, 0, 90);
            path.AddArc(rect.X, rect.Bottom - d, d, d, 90, 90);
            path.CloseFigure();
            return path;
        }
    }
}
