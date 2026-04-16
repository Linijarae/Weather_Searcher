namespace Weather_Searcher
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            txtVille = new TextBox();
            btnRechercher = new Button();
            lblTemperature = new Label();
            lblNuages = new Label();
            lblHumidite = new Label();
            lblVent = new Label();
            lstFavoris = new ListBox();
            btnAjouterFavori = new Button();
            btnSupprimerFavori = new Button();
            lstPrevisions = new ListBox();
            lblVilleTitre = new Label();
            lblTitrePrevisions = new Label();
            SuspendLayout();
            // 
            // txtVille
            // 
            txtVille.Location = new Point(83, 58);
            txtVille.Name = "txtVille";
            txtVille.Size = new Size(125, 27);
            txtVille.TabIndex = 0;
            // 
            // btnRechercher
            // 
            btnRechercher.Location = new Point(83, 23);
            btnRechercher.Name = "btnRechercher";
            btnRechercher.Size = new Size(125, 29);
            btnRechercher.TabIndex = 1;
            btnRechercher.Text = "Rechercher";
            btnRechercher.UseVisualStyleBackColor = true;
            btnRechercher.Click += btnRechercher_Click;
            // 
            // lblTemperature
            // 
            lblTemperature.AutoSize = true;
            lblTemperature.BackColor = SystemColors.GradientActiveCaption;
            lblTemperature.BorderStyle = BorderStyle.Fixed3D;
            lblTemperature.Font = new Font("Segoe UI", 20F);
            lblTemperature.Location = new Point(252, 292);
            lblTemperature.Name = "lblTemperature";
            lblTemperature.Size = new Size(111, 48);
            lblTemperature.TabIndex = 2;
            lblTemperature.Text = "label1";
            // 
            // lblNuages
            // 
            lblNuages.AutoSize = true;
            lblNuages.BackColor = SystemColors.GradientActiveCaption;
            lblNuages.BorderStyle = BorderStyle.Fixed3D;
            lblNuages.Font = new Font("Segoe UI", 20F);
            lblNuages.Location = new Point(267, 350);
            lblNuages.Name = "lblNuages";
            lblNuages.Size = new Size(111, 48);
            lblNuages.TabIndex = 3;
            lblNuages.Text = "label2";
            // 
            // lblHumidite
            // 
            lblHumidite.AutoSize = true;
            lblHumidite.BackColor = SystemColors.GradientActiveCaption;
            lblHumidite.BorderStyle = BorderStyle.Fixed3D;
            lblHumidite.Font = new Font("Segoe UI", 20F);
            lblHumidite.Location = new Point(267, 416);
            lblHumidite.Name = "lblHumidite";
            lblHumidite.Size = new Size(111, 48);
            lblHumidite.TabIndex = 4;
            lblHumidite.Text = "label3";
            // 
            // lblVent
            // 
            lblVent.AutoSize = true;
            lblVent.BackColor = SystemColors.GradientActiveCaption;
            lblVent.BorderStyle = BorderStyle.Fixed3D;
            lblVent.Font = new Font("Segoe UI", 20F);
            lblVent.Location = new Point(252, 481);
            lblVent.Name = "lblVent";
            lblVent.Size = new Size(111, 48);
            lblVent.TabIndex = 5;
            lblVent.Text = "label4";
            // 
            // lstFavoris
            // 
            lstFavoris.FormattingEnabled = true;
            lstFavoris.Location = new Point(411, 58);
            lstFavoris.Name = "lstFavoris";
            lstFavoris.Size = new Size(209, 64);
            lstFavoris.TabIndex = 7;
            lstFavoris.SelectedIndexChanged += lstFavoris_SelectedIndexChanged;
            // 
            // btnAjouterFavori
            // 
            btnAjouterFavori.Location = new Point(411, 23);
            btnAjouterFavori.Name = "btnAjouterFavori";
            btnAjouterFavori.Size = new Size(209, 29);
            btnAjouterFavori.TabIndex = 8;
            btnAjouterFavori.Text = "Ajouter à mes favoris";
            btnAjouterFavori.UseVisualStyleBackColor = true;
            btnAjouterFavori.Click += btnAjouterFavori_Click;
            // 
            // btnSupprimerFavori
            // 
            btnSupprimerFavori.Location = new Point(470, 128);
            btnSupprimerFavori.Name = "btnSupprimerFavori";
            btnSupprimerFavori.Size = new Size(94, 29);
            btnSupprimerFavori.TabIndex = 9;
            btnSupprimerFavori.Text = "Retirer";
            btnSupprimerFavori.UseVisualStyleBackColor = true;
            btnSupprimerFavori.Click += btnSupprimerFavori_Click;
            // 
            // lstPrevisions
            // 
            lstPrevisions.BackColor = SystemColors.ActiveBorder;
            lstPrevisions.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lstPrevisions.FormattingEnabled = true;
            lstPrevisions.Location = new Point(40, 721);
            lstPrevisions.Name = "lstPrevisions";
            lstPrevisions.Size = new Size(552, 144);
            lstPrevisions.TabIndex = 11;
            // 
            // lblVilleTitre
            // 
            lblVilleTitre.AutoSize = true;
            lblVilleTitre.Font = new Font("Segoe UI", 30F);
            lblVilleTitre.Location = new Point(252, 214);
            lblVilleTitre.Name = "lblVilleTitre";
            lblVilleTitre.Size = new Size(160, 67);
            lblVilleTitre.TabIndex = 12;
            lblVilleTitre.Text = "label1";
            // 
            // lblTitrePrevisions
            // 
            lblTitrePrevisions.AutoSize = true;
            lblTitrePrevisions.Font = new Font("Segoe UI", 12F);
            lblTitrePrevisions.Location = new Point(40, 685);
            lblTitrePrevisions.Name = "lblTitrePrevisions";
            lblTitrePrevisions.Size = new Size(99, 28);
            lblTitrePrevisions.TabIndex = 13;
            lblTitrePrevisions.Text = "Prévisions";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(632, 903);
            Controls.Add(lblTitrePrevisions);
            Controls.Add(lblVilleTitre);
            Controls.Add(lstPrevisions);
            Controls.Add(btnSupprimerFavori);
            Controls.Add(btnAjouterFavori);
            Controls.Add(lstFavoris);
            Controls.Add(lblVent);
            Controls.Add(lblHumidite);
            Controls.Add(lblNuages);
            Controls.Add(lblTemperature);
            Controls.Add(btnRechercher);
            Controls.Add(txtVille);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtVille;
        private Button btnRechercher;
        private Label lblTemperature;
        private Label lblNuages;
        private Label lblHumidite;
        private Label lblVent;
        private ListBox lstFavoris;
        private Button btnAjouterFavori;
        private Button btnSupprimerFavori;
        private ListBox lstPrevisions;
        private Label lblVilleTitre;
        private Label lblTitrePrevisions;
    }
}
