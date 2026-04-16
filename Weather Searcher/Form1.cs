using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Net.Http;
using System.Text.Json;
using System.Windows.Forms;

namespace Weather_Searcher
{
    public partial class Form1 : Form
    {
        private string apiKey = "VOTRE_CLE_API_ICI";
        private string fichierJson = "favoris.json";
        private List<string> listeFavoris = new List<string>();
        private HttpClient clientHttp = new HttpClient();

        public Form1()
        {
            InitializeComponent();

            this.ClientSize = new Size(650, 950);
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Text = "Weather Searcher";


            lblVilleTitre.Text = "";
            lblTemperature.Text = "";
            lblHumidite.Text = "";
            lblVent.Text = "";
            lblNuages.Text = "";

            ModifierApparence("Clear");

            lblTemperature.BackColor = Color.Transparent;
            lblHumidite.BackColor = Color.Transparent;
            lblVent.BackColor = Color.Transparent;
            lblNuages.BackColor = Color.Transparent;
            lblVilleTitre.BackColor = Color.Transparent;
            lblTitrePrevisions.BackColor = Color.Transparent;

            AppliquerStyleModerne();
            ChargerFavoris();
            txtVille.KeyDown += TxtVille_KeyDown;
        }

        private void AppliquerStyleModerne()
        {
            Font policeNormale = new Font("Segoe UI", 12F, FontStyle.Regular);
            Font policeMeteo = new Font("Segoe UI", 24F, FontStyle.Bold);
            Font policeTitre = new Font("Segoe UI", 36F, FontStyle.Bold);
            Font policeBouton = new Font("Segoe UI", 10F, FontStyle.Bold);

            lblVilleTitre.Font = policeTitre;
            lblVilleTitre.ForeColor = Color.Black;

            lblTemperature.Font = policeMeteo;
            lblTemperature.ForeColor = Color.Black;

            lblHumidite.Font = policeMeteo;
            lblHumidite.ForeColor = Color.Black;

            lblVent.Font = policeMeteo;
            lblVent.ForeColor = Color.Black;

            lblNuages.Font = policeMeteo;
            lblNuages.ForeColor = Color.Black;

            lblTitrePrevisions.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            lblTitrePrevisions.ForeColor = Color.Black;

            txtVille.Font = policeNormale;
            txtVille.BorderStyle = BorderStyle.FixedSingle;

            lstPrevisions.Font = new Font("Segoe UI", 12F, FontStyle.Regular);
            lstPrevisions.BorderStyle = BorderStyle.None;
            lstPrevisions.BackColor = Color.FromArgb(40, 40, 40);
            lstPrevisions.ForeColor = Color.White;

            lstFavoris.Font = policeNormale;
            lstFavoris.BorderStyle = BorderStyle.None;
            lstFavoris.BackColor = Color.WhiteSmoke;
            lstFavoris.ForeColor = Color.Black;

            StylerBouton(btnRechercher, policeBouton);
            StylerBouton(btnAjouterFavori, policeBouton);
            StylerBouton(btnSupprimerFavori, policeBouton);
        }

        private void StylerBouton(Button btn, Font police)
        {
            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 0;
            btn.BackColor = Color.FromArgb(40, 40, 40);
            btn.ForeColor = Color.White;
            btn.Font = police;
            btn.Cursor = Cursors.Hand;
        }

        private async void btnRechercher_Click(object sender, EventArgs e)
        {
            if (!string.IsNullOrWhiteSpace(txtVille.Text))
            {
                await ChercherMeteo(txtVille.Text);
            }
        }

        private void TxtVille_KeyDown(object? sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                btnRechercher.PerformClick();
                e.SuppressKeyPress = true;
            }
        }

