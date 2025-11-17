using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using MongoDB.Bson;
using MongoDB.Driver;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.ListView;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.ToolBar;

namespace Don___Noah_School_Systeem
{
    public partial class frm8 : Form
    {
        private IMongoCollection<BsonDocument> leden;
        private IMongoCollection<BsonDocument> Admins;
        public int Leerling;
        private bool Isleeraar;
        private bool isAdmin;
        private BsonDocument student;
        int leeftijd;
        private bool ziek;
        private bool nieuweStatus;

        string naam;
        int leerlingnummer;
        string klas;
        string email;
        string verjaardag;
        string woonplaats;
        string oudermail;
        string notitie;
        bool extratijd;
        bool voorlezen;
        public frm8(int lidID, bool isleeraar,bool IsAdmin)
        {
            InitializeComponent();
            Leerling = lidID;
            var client = new MongoClient("mongodb+srv://Noah:WachtWoord123@registratie.x2oxh.mongodb.net/?retryWrites=true&w=majority&appName=Cluster0");
            var database = client.GetDatabase("Registratie");
            leden = database.GetCollection<BsonDocument>("Leerlingen");
            Admins = database.GetCollection<BsonDocument>("Admins");

            isAdmin = IsAdmin;
            Isleeraar = isleeraar;

            LoadLeerling(Leerling);
        }

        private void Form8_Load(object sender, EventArgs e)
        {
            DateTime geboortedatum = student["Verjaardag"].ToUniversalTime(); // Zorg dat het een DateTime is
            leeftijd = BerekenLeeftijd(geboortedatum);

            if (leeftijd >= 18)
            {
                btnZiek.Visible = true;
            }
        }

        private int BerekenLeeftijd(DateTime geboortedatum)
        {
            DateTime vandaag = DateTime.Today;
            int leeftijd = vandaag.Year - geboortedatum.Year;

            if (geboortedatum.Date > vandaag.AddYears(-leeftijd)) // Check of de verjaardag dit jaar al is geweest
            {
                leeftijd--;
            }

            return leeftijd;
        }

        public void LoadLeerling(int Leerling)
        {


            var filter = Builders<BsonDocument>.Filter.Eq("Leerling nummer", Leerling); // Filter voor specifiek productId
            student = leden.Find(filter).FirstOrDefault(); // Zoek de leerling en sla deze op

            if (student == null)
            {
                MessageBox.Show("Geen leerling gevonden met dit leerlingnummer.", "Fout", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            naam = student["Gebruiksnaam"].AsString;
            txtNaam.Text = naam;

            leerlingnummer = student["Leerling nummer"].AsInt32;
            txtLeerlingNummer.Text = leerlingnummer.ToString();

            klas = student["Klas naam"].AsString;
            txtKlas.Text = klas;

            email = student["School mail"].AsString;
            txtSchoolMail.Text = email;

            DateTime verjaardagDate = student["Verjaardag"].ToUniversalTime();
            verjaardag = verjaardagDate.ToLocalTime().ToString("dd-MM-yyyy");
            txtVerjaardag.Text = verjaardag;

            woonplaats = student["Woonplaats straat"].AsString;
            txtWoonplaats.Text = woonplaats;

            oudermail = student["Ouder mail"].AsString;
            txtOudermail.Text = oudermail;

            notitie = student["Notitie docent"].AsString;
            TxtNotietieDocent.Text = notitie;

            extratijd = student["extra tijd"].AsBoolean;
            chkVoorlezen.Checked = extratijd;

            voorlezen = student["voorlezen"].AsBoolean;
            chkExtraTijd.Checked = voorlezen;

            bool ziek = student.Contains("Ziek") && student["Ziek"].AsBoolean;
            if (ziek)
            {
                btnZiek.BackColor = Color.Red;

            }

            if (Isleeraar || isAdmin)
            {
                if (ziek)
                {
                    btnZiek.BackColor = Color.Red;
                    btnZiek.Text = "Afgemeld";
                }
                else
                {
                    btnZiek.BackColor = Color.Lime;
                    btnZiek.Text = "Aanwezig";
                }
            }
        }

        private void btnZiek_Click(object sender, EventArgs e)
        {
            try
            {
                if (student == null)
                {
                    MessageBox.Show("Geen leerling geladen. Laad een leerling voordat je ziek meldt.", "Fout", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                ziek = student.Contains("Ziek") && student["Ziek"].AsBoolean;

                if (!(isAdmin || Isleeraar))
                {
                    if (leeftijd < 18)
                    {
                        MessageBox.Show("Je moet 18 jaar of ouder zijn om jezelf ziek te melden!", "Niet toegestaan", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    if (ziek)
                    {
                        MessageBox.Show("Je staat al als ziek gemeld.", "Let op", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        return;
                    }
                }

                // Toggle ziek-status als leeraar, anders alleen ziek zetten
                if (Isleeraar)
                {
                    nieuweStatus = !ziek;  // toggelt ziek naar aanwezig of andersom
                }
                else
                {
                    nieuweStatus = true;  // leerling mag zichzelf alleen ziek zetten, niet terug op aanwezig
                }

                var filter = Builders<BsonDocument>.Filter.Eq("Leerling nummer", Leerling);
                var update = Builders<BsonDocument>.Update.Set("Ziek", nieuweStatus);

                leden.UpdateOne(filter, update);

                MessageBox.Show(nieuweStatus ? "Je bent succesvol als ziek gemeld." : "Ziekmelding is verwijderd.", "Succes", MessageBoxButtons.OK, MessageBoxIcon.Information);

                // UI direct updaten
                LoadLeerling(Leerling);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Er is een fout opgetreden: " + ex.Message, "Fout", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }

        private void btnEddit_Click(object sender, EventArgs e)
        {
            if (Isleeraar)
            {

                if (TxtNotietieDocent.ReadOnly)
                {
                    TxtNotietieDocent.ReadOnly = false;
                    // Stap 1: Maak het veld bewerkbaar

                    btnEddit.Text = "Save"; // Verander de knoptekst
                }
                else
                {
                    var update = Builders<BsonDocument>.Update.Combine(

                     Builders<BsonDocument>.Update.Set("Notitie docent", TxtNotietieDocent.Text)

                    );

                    var filter = Builders<BsonDocument>.Filter.Eq("Leerling nummer", Leerling);
                    leden.UpdateMany(filter, update);

                    // Stap 3: Zet het veld weer op ReadOnly
                    TxtNotietieDocent.ReadOnly = true;
                }
            }
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
            if (chkVoorlezen.Checked)
            {
                chkVoorlezen.Text = "Ja";
            }
            else 
            {
                chkVoorlezen.Text = "Nee";
            }
        }

        private void chkExtraTijd_CheckedChanged(object sender, EventArgs e)
        {
            if (chkExtraTijd.Checked)
            {
                chkExtraTijd.Text = "Ja";
            }
            else
            {
                chkExtraTijd.Text = "Nee";
            }
        }
    }
}

