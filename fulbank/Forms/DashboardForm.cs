using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Windows.Forms;
using fulbank.Helpers;
using fulbank.Models;
using fulbank.Services;

namespace fulbank.Forms
{
    public partial class DashboardForm : Form
    {
        private Utilisateur? _utilisateur;
        private System.Windows.Forms.Timer? _clockTimer;

        // ═══ Contrôles principaux ═══
        private Panel panelHeader, panelSidebar, panelContent;
        private Label lblLogo, lblUserName, lblHeure, lblDate;
        private Button btnDeconnexion;

        // ═══ Sidebar buttons ═══
        private Button btnVirement, btnDepot, btnRetrait;
        private Button btnNouveauCompte, btnMesCartes;
        private Button btnAcheterCrypto, btnVendreCrypto, btnEchangerCrypto, btnCours;
        private Button btnActualiser;

        // ═══ Zone centrale ═══
        private Panel cardSolde, cardCryptoTotal, cardTransCount;
        private Label lblSoldeValue, lblCryptoValue, lblTransValue;
        private Panel panelScrollable;
        private Panel cardComptes, cardCrypto, cardTransactions;
        private ListView listViewComptes, listViewCrypto, listViewTransactions;
        private Button btnSupprimerHistorique, btnExportTransactions;
        private ContextMenuStrip ctxMenuComptes;
        private TextBox txtRechercheTransactions;
        private System.Windows.Forms.Timer? _autoRefreshTimer;

        public DashboardForm()
        {
            InitializeComponent();
            LoadUserData();
            InitializeClock();
            InitializeAutoRefresh();
        }

        private void InitializeAutoRefresh()
        {
            _autoRefreshTimer = new System.Windows.Forms.Timer { Interval = 60000 }; // 1 min
            _autoRefreshTimer.Tick += (s, e) => RefreshAll();
            _autoRefreshTimer.Start();
        }

        // ═══════════════════════════════════════════
        //  HORLOGE
        // ═══════════════════════════════════════════
        private void InitializeClock()
        {
            _clockTimer = new System.Windows.Forms.Timer { Interval = 1000 };
            _clockTimer.Tick += (s, e) =>
            {
                lblHeure.Text = DateTime.Now.ToString("HH:mm:ss");
                lblDate.Text = DateTime.Now.ToString("ddd dd MMM yyyy");
            };
            _clockTimer.Start();
            lblHeure.Text = DateTime.Now.ToString("HH:mm:ss");
            lblDate.Text = DateTime.Now.ToString("ddd dd MMM yyyy");
        }

        // ═══════════════════════════════════════════
        //  CHARGEMENT DES DONNÉES
        // ═══════════════════════════════════════════
        private void LoadUserData()
        {
            _utilisateur = AuthenticationService.GetUtilisateurConnecte();
            if (_utilisateur == null)
            {
                this.Close();
                return;
            }

            lblUserName.Text = $"Bienvenue, {_utilisateur.Prenom} {_utilisateur.Nom}";
            RefreshAll();
        }

        private void RefreshAll()
        {
            RefreshComptes();
            RefreshPortefeuilleCrypto();
            RefreshTransactions();
        }

        private void RefreshComptes()
        {
            if (_utilisateur == null) return;

            listViewComptes.Items.Clear();
            var comptes = DataService.GetComptesUtilisateur(_utilisateur.Id);

            decimal soldeTotal = 0;
            foreach (var compte in comptes)
            {
                var item = new ListViewItem(compte.TypeLibelle);
                item.SubItems.Add(compte.IBAN);
                item.SubItems.Add($"{compte.Solde:N2} €");
                item.Tag = compte;
                item.ToolTipText = "Double-clic ou clic droit → Copier l'IBAN";

                // Couleur du solde
                if (compte.Solde <= 0)
                    item.ForeColor = UITheme.Danger;
                else if (compte.Solde < 100)
                    item.ForeColor = Color.FromArgb(234, 179, 8); // Orange d'alerte

                // Couleur alternée
                if (listViewComptes.Items.Count % 2 == 1)
                    item.BackColor = Color.FromArgb(248, 249, 252);

                listViewComptes.Items.Add(item);
                soldeTotal += compte.Solde;
            }

            // Mise à jour carte résumé + couleur dynamique
            lblSoldeValue.Text = $"{soldeTotal:N2} €";
            if (soldeTotal <= 0)
                lblSoldeValue.ForeColor = UITheme.Danger;
            else if (soldeTotal < 500)
                lblSoldeValue.ForeColor = Color.FromArgb(234, 179, 8);
            else
                lblSoldeValue.ForeColor = UITheme.Accent;
        }

