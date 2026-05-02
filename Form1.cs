using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Money_Circle_Manager
{
    public partial class Form1 : Form
    {
        public static List<Association> AllAssociations = new List<Association>();

        public void RefreshDashboard()
        {
            flowLayoutPanel1.Controls.Clear();

            foreach (Association assoc in AllAssociations)
            {
                AssociationCard card = new AssociationCard();
                card.UpdateCardData(assoc);
                flowLayoutPanel1.Controls.Add(card); 
            }
        }
        
        public Form1()
        {
            InitializeComponent();
        }

        private void guna2Button1_Click(object sender, EventArgs e)  // ده زرار اضافه الجمعيات اللي في أول صفحة
        {
            CreateAssocForm frm = new CreateAssocForm();
            frm.ShowDialog();
            RefreshDashboard();
        }

        private void flowLayoutPanel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void guna2Button7_Click(object sender, EventArgs e)
        {
            Develpments frm = new Develpments();
            frm.ShowDialog();
        }

        private void guna2Button2_Click(object sender, EventArgs e)
        {
            About frm = new About();
            frm.ShowDialog();
        }

        private void guna2ToggleSwitch1_CheckedChanged(object sender, EventArgs e)
        {
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void guna2Button4_Click(object sender, EventArgs e)
        {
            Settings frm = new Settings();
            frm.ShowDialog();
        }

        private void guna2Button5_Click(object sender, EventArgs e)
        {
            Reports frm = new Reports();
            frm.ShowDialog();
        }

        private void guna2Button3_Click(object sender, EventArgs e)
        {
            Reports frm = new Reports();  
            frm.ShowDialog();
        }

        private void guna2HtmlLabel3_Click(object sender, EventArgs e)
        {
        }
    }
}
