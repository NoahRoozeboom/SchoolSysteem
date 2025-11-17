using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics.Eventing.Reader;
using System.Drawing;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using MongoDB.Bson;
using MongoDB.Driver;

namespace Don___Noah_School_Systeem
{
    public partial class frm3 : Form
    {
        private IMongoCollection<BsonDocument> leden;
        private IMongoCollection<BsonDocument> Admins;
        private IMongoCollection<BsonDocument> cijfers;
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
        string straat;
        string oudermail;
        string notitie;
        bool extratijd;
        bool voorlezen;
        string wachtwoord;
        public frm3(int lidID, bool isleeraar, bool IsAdmin)
        {
            Leerling = lidID;
            InitializeComponent();
            var client = new MongoClient("mongodb+srv://Noah:WachtWoord123@registratie.x2oxh.mongodb.net/?retryWrites=true&w=majority&appName=Cluster0");
            var database = client.GetDatabase("Registratie");
            leden = database.GetCollection<BsonDocument>("Leerlingen");
            Admins = database.GetCollection<BsonDocument>("Admins");
            cijfers = database.GetCollection<BsonDocument>("Cijfers");

            isAdmin = IsAdmin;
            Isleeraar = isleeraar;


        }

        private void frm3_Load(object sender, EventArgs e)
        {
            LoadLeerling(Leerling);
            if (isAdmin)
            {
                btnVerwijder.Visible = true;

            }
            else
            {
                btnVerwijder.Visible = false;
                btnEdit.Visible = false;
            }


            DateTime geboortedatum = student["Verjaardag"].ToUniversalTime(); // Zorg dat het een DateTime is
            leeftijd = BerekenLeeftijd(geboortedatum);

            if (leeftijd >= 18)
            {
                btnZiek.Visible = true;
            }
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
            straat = student["Woonplaats straat"].AsString;
            txtWoonplaats.Text = straat;
            oudermail = student["Ouder mail"].AsString;
            txtOuderMail.Text = oudermail;
            notitie = student["Notitie docent"].AsString;
            txtNotitieDocent.Text = notitie;
            extratijd = student["extra tijd"].AsBoolean;
            chkExtraTijd.Checked = extratijd;
            voorlezen = student["voorlezen"].AsBoolean;
            chkVoorlezen.Checked = voorlezen;
            wachtwoord = student["Wachtwoord"].AsString;
            txtWachtwoord.Text = wachtwoord;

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


        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (isAdmin)
            {
                if (txtNaam.ReadOnly)
                {
                    // Stap 1: Maak het veld bewerkbaar
                    txtNaam.ReadOnly = false;
                    txtKlas.ReadOnly = false;
                    txtSchoolMail.ReadOnly = false;
                    txtWoonplaats.ReadOnly = false;
                    txtOuderMail.ReadOnly = false;
                    txtNotitieDocent.ReadOnly = false;
                    chkExtraTijd.Enabled = true;
                    chkVoorlezen.Enabled = true;
                    txtWachtwoord.ReadOnly = false;
                    btnEdit.Text = "Save"; // Verander de knoptekst
                }
                else
                {
                    var update = Builders<BsonDocument>.Update.Combine(
                     Builders<BsonDocument>.Update.Set("Gebruiksnaam", txtNaam.Text),
                     Builders<BsonDocument>.Update.Set("Klas naam", txtKlas.Text),
                     Builders<BsonDocument>.Update.Set("School mail", txtSchoolMail.Text),
                     Builders<BsonDocument>.Update.Set("Woonplaats straat", txtWoonplaats.Text),
                     Builders<BsonDocument>.Update.Set("Ouder mail", txtOuderMail.Text),
                     Builders<BsonDocument>.Update.Set("Notitie docent", txtNotitieDocent.Text),
                     Builders<BsonDocument>.Update.Set("extra tijd", chkExtraTijd.Checked),
                     Builders<BsonDocument>.Update.Set("voorlezen", chkVoorlezen.Checked),
                     Builders<BsonDocument>.Update.Set("Wachtwoord", txtWachtwoord.Text)
                    );

                    var filter = Builders<BsonDocument>.Filter.Eq("Leerling nummer", Leerling);
                    leden.UpdateMany(filter, update);

                    // Stap 3: Zet het veld weer op ReadOnly
                    txtNaam.ReadOnly = true;
                    txtKlas.ReadOnly = true;
                    txtSchoolMail.ReadOnly = true;
                    txtWoonplaats.ReadOnly = true;
                    txtOuderMail.ReadOnly = true;
                    txtNotitieDocent.ReadOnly = true;
                    chkExtraTijd.Enabled = false;
                    chkVoorlezen.Enabled = false;
                    txtWachtwoord.ReadOnly = true;
                    btnEdit.Text = "Edit"; // Verander knoptekst terug
                }
            }
            else
            {
                btnEdit.Text = "Cijfers";
                frm4 Leerlingcijfer = new frm4(Leerling);
                Leerlingcijfer.Show();
            }

        }



        private void button2_Click(object sender, EventArgs e)
        {
            var confirmResult = MessageBox.Show("Weet je zeker dat je deze leerling wilt verwijderen?",
                                       "Bevestig Verwijdering",
                                       MessageBoxButtons.YesNo,
                                       MessageBoxIcon.Warning);

            if (confirmResult == DialogResult.Yes)
            {
                var filter = Builders<BsonDocument>.Filter.Eq("Leerling nummer", Leerling);

                // Verwijder leerlinggegevens
                var result = leden.DeleteOne(filter);

                // Verwijder ook bijbehorende cijfers
                var cijfersResult = cijfers.DeleteOne(filter);

                if (result.DeletedCount > 0)
                {
                    MessageBox.Show("Leerling en bijbehorende cijfers succesvol verwijderd.", "Succes", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    this.Close(); // Sluit het formulier na verwijderen
                }
                else
                {
                    MessageBox.Show("Leerling niet gevonden of kon niet worden verwijderd.", "Fout", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            frm4 Leerlingcijfer = new frm4(Leerling);
            Leerlingcijfer.Show();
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

                if (!isAdmin)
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

                // Toggle ziek-status als admin, anders alleen ziek zetten
                nieuweStatus = isAdmin ? !ziek : true;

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

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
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

        private void checkBox2_CheckedChanged(object sender, EventArgs e)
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

        private void txtWachtwoord_Click(object sender, EventArgs e)
        {
            if (txtWachtwoord.UseSystemPasswordChar) 
            {
                txtWachtwoord.UseSystemPasswordChar = false;
            }
            else
            {
                txtWachtwoord.UseSystemPasswordChar = true;
            }
            
        }
    }
}
