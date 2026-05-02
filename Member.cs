using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Money_Circle_Manager
{
 
   public class Member
   {
       public string Name { get; set; }
        public string Phone { get; set; }
        public int Turn { get; set; }
        public DateTime PaoutDate { get; set; }
       public bool HasPaid { get; set; }
        public Member(string name, string phone , int turn ,DateTime PayoutDate)
        {
            this.Name = name;
            this.Phone = phone;
            this.Turn = turn;
            this.PaoutDate = PayoutDate;
            this.HasPaid = false;
        }
    }
 
}
