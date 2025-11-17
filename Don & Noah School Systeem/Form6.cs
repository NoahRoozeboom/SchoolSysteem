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
    public partial class frm6 : Form
    {
        private bool IsAdmin;
        private bool isleeraar;
        int lidID = 0;
        private IMongoCollection<BsonDocument> leden;
        public frm6(bool isAdmin, bool Isleeraar, int LidID)
        {
            InitializeComponent();
            ConfigureAutoComplete();
            IsAdmin = isAdmin;
            isleeraar = Isleeraar;
            lidID = LidID;


        }

        private void Form6_Load(object sender, EventArgs e)
        {
            if (IsAdmin) 
            {
                btnCijfersToevoegen.Visible = true;
                btnLeerlingToevoegen.Visible = true;
            }
            else if (isleeraar) 
            {
                btnCijfersToevoegen.Visible = true;
            btnLeerlingToevoegen.Visible = false;
            }
            else
            {
                searchTextBox.Visible = false;
                btnCijfersToevoegen.Visible = false;
                btnLeerlingToevoegen.Visible = false;
            }
        }

        private void flowLayoutPanel1_Paint(object sender, PaintEventArgs e)
        {
            
        }

        private void searchTextBox_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                string zoekterm = searchTextBox.Text.Trim(); // Verwijder overbodige spaties

                var client = new MongoClient("mongodb+srv://Noah:WachtWoord123@registratie.x2oxh.mongodb.net/?retryWrites=true&w=majority&appName=Cluster0");

                var database = client.GetDatabase("Registratie");
                leden = database.GetCollection<BsonDocument>("Leerlingen");

                var filter = Builders<BsonDocument>.Filter.Regex("Gebruiksnaam", new BsonRegularExpression(zoekterm, "i"));
                var lid = leden.Find(filter).FirstOrDefault();

                if (lid != null)
                {
                    lidID = lid.Contains("Leerling nummer") ? lid["Leerling nummer"].AsInt32 : -1;
                
                }
                else
                {
                    MessageBox.Show("Persoon niet gevonden: " + zoekterm);
                }
            }
        }
        private void ConfigureAutoComplete()
        {
            // Maak een verbinding met de MongoDB-database
            var client = new MongoClient("mongodb+srv://Noah:WachtWoord123@registratie.x2oxh.mongodb.net/?retryWrites=true&w=majority&appName=Cluster0");
            var database = client.GetDatabase("Registratie");

            // Lijst met collecties en bijbehorende veldnamen
            var collecties = new Dictionary<string, List<string>>
            {
                { "Leerlingen", new List<string> { "Gebruiksnaam" } },
            };

            // Maak een lijst met suggesties
            AutoCompleteStringCollection suggesties = new AutoCompleteStringCollection();

            foreach (var collectie in collecties)
            {
                var collection = database.GetCollection<BsonDocument>(collectie.Key);

                // Haal de gegevens op uit de collectie
                var filter = Builders<BsonDocument>.Filter.Empty;
                var result = collection.Find(filter).ToList();

                foreach (var document in result)
                {
                    foreach (var veld in collectie.Value)
                    {
                        if (document.Contains(veld))
                        {
                            suggesties.Add(document[veld].AsString); // Gebruik de veldnaam uit de lijst
                        }
                    }
                }
            }

            // Stel de eigenschappen van de TextBox in
            searchTextBox.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
            searchTextBox.AutoCompleteSource = AutoCompleteSource.CustomSource;
            searchTextBox.AutoCompleteCustomSource = suggesties;
            searchTextBox.Refresh();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (lidID <= 0) 
            {
                MessageBox.Show("U heeft nog geen leerling gezocht in de zoekbalk");
            }
            else
            {
                if (IsAdmin)
                {
                    flowLayoutPanel1.Controls.Clear();
                    frm3 form3 = new frm3(lidID, isleeraar, IsAdmin);
                    form3.TopLevel = false;
                    flowLayoutPanel1.Controls.Add(form3);
                    form3.Show();
                }
                else
                {
                    flowLayoutPanel1.Controls.Clear(); 
                    frm8 form8 = new frm8(lidID, isleeraar, IsAdmin);
                    form8.TopLevel = false;
                    flowLayoutPanel1.Controls.Add(form8);
                    form8.Show();
                }
            }
         
            
        }

        private void button2_Click(object sender, EventArgs e)
        {
            flowLayoutPanel1.Controls.Clear();
            frm4 form4 = new frm4(lidID);
            form4.TopLevel = false;
            flowLayoutPanel1.Controls.Add(form4);
            form4.Show();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            flowLayoutPanel1.Controls.Clear();
            frm5 form5 = new frm5(lidID);
            form5.TopLevel = false;
            flowLayoutPanel1.Controls.Add(form5);
            form5.Show();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            flowLayoutPanel1.Controls.Clear();
            frm7 form7 = new frm7();
            form7.TopLevel = false;
            flowLayoutPanel1.Controls.Add(form7);
            form7.Show();
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnUitloggen_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