        private void RefreshPortefeuilleCrypto()
        {
            if (_utilisateur == null) return;

            listViewCrypto.Items.Clear();
            var portefeuille = DataService.GetPortefeuilleUtilisateur(_utilisateur.Id);
            decimal totalCryptoEur = 0;

            if (portefeuille != null)
            {
                var cours = CryptoService.GetCoursActuels();

                void AddCryptoRow(string name, string symbol, decimal solde)
                {
                    if (solde <= 0) return;
                    var item = new ListViewItem($"{name} ({symbol})");
                    item.SubItems.Add($"{solde:F8}");
                    if (cours.ContainsKey(symbol))
                    {
                        decimal valeur = solde * cours[symbol];
                        item.SubItems.Add($"{valeur:N2} €");
                        item.SubItems.Add($"{cours[symbol]:N2} €");
                        totalCryptoEur += valeur;
                    }
                    else
                    {
                        item.SubItems.Add("-");
                        item.SubItems.Add("-");
                    }
                    if (listViewCrypto.Items.Count % 2 == 1)
                        item.BackColor = Color.FromArgb(248, 249, 252);
                    listViewCrypto.Items.Add(item);
                }

                AddCryptoRow("Bitcoin", "BTC", portefeuille.SoldeBTC);
                AddCryptoRow("Ethereum", "ETH", portefeuille.SoldeETH);
                AddCryptoRow("Tether", "USDT", portefeuille.SoldeUSDT);
                AddCryptoRow("Binance Coin", "BNB", portefeuille.SoldeBNB);
            }

            lblCryptoValue.Text = $"{totalCryptoEur:N2} €";
        }

        private void RefreshTransactions()
        {
            if (_utilisateur == null) return;

            listViewTransactions.Items.Clear();
            var transactions = DataService.GetTransactionsUtilisateur(_utilisateur.Id);

            string filtre = txtRechercheTransactions?.Text?.Trim().ToLower() ?? "";
            int count = 0;

            foreach (var transaction in transactions)
            {
                // Filtre recherche
                if (!string.IsNullOrEmpty(filtre))
                {
                    bool match = (transaction.Description?.ToLower().Contains(filtre) ?? false)
                        || transaction.Type.ToString().ToLower().Contains(filtre)
                        || transaction.Montant.ToString().Contains(filtre)
                        || transaction.DateTransaction.ToString("dd/MM/yyyy").Contains(filtre);
                    if (!match) continue;
                }

                if (count >= 20) break;

                var item = new ListViewItem(transaction.DateTransaction.ToString("dd/MM/yyyy HH:mm"));

                // Type avec icône
                string typeIcon = transaction.Type switch
                {
                    TypeTransaction.Virement => "↗ Virement",
                    TypeTransaction.Depot => "↓ Dépôt",
                    TypeTransaction.Retrait => "↑ Retrait",
                    TypeTransaction.AchatCrypto => "▲ Achat Crypto",
                    TypeTransaction.VenteCrypto => "▼ Vente Crypto",
                    TypeTransaction.EchangeCrypto => "⇄ Échange",
                    _ => transaction.Type.ToString()
                };
                item.SubItems.Add(typeIcon);
                item.SubItems.Add(transaction.Description ?? "");

                // Montant coloré selon le type (entrée=vert, sortie=rouge)
                bool isEntree = transaction.Type == TypeTransaction.Depot
                    || transaction.Type == TypeTransaction.VenteCrypto;
                string prefix = isEntree ? "+" : "-";
                item.SubItems.Add($"{prefix}{transaction.Montant:N2} {transaction.Devise}");
                item.SubItems.Add(transaction.Statut.ToString());

                if (transaction.Statut == StatutTransaction.Rejetee)
                    item.ForeColor = Color.FromArgb(180, 180, 180);
                else
                    item.ForeColor = isEntree ? UITheme.Success : UITheme.Danger;

                if (count % 2 == 1)
                    item.BackColor = Color.FromArgb(248, 249, 252);

                listViewTransactions.Items.Add(item);
                count++;
            }

            lblTransValue.Text = transactions.Count.ToString();
        }

