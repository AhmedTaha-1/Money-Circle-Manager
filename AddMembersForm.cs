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
    
    public partial class AddMembersForm : Form
    {
        Association currentAssoc;
        int currentMemberIndex = 0;
        
        public AddMembersForm(Association incomingAssoc)
        {
            InitializeComponent();
            this.currentAssoc = incomingAssoc;
            lblMemOrder.Text = (currentMemberIndex +1).ToString() + " : رقم العضو تضيف الآن أنت";


        }

        private void AddMember_Click(object sender, EventArgs e)
        {
           
        }

        private void button1_Click(object sender, EventArgs e)
        {
            
        }

        private void button1_Click_1(object sender, EventArgs e)
        {
            DateTime PayoutDate = currentAssoc.startDate.AddMonths((int)numTurn.Value);
            if (currentMemberIndex < currentAssoc.numberOfMembers)
            {
                currentAssoc.Members[currentMemberIndex] = new Member(txtMemberName.Text, txtMemberPhone.Text, (int)numTurn.Value, PayoutDate);

                dgvMembers.DataSource = null;
                dgvMembers.DataSource = currentAssoc.Members;

                currentMemberIndex++;
                txtMemberName.Clear();
                txtMemberPhone.Clear();
                numTurn.Value = 1;
                txtMemberName.Focus();
                lblMemOrder.Text = (currentMemberIndex + 1).ToString() + " : رقم العضو تضيف الآن أنت";


                if (currentMemberIndex == currentAssoc.numberOfMembers)
                {
                    MessageBox.Show("تمت إضافة جميع الأعضاء بنجاح!");
                    this.Close();
                }
            }
        }
    }
}
