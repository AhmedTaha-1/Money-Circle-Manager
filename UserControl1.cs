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
    public partial class AssociationCard : UserControl
    {
        // مكان بنشيل فيه بيانات الجمعية الخاصة بالكارت ده بس
        public Association MyAssoc;   // وعملناه كده عشان هو هيشيل محتويات جمعيه معموله اصلا يعني مش هكتب نيو واخليه يعمل اوبجيكت جديد كانها جمعيه جديديه 
        public void UpdateCardData(Association assoc)
        {
            this.MyAssoc = assoc; // بنسيف الجمعية جوه الكارت

            // بنخلي الكلام اللي في الـ Labels يتغير حسب بيانات الجمعية
            lblAssocName.Text = assoc.AssociationName + " جمعيـــــــة ";
            lblNumOfMem.Text = assoc.numberOfMembers.ToString();
            lblmemAmount.Text = assoc.Amount.ToString();
            lblEndDate.Text = assoc.endDate.ToString("d");
            
            
        }
        public AssociationCard()
        {
            InitializeComponent();
        }

        private void guna2Button1_Click(object sender, EventArgs e)
        {

        }

        private void guna2Button6_Click(object sender, EventArgs e)
        {
            Details detailsFrm = new Details(MyAssoc);
            detailsFrm.ShowDialog();

        }

        private void lblAssocName_Click(object sender, EventArgs e)
        {

        }

        public void btnDeleteControl_Click(object sender, EventArgs e)
        {
            
            
        }

        private void guna2Button1_Click_1(object sender, EventArgs e)
        {
            // 1. بنفتح صندوق رسالة (MessageBox) وبناخد رده في متغير اسمه result
            DialogResult result = MessageBox.Show("هل أنت متأكد من حذف هذه الجمعية؟", "تأكيد الحذف", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

            // 2. بنشوف المستخدم ضغط على إيه.. لو ضغط "نعم" (Yes) نبدأ عملية المسح
            if (result == DialogResult.Yes)
            {
                // 3. بنعرف مين "الأب" اللي شايل الكارت ده (البانل الكبير)
                Control parentContainer = this.Parent;

                // 4. بنقول للأب: امسح الكارت ده (this) من شنطة عيالك
                parentContainer.Controls.Remove(this);

                // 5. بنقول للكارت: اتمسح خالص من ذاكرة الجهاز عشان توفر مساحة
                this.Dispose();

                // 6. رسالة اختيارية تقول للمستخدم إن المهمة تمت بنجاح
                MessageBox.Show("تم الحذف بنجاح", "تم");
            }
        }
    }
}