        // ═══════════════════════════════════════════
        //  HANDLERS
        // ═══════════════════════════════════════════
        private void btnVirement_Click(object? sender, EventArgs e)
        {
            new VirementForm().ShowDialog();
            RefreshComptes(); RefreshTransactions();
        }

        private void btnDepot_Click(object? sender, EventArgs e)
        {
            new DepotRetraitForm(TypeTransaction.Depot).ShowDialog();
            RefreshComptes(); RefreshTransactions();
        }

        private void btnRetrait_Click(object? sender, EventArgs e)
        {
            new DepotRetraitForm(TypeTransaction.Retrait).ShowDialog();
            RefreshComptes(); RefreshTransactions();
        }

        private void btnNouveauCompte_Click(object? sender, EventArgs e)
        {
            new CreerCompteForm().ShowDialog();
            RefreshComptes();
        }

        private void btnMesCartes_Click(object? sender, EventArgs e)
        {
            new CarteForm().ShowDialog();
        }

        private void btnAcheterCrypto_Click(object? sender, EventArgs e)
        {
            new AchatCryptoForm().ShowDialog();
            RefreshAll();
        }

        private void btnVendreCrypto_Click(object? sender, EventArgs e)
        {
            new VenteCryptoForm().ShowDialog();
            RefreshAll();
        }

        private void btnEchangerCrypto_Click(object? sender, EventArgs e)
        {
            new EchangeCryptoForm().ShowDialog();
            RefreshPortefeuilleCrypto(); RefreshTransactions();
        }

        private void btnCours_Click(object? sender, EventArgs e)
        {
            new CoursForm().ShowDialog();
        }

        private void btnActualiser_Click(object? sender, EventArgs e)
        {
            RefreshAll();
        }

        private void btnDeconnexion_Click(object? sender, EventArgs e)
        {
            var result = MessageBox.Show("Voulez-vous vraiment vous déconnecter ?", "Déconnexion",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                _clockTimer?.Stop();
                this.Close();
            }
        }