        private async System.Threading.Tasks.Task ChercherMeteo(string ville)
        {
            try
            {
                string urlActuelle = $"https://api.openweathermap.org/data/2.5/weather?q={ville}&appid={apiKey}&units=metric&lang=fr";
                string reponseActuelle = await clientHttp.GetStringAsync(urlActuelle);
                MeteoDonnees? donnees = JsonSerializer.Deserialize<MeteoDonnees>(reponseActuelle);

                if (donnees != null && donnees.main != null && donnees.weather != null && donnees.weather.Count > 0)
                {
                    lblVilleTitre.Text = ville.ToUpper();

                    lblTemperature.Text = $"🌡️ {donnees.main.temp} °C";
                    lblHumidite.Text = $"💧 {donnees.main.humidity} %";
                    lblVent.Text = $"💨 {donnees.wind?.speed} m/s";
                    lblNuages.Text = $"☁️ {donnees.clouds?.all} %";

                    ModifierApparence(donnees.weather[0].main);
                }

                string urlPrevisions = $"https://api.openweathermap.org/data/2.5/forecast?q={ville}&appid={apiKey}&units=metric&lang=fr";
                string reponsePrevisions = await clientHttp.GetStringAsync(urlPrevisions);
                MeteoPrevisions? donneesPrev = JsonSerializer.Deserialize<MeteoPrevisions>(reponsePrevisions);

                lstPrevisions.Items.Clear();

                if (donneesPrev != null && donneesPrev.list != null)
                {
                    for (int i = 8; i < donneesPrev.list.Count; i += 8)
                    {
                        var prev = donneesPrev.list[i];
                        if (prev.dt_txt != null && prev.main != null && prev.weather != null && prev.weather.Count > 0)
                        {
                            DateTime vraieDate = DateTime.Parse(prev.dt_txt);
                            // On ajoute une majuscule au jour pour que ce soit plus joli
                            string jour = vraieDate.ToString("dddd dd MMM");
                            jour = char.ToUpper(jour[0]) + jour.Substring(1);

                            string ligne = $"{jour}   |   {prev.main.temp} °C   |   {prev.weather[0].description}";
                            lstPrevisions.Items.Add(ligne);
                        }
                    }
                }
            }
            catch (Exception)
            {
                MessageBox.Show("Erreur : Ville introuvable ou problème de connexion.");
            }
        }

        private void ModifierApparence(string? etatPrincipal)
        {
            this.BackgroundImageLayout = ImageLayout.Stretch;
            switch (etatPrincipal)
            {
                case "Clear": this.BackgroundImage = Properties.Resources.soleil; break;
                case "Clouds": this.BackgroundImage = Properties.Resources.nuage; break;
                case "Rain": case "Drizzle": this.BackgroundImage = Properties.Resources.pluie; break;
                case "Thunderstorm": this.BackgroundImage = Properties.Resources.orage; break;
                case "Snow": case "Snowfall": this.BackgroundImage = Properties.Resources.neige; break;
                default: this.BackgroundImage = Properties.Resources.nuage; break;
            }
        }

        private void btnAjouterFavori_Click(object sender, EventArgs e)
        {
            if (!string.IsNullOrWhiteSpace(txtVille.Text) && !listeFavoris.Contains(txtVille.Text))
            {
                listeFavoris.Add(txtVille.Text);
                MettreAJourFavoris();
                SauvegarderFavoris();
            }
        }

        private void btnSupprimerFavori_Click(object sender, EventArgs e)
        {
            if (lstFavoris.SelectedItem != null)
            {
                listeFavoris.Remove(lstFavoris.SelectedItem.ToString()!);
                MettreAJourFavoris();
                SauvegarderFavoris();
            }
        }

        private async void lstFavoris_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (lstFavoris.SelectedItem != null)
            {
                string ville = lstFavoris.SelectedItem.ToString()!;
                txtVille.Text = ville;
                await ChercherMeteo(ville);
            }
        }

        private void SauvegarderFavoris() => File.WriteAllText(fichierJson, JsonSerializer.Serialize(listeFavoris));

        private void ChargerFavoris()
        {
            if (File.Exists(fichierJson))
            {
                listeFavoris = JsonSerializer.Deserialize<List<string>>(File.ReadAllText(fichierJson)) ?? new List<string>();
                MettreAJourFavoris();
            }
        }

        private void MettreAJourFavoris()
        {
            lstFavoris.Items.Clear();
            listeFavoris.ForEach(v => lstFavoris.Items.Add(v));
        }
    }

    public class MeteoDonnees
    {
        public MainDonnees? main { get; set; }
        public VentDonnees? wind { get; set; }
        public NuageDonnees? clouds { get; set; }
        public List<TempsDonnees>? weather { get; set; }
    }
    public class MainDonnees
    {
        public float temp { get; set; }
        public int humidity { get; set; }
    }
    public class VentDonnees { public float speed { get; set; } }
    public class NuageDonnees { public int all { get; set; } }
    public class TempsDonnees { public string? main { get; set; } public string? description { get; set; } public string? icon { get; set; } }
    public class MeteoPrevisions { public List<PrevisionItem>? list { get; set; } }
    public class PrevisionItem { public string? dt_txt { get; set; } public MainDonnees? main { get; set; } public List<TempsDonnees>? weather { get; set; } }
}