using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Don___Noah_School_Systeem
{
    public partial class HomeScreen : Form
    {
        private bool IsAdmin;
        public HomeScreen(bool isAdmin)
        {
            InitializeComponent();
            IsAdmin = isAdmin;
        }

        private void HomeScreen_Load(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            frm2 zoekScherm = new frm2(IsAdmin); // Pass the required argument
            LoadFormInPanel(zoekScherm);
        }

         private void LoadFormInPanel(Form form)
         {
            panel1.Controls.Clear();

             form.TopLevel = false;

             form.FormBorderStyle = FormBorderStyle.None;
             form.Dock = DockStyle.Fill;

            panel1.Controls.Add(form);

             form.Show();
         }
            
        /*

         private void button1_Click(object sender, EventArgs e)
         {
             frm2 zoekScherm = new frm2(IsAdmin); // Pass the required argument
             LoadFormInPanel(zoekScherm);
         }
         */
    }
}