        private void btnSupprimerHistorique_Click(object? sender, EventArgs e)
        {
            if (_utilisateur == null) return;

            var result = MessageBox.Show(
                "⚠ Êtes-vous sûr de vouloir supprimer tout votre historique de transactions ?\n\nCette action est irréversible.",
                "Supprimer l'historique",
                MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

            if (result == DialogResult.Yes)
            {
                var (success, count) = DataService.SupprimerHistoriqueTransactions(_utilisateur.Id);
                if (success)
                {
                    MessageBox.Show($"{count} transaction(s) supprimée(s) avec succès.",
                        "Historique supprimé", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    RefreshTransactions();
                }
                else
                {
                    MessageBox.Show("Une erreur est survenue lors de la suppression.",
                        "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void CopierIBAN_Click(object? sender, EventArgs e)
        {
            if (listViewComptes.SelectedItems.Count > 0)
            {
                var compte = (CompteBancaire)listViewComptes.SelectedItems[0].Tag;
                Clipboard.SetText(compte.IBAN);
                MessageBox.Show($"IBAN copié dans le presse-papiers :\n{compte.IBAN}",
                    "IBAN copié", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void listViewComptes_DoubleClick(object? sender, EventArgs e)
        {
            CopierIBAN_Click(sender, e);
        }

        private void txtRechercheTransactions_TextChanged(object? sender, EventArgs e)
        {
            RefreshTransactions();
        }

        private void btnExportTransactions_Click(object? sender, EventArgs e)
        {
            if (_utilisateur == null) return;
            var transactions = DataService.GetTransactionsUtilisateur(_utilisateur.Id);
            if (transactions.Count == 0)
            {
                MessageBox.Show("Aucune transaction à exporter.", "Export", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            using var sfd = new SaveFileDialog
            {
                Title = "Exporter les transactions",
                Filter = "Fichier CSV (*.csv)|*.csv|Fichier texte (*.txt)|*.txt",
                FileName = $"fulbank_transactions_{DateTime.Now:yyyyMMdd}",
                DefaultExt = "csv"
            };

            if (sfd.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    var lines = new System.Collections.Generic.List<string>
                    {
                        "Date;Type;Description;Montant;Devise;Statut"
                    };
                    foreach (var t in transactions)
                    {
                        lines.Add($"{t.DateTransaction:dd/MM/yyyy HH:mm:ss};{t.Type};{t.Description ?? ""};{t.Montant:F2};{t.Devise};{t.Statut}");
                    }
                    System.IO.File.WriteAllLines(sfd.FileName, lines, System.Text.Encoding.UTF8);
                    MessageBox.Show($"✅ {transactions.Count} transaction(s) exportée(s) avec succès.\n\n{sfd.FileName}",
                        "Export réussi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Erreur lors de l'export :\n{ex.Message}", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            _clockTimer?.Stop();
            _clockTimer?.Dispose();
            _autoRefreshTimer?.Stop();
            _autoRefreshTimer?.Dispose();
            base.OnFormClosed(e);
        }

        protected override void OnResize(EventArgs e)
        {
            base.OnResize(e);
            if (panelContent == null) return;
            LayoutContent();
        }

        // ═══════════════════════════════════════════
        //  LAYOUT DYNAMIQUE
        // ═══════════════════════════════════════════
        private void LayoutContent()
        {
            if (panelContent == null || panelScrollable == null) return;

            int contentWidth = panelContent.ClientSize.Width;
            int usable = Math.Max(300, contentWidth - 60); // padding 30px de chaque côté
            int cardWidth = Math.Max(100, (usable - 24) / 3); // 3 cards with 12px gap

            // Largeur du panelScrollable = largeur du contenu
            panelScrollable.Width = Math.Max(contentWidth, 100);

            int currentY = 20;

            // ─── Cartes résumé ───
            if (cardSolde != null)
            {
                cardSolde.Location = new Point(30, currentY);
                cardSolde.Size = new Size(cardWidth, 100);
            }
            if (cardCryptoTotal != null)
            {
                cardCryptoTotal.Location = new Point(30 + cardWidth + 12, currentY);
                cardCryptoTotal.Size = new Size(cardWidth, 100);
            }
            if (cardTransCount != null)
            {
                cardTransCount.Location = new Point(30 + (cardWidth + 12) * 2, currentY);
                cardTransCount.Size = new Size(cardWidth, 100);
            }
            currentY += 120;

            int sectionWidth = Math.Max(200, usable);
            int sectionX = 30;

            // ─── Section Comptes Bancaires ───
            int comptesHeight = 190;
            if (cardComptes != null)
            {
                cardComptes.Location = new Point(sectionX, currentY);
                cardComptes.Size = new Size(sectionWidth, comptesHeight);
                listViewComptes.Size = new Size(sectionWidth - 40, comptesHeight - 50);
                ResizeListViewColumns(listViewComptes, new float[] { 0.22f, 0.53f, 0.25f });
            }
            currentY += comptesHeight + 15;

            // ─── Section Portefeuille Crypto ───
            int cryptoHeight = 190;
            if (cardCrypto != null)
            {
                cardCrypto.Location = new Point(sectionX, currentY);
                cardCrypto.Size = new Size(sectionWidth, cryptoHeight);
                listViewCrypto.Size = new Size(sectionWidth - 40, cryptoHeight - 50);
                ResizeListViewColumns(listViewCrypto, new float[] { 0.30f, 0.23f, 0.23f, 0.24f });
            }
            currentY += cryptoHeight + 15;

            // ─── Section Transactions ───
            int transHeight = 340;
            if (cardTransactions != null)
            {
                cardTransactions.Location = new Point(sectionX, currentY);
                cardTransactions.Size = new Size(sectionWidth, transHeight);
                listViewTransactions.Size = new Size(sectionWidth - 40, transHeight - 140);
                ResizeListViewColumns(listViewTransactions, new float[] { 0.17f, 0.16f, 0.37f, 0.16f, 0.14f });
                if (btnSupprimerHistorique != null)
                    btnSupprimerHistorique.Location = new Point(20, transHeight - 46);
                if (txtRechercheTransactions != null)
                    txtRechercheTransactions.Size = new Size(Math.Min(300, sectionWidth / 3), 30);
            }
            currentY += transHeight + 20;

            // Auto-dimensionner le panelScrollable
            panelScrollable.Height = currentY;
        }

        private void ResizeListViewColumns(ListView lv, float[] proportions)
        {
            if (lv == null || lv.Columns.Count == 0) return;
            int totalWidth = lv.ClientSize.Width - 4;
            for (int i = 0; i < lv.Columns.Count && i < proportions.Length; i++)
            {
                lv.Columns[i].Width = (int)(totalWidth * proportions[i]);
            }
        }

        private void LayoutHeader()
        {
            if (panelHeader == null || btnDeconnexion == null) return;
            int w = panelHeader.ClientSize.Width;

            // Bouton déconnexion tout à droite
            btnDeconnexion.Location = new Point(w - btnDeconnexion.Width - 15, 17);

            // Horloge + date à gauche du bouton
            int clockX = btnDeconnexion.Left - 120;
            lblHeure.Location = new Point(clockX, 8);
            lblDate.Location = new Point(clockX, 40);

            // Bienvenue entre le logo et l'horloge
            lblUserName.Location = new Point(180, 25);
        }

        // ═══════════════════════════════════════════
        //  INITIALISATION DE L'INTERFACE
        // ═══════════════════════════════════════════
        private void InitializeComponent()
        {
            this.SuspendLayout();

            // ═══ HEADER ═══
            this.panelHeader = new Panel
            {
                Dock = DockStyle.Top,
                Height = 70,
                BackColor = UITheme.PrimaryDark,
            };
            panelHeader.Paint += (s, e) =>
            {
                using var brush = new LinearGradientBrush(
                    panelHeader.ClientRectangle,
                    UITheme.PrimaryDark,
                    UITheme.Primary,
                    LinearGradientMode.Horizontal);
                e.Graphics.FillRectangle(brush, panelHeader.ClientRectangle);
            };

            this.lblLogo = new Label
            {
                Text = "FULBANK",
                Font = new Font("Segoe UI", 18F, FontStyle.Bold),
                ForeColor = Color.White,
                BackColor = Color.Transparent,
                Location = new Point(20, 18),
                AutoSize = true,
            };
            panelHeader.Controls.Add(lblLogo);

            this.lblUserName = new Label
            {
                Text = "Bienvenue",
                Font = new Font("Segoe UI Semibold", 11F, FontStyle.Bold),
                ForeColor = Color.White,
                BackColor = Color.Transparent,
                TextAlign = ContentAlignment.MiddleLeft,
                AutoSize = true,
                Location = new Point(180, 25),
            };
            panelHeader.Controls.Add(lblUserName);

            this.lblHeure = new Label
            {
                Text = "00:00:00",
                Font = UITheme.FontClock,
                ForeColor = Color.White,
                BackColor = Color.Transparent,
                AutoSize = true,
                Location = new Point(0, 8),
            };
            panelHeader.Controls.Add(lblHeure);

            this.lblDate = new Label
            {
                Text = "Date",
                Font = UITheme.FontSmall,
                ForeColor = UITheme.TextOnPrimaryMuted,
                BackColor = Color.Transparent,
                AutoSize = true,
                Location = new Point(0, 40),
            };
            panelHeader.Controls.Add(lblDate);

            this.btnDeconnexion = new Button
            {
                Text = "⏻  Déconnexion",
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(180, 50, 50),
                ForeColor = Color.White,
                Font = UITheme.FontButton,
                Size = new Size(140, 36),
                Cursor = Cursors.Hand,
                Location = new Point(0, 17),
            };
            btnDeconnexion.FlatAppearance.BorderSize = 0;
            btnDeconnexion.MouseEnter += (s, e) => btnDeconnexion.BackColor = Color.FromArgb(220, 53, 69);
            btnDeconnexion.MouseLeave += (s, e) => btnDeconnexion.BackColor = Color.FromArgb(180, 50, 50);
            btnDeconnexion.Click += btnDeconnexion_Click;
            panelHeader.Controls.Add(btnDeconnexion);

            // Repositionner les éléments du header dynamiquement
            panelHeader.Resize += (s, e) => LayoutHeader();
            panelHeader.Layout += (s, e) => LayoutHeader();

            // ═══ SIDEBAR ═══
            this.panelSidebar = new Panel
            {
                Dock = DockStyle.Left,
                Width = UITheme.SidebarWidth,
                BackColor = UITheme.SidebarBg,
            };

            // Titre sidebar
            var lblMenuTitle = new Label
            {
                Text = "  MENU PRINCIPAL",
                Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold),
                ForeColor = Color.FromArgb(200, 210, 240),
                BackColor = Color.Transparent,
                Location = new Point(0, 15),
                Size = new Size(UITheme.SidebarWidth, 22),
                Padding = new Padding(20, 0, 0, 0),
            };
            panelSidebar.Controls.Add(lblMenuTitle);

            // Séparateur visuel
            var sepLine1 = new Panel
            {
                BackColor = Color.FromArgb(40, 255, 255, 255),
                Location = new Point(20, 40),
                Size = new Size(UITheme.SidebarWidth - 40, 1),
            };
            panelSidebar.Controls.Add(sepLine1);

            // Section BANQUE
            var sepLabel = new Label
            {
                Text = "  BANQUE",
                Font = new Font("Segoe UI", 8F, FontStyle.Bold),
                ForeColor = Color.FromArgb(100, 255, 255, 255),
                BackColor = Color.Transparent,
                Location = new Point(0, 50),
                Size = new Size(UITheme.SidebarWidth, 18),
                Padding = new Padding(20, 0, 0, 0),
            };
            panelSidebar.Controls.Add(sepLabel);

            int yBtn = 73;
            this.btnVirement = UITheme.CreateSidebarButton("↗", "Virement", yBtn, btnVirement_Click); yBtn += 44;
            this.btnDepot = UITheme.CreateSidebarButton("↓", "Dépôt", yBtn, btnDepot_Click); yBtn += 44;
            this.btnRetrait = UITheme.CreateSidebarButton("↑", "Retrait", yBtn, btnRetrait_Click); yBtn += 44;
            this.btnNouveauCompte = UITheme.CreateSidebarButton("＋", "Nouveau Compte", yBtn, btnNouveauCompte_Click); yBtn += 44;
            this.btnMesCartes = UITheme.CreateSidebarButton("💳", "Mes Cartes", yBtn, btnMesCartes_Click); yBtn += 44;

            yBtn += 10;
            var sepLine2 = new Panel
            {
                BackColor = Color.FromArgb(40, 255, 255, 255),
                Location = new Point(20, yBtn),
                Size = new Size(UITheme.SidebarWidth - 40, 1),
            };
            panelSidebar.Controls.Add(sepLine2);
            yBtn += 8;

            var sepCrypto = new Label
            {
                Text = "  CRYPTO",
                Font = new Font("Segoe UI", 8F, FontStyle.Bold),
                ForeColor = Color.FromArgb(100, 255, 255, 255),
                BackColor = Color.Transparent,
                Location = new Point(0, yBtn),
                Size = new Size(UITheme.SidebarWidth, 18),
                Padding = new Padding(20, 0, 0, 0),
            };
            panelSidebar.Controls.Add(sepCrypto);
            yBtn += 25;

            this.btnAcheterCrypto = UITheme.CreateSidebarButton("▲", "Acheter", yBtn, btnAcheterCrypto_Click); yBtn += 44;
            this.btnVendreCrypto = UITheme.CreateSidebarButton("▼", "Vendre", yBtn, btnVendreCrypto_Click); yBtn += 44;
            this.btnEchangerCrypto = UITheme.CreateSidebarButton("⇄", "Échanger", yBtn, btnEchangerCrypto_Click); yBtn += 44;
            this.btnCours = UITheme.CreateSidebarButton("◎", "Cours", yBtn, btnCours_Click); yBtn += 44;

            panelSidebar.Controls.AddRange(new Control[] {
                btnVirement, btnDepot, btnRetrait, btnNouveauCompte, btnMesCartes,
                btnAcheterCrypto, btnVendreCrypto, btnEchangerCrypto, btnCours
            });

            // Bouton actualiser en bas
            this.btnActualiser = new Button
            {
                Text = "⟳  Actualiser",
                TextAlign = ContentAlignment.MiddleCenter,
                Font = UITheme.FontButton,
                ForeColor = Color.White,
                BackColor = UITheme.Accent,
                FlatStyle = FlatStyle.Flat,
                Anchor = AnchorStyles.Bottom | AnchorStyles.Left,
                Location = new Point(20, panelSidebar.Height - 70),
                Size = new Size(UITheme.SidebarWidth - 40, 40),
                Cursor = Cursors.Hand,
            };
            btnActualiser.FlatAppearance.BorderSize = 0;
            btnActualiser.Click += btnActualiser_Click;
            panelSidebar.Controls.Add(btnActualiser);

            // ═══ CONTENU PRINCIPAL ═══
            this.panelContent = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = UITheme.Background,
                AutoScroll = true,
            };

            this.panelScrollable = new Panel
            {
                Location = new Point(0, 0),
                BackColor = UITheme.Background,
            };
            panelContent.Controls.Add(panelScrollable);

            // ─── Cartes de résumé ───
            this.cardSolde = CreateSummaryCardInternal("SOLDE TOTAL", "0,00 €", "€", UITheme.Accent, 30, 20);
            this.lblSoldeValue = (Label)cardSolde.Controls.Find("lblValue", true)[0];
            panelScrollable.Controls.Add(cardSolde);

            this.cardCryptoTotal = CreateSummaryCardInternal("CRYPTO (EUR)", "0,00 €", "₿", UITheme.Warning, 280, 20);
            this.lblCryptoValue = (Label)cardCryptoTotal.Controls.Find("lblValue", true)[0];
            panelScrollable.Controls.Add(cardCryptoTotal);

            this.cardTransCount = CreateSummaryCardInternal("TRANSACTIONS", "0", "≡", UITheme.Success, 530, 20);
            this.lblTransValue = (Label)cardTransCount.Controls.Find("lblValue", true)[0];
            panelScrollable.Controls.Add(cardTransCount);

            // ─── Section Comptes Bancaires ───
            this.cardComptes = CreateSectionCard("🏦  Mes comptes bancaires", 30, 140, 980, 190);
            this.listViewComptes = CreateStyledListView();
            listViewComptes.ShowItemToolTips = true;
            listViewComptes.Columns.Add("Type", 160);
            listViewComptes.Columns.Add("IBAN", 400);
            listViewComptes.Columns.Add("Solde", 180);
            listViewComptes.Location = new Point(20, 40);
            listViewComptes.Size = new Size(940, 140);
            listViewComptes.DoubleClick += listViewComptes_DoubleClick;

            // Menu contextuel pour copier l'IBAN
            this.ctxMenuComptes = new ContextMenuStrip();
            var menuCopier = new ToolStripMenuItem("📋  Copier l'IBAN");
            menuCopier.Font = UITheme.FontBody;
            menuCopier.Click += CopierIBAN_Click;
            ctxMenuComptes.Items.Add(menuCopier);
            listViewComptes.ContextMenuStrip = ctxMenuComptes;

            cardComptes.Controls.Add(listViewComptes);
            panelScrollable.Controls.Add(cardComptes);

            // ─── Section Portefeuille Crypto ───
            this.cardCrypto = CreateSectionCard("₿  Portefeuille Crypto", 30, 345, 980, 190);
            this.listViewCrypto = CreateStyledListView();
            listViewCrypto.Columns.Add("Cryptomonnaie", 250);
            listViewCrypto.Columns.Add("Quantité", 200);
            listViewCrypto.Columns.Add("Valeur EUR", 200);
            listViewCrypto.Columns.Add("Cours unitaire", 200);
            listViewCrypto.Location = new Point(20, 40);
            listViewCrypto.Size = new Size(940, 140);
            cardCrypto.Controls.Add(listViewCrypto);
            panelScrollable.Controls.Add(cardCrypto);

            // ─── Section Transactions ───
            this.cardTransactions = CreateSectionCard("📃  Dernières transactions", 30, 550, 980, 330);

            // Barre de recherche
            var lblRecherche = new Label { Text = "🔍", Font = UITheme.FontBody, ForeColor = UITheme.TextSecondary, Location = new Point(20, 42), AutoSize = true };
            cardTransactions.Controls.Add(lblRecherche);
            this.txtRechercheTransactions = new TextBox
            {
                Font = UITheme.FontInput,
                Location = new Point(42, 40),
                Size = new Size(250, 30),
                BorderStyle = BorderStyle.FixedSingle,
                PlaceholderText = "Rechercher une transaction...",
            };
            txtRechercheTransactions.TextChanged += txtRechercheTransactions_TextChanged;
            cardTransactions.Controls.Add(txtRechercheTransactions);

            this.listViewTransactions = CreateStyledListView();
            listViewTransactions.Columns.Add("Date", 140);
            listViewTransactions.Columns.Add("Type", 140);
            listViewTransactions.Columns.Add("Description", 300);
            listViewTransactions.Columns.Add("Montant", 140);
            listViewTransactions.Columns.Add("Statut", 110);
            listViewTransactions.Location = new Point(20, 75);
            listViewTransactions.Size = new Size(940, 200);
            cardTransactions.Controls.Add(listViewTransactions);

            // Bouton supprimer l'historique
            this.btnSupprimerHistorique = new Button
            {
                Text = "🗑  Supprimer l'historique",
                FlatStyle = FlatStyle.Flat,
                BackColor = UITheme.BtnDanger,
                ForeColor = Color.White,
                Font = UITheme.FontButton,
                Size = new Size(220, 36),
                Location = new Point(20, 285),
                Cursor = Cursors.Hand,
            };
            btnSupprimerHistorique.FlatAppearance.BorderSize = 0;
            btnSupprimerHistorique.MouseEnter += (s, e) => btnSupprimerHistorique.BackColor = Color.FromArgb(185, 43, 56);
            btnSupprimerHistorique.MouseLeave += (s, e) => btnSupprimerHistorique.BackColor = UITheme.BtnDanger;
            btnSupprimerHistorique.Click += btnSupprimerHistorique_Click;
            cardTransactions.Controls.Add(btnSupprimerHistorique);

            // Bouton exporter transactions CSV
            this.btnExportTransactions = new Button
            {
                Text = "📥  Exporter CSV",
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(59, 130, 246),
                ForeColor = Color.White,
                Font = UITheme.FontButton,
                Size = new Size(180, 36),
                Location = new Point(250, 285),
                Cursor = Cursors.Hand,
            };
            btnExportTransactions.FlatAppearance.BorderSize = 0;
            btnExportTransactions.MouseEnter += (s, e) => btnExportTransactions.BackColor = Color.FromArgb(37, 99, 235);
            btnExportTransactions.MouseLeave += (s, e) => btnExportTransactions.BackColor = Color.FromArgb(59, 130, 246);
            btnExportTransactions.Click += btnExportTransactions_Click;
            cardTransactions.Controls.Add(btnExportTransactions);

            panelScrollable.Controls.Add(cardTransactions);

            // ═══ ASSEMBLAGE ═══
            this.Controls.Add(this.panelContent);
            this.Controls.Add(this.panelSidebar);
            this.Controls.Add(this.panelHeader);

            this.AutoScaleDimensions = new SizeF(7F, 15F);
            this.AutoScaleMode = AutoScaleMode.Font;
            this.ClientSize = new Size(1280, 800);
            this.MinimumSize = new Size(1100, 700);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "FULBANK — Tableau de bord";
            this.WindowState = FormWindowState.Maximized;
            this.BackColor = UITheme.Background;

            this.ResumeLayout(false);

            // Layout initial
            LayoutContent();
        }

        // ═══════════════════════════════════════════
        //  HELPERS UI
        // ═══════════════════════════════════════════
        private Panel CreateSummaryCardInternal(string title, string value, string icon, Color accent, int x, int y)
        {
            return UITheme.CreateSummaryCard(title, value, icon, accent, x, y, 230, 100);
        }

        private Panel CreateSectionCard(string title, int x, int y, int width, int height)
        {
            var card = new Panel
            {
                Location = new Point(x, y),
                Size = new Size(width, height),
                BackColor = UITheme.CardBackground,
            };
            card.Paint += (s, e) =>
            {
                var g = e.Graphics;
                g.SmoothingMode = SmoothingMode.AntiAlias;

                // Ombre subtile (bordure doublée)
                using var shadowPen = new Pen(Color.FromArgb(15, 0, 0, 0), 1);
                g.DrawRectangle(shadowPen, 1, 1, card.Width - 2, card.Height - 2);

                // Bordure principale
                using var pen = new Pen(UITheme.CardBorder, 1);
                g.DrawRectangle(pen, 0, 0, card.Width - 1, card.Height - 1);

                // Barre d'accent indigo en haut (3px)
                using var accentBrush = new LinearGradientBrush(
                    new Rectangle(0, 0, card.Width, 3),
                    UITheme.Primary, UITheme.Accent,
                    LinearGradientMode.Horizontal);
                g.FillRectangle(accentBrush, 0, 0, card.Width, 3);

                // Ligne séparatrice sous le titre
                using var sepPen = new Pen(UITheme.CardBorder, 1);
                g.DrawLine(sepPen, 15, 35, card.Width - 15, 35);
            };

            var lbl = new Label
            {
                Text = "   " + title,
                Font = UITheme.FontHeading2,
                ForeColor = UITheme.Primary,
                Location = new Point(10, 10),
                AutoSize = true,
            };
            card.Controls.Add(lbl);

            return card;
        }

        private ListView CreateStyledListView()
        {
            var lv = new ListView();
            UITheme.StyleListView(lv);
            return lv;
        }
    }
}
