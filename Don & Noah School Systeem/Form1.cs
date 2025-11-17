using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using MongoDB.Bson;
using MongoDB.Driver;

namespace Don___Noah_School_Systeem
{
    public partial class frm1 : Form
    {
        private IMongoCollection<BsonDocument> leden;
        private IMongoCollection<BsonDocument> Leerling;
        private IMongoCollection<BsonDocument> Leeraar;
        private bool wachtwoordZichtbaar = false;

        public frm1()
        {
            InitializeComponent();
            var client = new MongoClient("mongodb+srv://Noah:WachtWoord123@registratie.x2oxh.mongodb.net/?retryWrites=true&w=majority&appName=Cluster0");
            var database = client.GetDatabase("Registratie");
            leden = database.GetCollection<BsonDocument>("Admins");
            Leerling = database.GetCollection<BsonDocument>("Leerlingen");
            Leeraar = database.GetCollection<BsonDocument>("Leeraar");
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            // Optioneel: code bij opstarten
        }

      

        private void button1_Click_1(object sender, EventArgs e)
        {
            string gebruiker = txtGebruikersnaam.Text.Trim();
            string password = txtWachtwoord.Text.Trim();

            if (string.IsNullOrEmpty(gebruiker) || string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Vul zowel gebruikersnaam als wachtwoord in.");
                return;
            }

            var filter = Builders<BsonDocument>.Filter.Eq("Gebruiksnaam", gebruiker);

            var users = leden.Find(filter).ToList();
            var leerkrachten = Leeraar.Find(filter).ToList();
            var leerlingen = Leerling.Find(filter).ToList();

            bool isAuthenticated = false;
            bool isAdmin = false;
            bool isLeerkracht = false;
            int lidID = -1;

            // Check Admins
            foreach (var user in users)
            {
                if (user.Contains("Wachtwoord") && user["Wachtwoord"] == password)
                {
                    isAuthenticated = true;
                    isAdmin = true;
                    break;
                }
            }

            // Check Leerkrachten
            if (!isAuthenticated)
            {
                foreach (var leraar in leerkrachten)
                {
                    if (leraar.Contains("Wachtwoord") && leraar["Wachtwoord"] == password)
                    {
                        isAuthenticated = true;
                        isLeerkracht = true;
                        break;
                    }
                }
            }

            // Check Leerlingen
            if (!isAuthenticated)
            {
                foreach (var leerling in leerlingen)
                {
                    if (leerling.Contains("Wachtwoord") && leerling["Wachtwoord"] == password)
                    {
                        isAuthenticated = true;
                        if (leerling.Contains("Leerling nummer"))
                        {
                            lidID = leerling["Leerling nummer"].AsInt32;
                        }
                        break;
                    }
                }
            }

            // Navigatie
            if (isAuthenticated)
            {
                

                if (isAdmin)
                {
                    MessageBox.Show("Welkom Admin! Je wordt doorgestuurd naar het dashboard.");
                    frm6 dashboard = new frm6(true, false, lidID);
                    dashboard.Show();
                }
                else if (isLeerkracht)
                {
                    MessageBox.Show("Welkom Leerkracht! Je wordt doorgestuurd naar het dashboard.");
                    frm6 leerkrachtForm = new frm6(false, true, lidID);
                    leerkrachtForm.Show();
                }
                else
                {
                    frm6 leerlingForm = new frm6( false, false, lidID);
                    leerlingForm.Show();
                }
            }
            else
            {
                MessageBox.Show("Ongeldige gebruikersnaam of wachtwoord.");
            }
        }

        private void pictureBox1_Click_1(object sender, EventArgs e)
        {

            wachtwoordZichtbaar = !wachtwoordZichtbaar;
            txtWachtwoord.UseSystemPasswordChar = !wachtwoordZichtbaar;
        
    }

        private void pbClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
