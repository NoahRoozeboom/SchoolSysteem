using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using MongoDB.Bson;
using MongoDB.Driver;

namespace Don___Noah_School_Systeem
{
    public partial class frm7 : Form
    {
        private IMongoCollection<BsonDocument> leden;
        public frm7()
        {
            InitializeComponent();
            var client = new MongoClient("mongodb+srv://Noah:WachtWoord123@registratie.x2oxh.mongodb.net/?retryWrites=true&w=majority&appName=Cluster0");
            var database = client.GetDatabase("Registratie");
            leden = database.GetCollection<BsonDocument>("Leerlingen");
        }

        private void Form7_Load(object sender, EventArgs e)
        {

        }

        private void btnStudentToevoegen_Click(object sender, EventArgs e)
        {
            string name = txtNaam.Text;
            int Leerlingnummer = Convert.ToInt32(txtLeerlingnummer.Text);
            string klas = txtKlas.Text;
            string oudermail = txtOudermail.Text;
            string schoolmail = txtSchoolMail.Text;
            string verjaardagText = txtVerjaardag.Text;
            string Woonplaats = txtWoonplaats.Text;
            bool extratijd = chkExtratijd.Checked;
            bool voorlezen = chkVoorlezen.Checked;
            string notitiedocent = txtNotitiedocent.Text;
            string wachtwoord = txtWachtwoord.Text;
            bool ziek = false;

            DateTime verjaardag;
            if (DateTime.TryParseExact(verjaardagText, "dd-MM-yyyy",
               System.Globalization.CultureInfo.InvariantCulture,
               System.Globalization.DateTimeStyles.None,
               out verjaardag))
              {
                // ✅ Gelukt, je kunt nu verjaardag opslaan in MongoDB
                var doc = new BsonDocument
                {
                      { "Gebruiksnaam", name },
                      { "Wachtwoord", wachtwoord },
                      { "Leerling nummer", Leerlingnummer },
                      { "Klas naam", klas },
                      { "Ouder mail", oudermail },
                      { "School mail", schoolmail },
                      { "Verjaardag", verjaardag },
                      { "Woonplaats straat", Woonplaats },
                      { "extra tijd", extratijd },
                      { "voorlezen", voorlezen },
                       { "Ziek", ziek },
                      { "Notitie docent", notitiedocent },
                };
                leden.InsertOne(doc);
                MessageBox.Show("Student succesvol toegevoegd");
            }
            else
            {
                // ❌ Ongeldig formaat
                MessageBox.Show("Voer de verjaardag in als dd-MM-yyyy (bijvoorbeeld: 05-02-2010).");
            }
        }

        private void chkExtratijd_CheckedChanged(object sender, EventArgs e)
        {
            if (chkExtratijd.Checked) 
            {
                chkExtratijd.Text = "Ja";
            }
            else
            {
                chkExtratijd.Text = "Nee";
            }
        }

        private void chkVoorlezen_CheckedChanged(object sender, EventArgs e)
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
    }
}
