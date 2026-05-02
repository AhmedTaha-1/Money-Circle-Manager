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
    public partial class CreateAssocForm : Form
    {
        public CreateAssocForm()
        {
            InitializeComponent();
        }

        private void btnCreateAndGo_Click(object sender, EventArgs e)
        {
            string name = AssName.Text;                               
            int numMem = (int)numMembers.Value;
            double mAmount = double.Parse(Amount.Text);
            DateTime startDate = DateTimePicker.Value;
            Association newAssoc = new Association(name, numMem, mAmount , startDate);  // خدت المتغيرات اللي فوق دي عشان اعمل بيها اوبجيكت جمعيه جديد
            Form1.AllAssociations.Add(newAssoc);                        // ببعت الاوبجيكت بتاع الجمعيه لليست بتاع كل الجمعيات
            AddMembersForm membersForm = new AddMembersForm(newAssoc);  // ده واللي تحته عشان يقفل فورم اضافه الجمعية ويفتح اضافة الأعضاء وبعتله كمان الاوبجكت بتاع الجمعية اللي عملناها دي
            membersForm.ShowDialog();
            this.Close();


        }
    }
}
