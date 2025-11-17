using System;
using System.Linq;
using System.Windows.Forms;
using MongoDB.Bson;
using MongoDB.Driver;

namespace Don___Noah_School_Systeem
{
    public partial class frm4 : Form
    {
        private int LeerlingNummer;
        private IMongoCollection<BsonDocument> Cijfers;

        public frm4(int lidID)
        {
            InitializeComponent();
            LeerlingNummer = lidID;

            var client = new MongoClient("mongodb+srv://Noah:WachtWoord123@registratie.x2oxh.mongodb.net/?retryWrites=true&w=majority&appName=Cluster0");
            var database = client.GetDatabase("Registratie");
            Cijfers = database.GetCollection<BsonDocument>("Cijfers");

        }

        private void frm4_Load(object sender, EventArgs e)
        {
            LoadCijfers();
        }

        public void LoadCijfers()
        {
            try
            {
                var filter = Builders<BsonDocument>.Filter.Eq("Leerling nummer", LeerlingNummer);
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
                                lblVak1.Text = vak;
                                lblCijfers1.Text = cijferText;
                                break;
                            case 1:
                                lblVak2.Text = vak;
                                lblCijfers2.Text = cijferText;
                                break;
                            case 2:
                                lblVak3.Text = vak;
                                lblCijfers3.Text = cijferText;
                                break;
                            case 3:
                                lblVak4.Text = vak;
                                lblCijfers4.Text = cijferText;
                                break;
                            case 4:
                                lblVak5.Text = vak;
                                lblCijfers5.Text = cijferText;
                                break;
                            case 5:
                                lblVak6.Text = vak;
                                lblCijfers6.Text = cijferText;
                                break;
                            case 7:
                                lblVak8.Text = vak;
                                lblCijfers8.Text = cijferText;
                                break;
                            case 8:
                                lblVak9.Text = vak;
                                lblCijfers9.Text = cijferText;
                                break;
                            case 9:
                                lblVak10.Text = vak;
                                lblCijfers10.Text = cijferText;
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


        private void btnCijfertoevoegen_Click(object sender, EventArgs e)
        {
            // Functie nog niet geïmplementeerd
            frm5 cijferToevoegen = new frm5(LeerlingNummer);
            cijferToevoegen.Show();
        }

        private void lblCijfers5_Click(object sender, EventArgs e)
        {

        }
    }
}
