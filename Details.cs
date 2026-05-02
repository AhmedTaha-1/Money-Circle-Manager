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
    public partial class Details : Form
    {
        public Details(Association currentAssoc)
        {
            InitializeComponent();
            lblAssocName.Text =currentAssoc.AssociationName + " جمعيـــــــــــــــة ";
            lblNumOfMem.Text = currentAssoc.numberOfMembers.ToString();
            lblMemAmount.Text = currentAssoc.Amount.ToString();
            lblStartDate.Text = currentAssoc.startDate.ToString("d");
            lblAssocPer.Text = currentAssoc.numberOfMembers.ToString() ;
            lblMonReq.Text = (currentAssoc.Amount/currentAssoc.numberOfMembers).ToString();
            lblEndDate.Text = currentAssoc.startDate.AddMonths(currentAssoc.numberOfMembers).ToString("d");
            dgvMembers.DataSource = currentAssoc.Members.OrderBy(m=>m.Turn).ToList();

            
            foreach (Member member in currentAssoc.Members)
            {
                DateTime end = member.PaoutDate;

                DateTime start = end.AddMonths(-1);

                if (DateTime.Today >= start && DateTime.Today < end)
                {
                    lblCurrentPayer.Text = member.Name + " : علي القبض دور  ";
                    break; 
                }
                else
                {
                    lblCurrentPayer.Text = "حالياً أحد يوجد لا";
                }
            }

        }
    }
}
