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
    public partial class frm5 : Form
    {
        private Dictionary<string, string> origineleVakNamen = new Dictionary<string, string>();

        private IMongoCollection<BsonDocument> Cijfers;
        private int leerlingNummer;
        public frm5(int LeerlingNummer)
        {
            InitializeComponent();
            var client = new MongoClient("mongodb+srv://Noah:WachtWoord123@registratie.x2oxh.mongodb.net/?retryWrites=true&w=majority&appName=Cluster0");
            var database = client.GetDatabase("Registratie");
            Cijfers = database.GetCollection<BsonDocument>("Cijfers");
            leerlingNummer = LeerlingNummer;

        }
        private void Form5_Load(object sender, EventArgs e)
        {
            LoadCijfers();
        }
        private void label1_Click(object sender, EventArgs e)
        {

        }

        public void LoadCijfers()
        {
            try
            {
                var filter = Builders<BsonDocument>.Filter.Eq("Leerling nummer", leerlingNummer);
                var cijferDocument = Cijfers.Find(filter).FirstOrDefault();

                if (cijferDocument != null)
                {
                    var vakVelden = cijferDocument.Names
                        .Where(v => v != "_id" && v != "Leerling nummer" && v != "Leerling")
                        .Take(10) // Maximaal 3 vakken
                        .ToList();

                    for (int i = 0; i < vakVelden.Count; i++)
                    {
                        var vak = vakVelden[i];
                        var cijfers = cijferDocument[vak].AsBsonArray
                            .Select(c => Convert.ToDouble(c).ToString("0.0"))
                            .ToArray();
                        var cijferText = string.Join(" - ", cijfers);

                        // Dynamisch de juiste labels instellen
                        switch (i)
                        {
                            case 0:
                                txtVak1.Text = vak;
                                txtCijfers1.Text = cijferText;
                                origineleVakNamen["txtVak1"] = vak;
                                break;
                            case 1:
                                txtVak2.Text = vak;
                                txtCijfers2.Text = cijferText;
                                origineleVakNamen["txtVak2"] = vak;
                                break;
                            case 2:
                                txtVak3.Text = vak;
                                txtCijfers3.Text = cijferText;
                                origineleVakNamen["txtVak3"] = vak;
                                break;
                            case 3:
                                txtVak4.Text = vak;
                                txtCijfers4.Text = cijferText;
                                origineleVakNamen["txtVak4"] = vak;
                                break;
                            case 4:
                                txtVak5.Text = vak;
                                txtCijfers5.Text = cijferText;
                                origineleVakNamen["txtVak5"] = vak;
                                break;
                            case 5:
                                txtVak6.Text = vak;
                                txtCijfers6.Text = cijferText;
                                origineleVakNamen["txtVak6"] = vak;
                                break;
                            case 7:
                                txtVak8.Text = vak;
                                txtCijfers8.Text = cijferText;
                                origineleVakNamen["txtVak8"] = vak;
                                break;
                            case 8:
                                txtVak9.Text = vak;
                                txtCijfers9.Text = cijferText;
                                origineleVakNamen["txtVak9"] = vak;
                                break;
                            case 9:
                                txtVak10.Text = vak;
                                txtCijfers10.Text = cijferText;
                                origineleVakNamen["txtVak10"] = vak;
                                break;
                        }
                    }
                }
                else
                {
                    MessageBox.Show("Geen cijfers gevonden voor deze leerling.", "Niet gevonden", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Er is een fout opgetreden:\n" + ex.Message, "Fout", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnsave_Click(object sender, EventArgs e)
        {
            try
            {
                var filter = Builders<BsonDocument>.Filter.Eq("Leerling nummer", leerlingNummer);

                // Verzamel alleen geldige updates
                var updates = new List<UpdateDefinition<BsonDocument>>();

                VoegVakUpdateToe(updates, "txtVak1", "txtCijfers1");
                VoegVakUpdateToe(updates, "txtVak2", "txtCijfers2");
                VoegVakUpdateToe(updates, "txtVak3", "txtCijfers3");
                VoegVakUpdateToe(updates, "txtVak4", "txtCijfers4");
                VoegVakUpdateToe(updates, "txtVak5", "txtCijfers5");
                VoegVakUpdateToe(updates, "txtVak6", "txtCijfers6");
                VoegVakUpdateToe(updates, "txtVak8", "txtCijfers8");
                VoegVakUpdateToe(updates, "txtVak9", "txtCijfers9");
                VoegVakUpdateToe(updates, "txtVak10", "txtCijfers10");

                if (updates.Count == 0)
                {
                    MessageBox.Show("Geen geldige cijfers om op te slaan.", "Let op", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                var combinedUpdate = Builders<BsonDocument>.Update.Combine(updates);
                Cijfers.UpdateOne(filter, combinedUpdate, new UpdateOptions { IsUpsert = true });

                MessageBox.Show("Cijfers zijn succesvol opgeslagen!", "Succes", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Fout bij opslaan:\n" + ex.Message, "Fout", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void VoegVakUpdateToe(List<UpdateDefinition<BsonDocument>> updates, string vakTextBoxNaam, string cijfersTextBoxNaam)
        {
            TextBox vakBox = Controls.Find(vakTextBoxNaam, true).FirstOrDefault() as TextBox;
            TextBox cijfersBox = Controls.Find(cijfersTextBoxNaam, true).FirstOrDefault() as TextBox;

            if (vakBox == null || cijfersBox == null) return;

            string vakNaam = vakBox.Text.Trim();

            // Als vaknaam leeg is: vak verwijderen
            if (string.IsNullOrEmpty(vakNaam))
            {
                if (origineleVakNamen.TryGetValue(vakTextBoxNaam, out string oudeVakNaam) && !string.IsNullOrEmpty(oudeVakNaam))
                {
                    updates.Add(Builders<BsonDocument>.Update.Unset(oudeVakNaam));
                }
                return;
            }

            // Cijfers splitsen
            var cijfersString = cijfersBox.Text.Split(new[] { '-' }, StringSplitOptions.RemoveEmptyEntries);
            var cijfers = new BsonArray();

            foreach (var c in cijfersString)
            {
                if (double.TryParse(c.Trim(), out double cijfer))
                {
                    cijfers.Add(cijfer);
                }
            }

            if (cijfers.Count == 0)
            {
                // Als vaknaam is ingevuld maar géén cijfers → verwijder het vak
                updates.Add(Builders<BsonDocument>.Update.Unset(vakNaam));
            }
            else
            {
                // Gewoon bijwerken
                updates.Add(Builders<BsonDocument>.Update.Set(vakNaam, cijfers));
            }
        }

    }
}
