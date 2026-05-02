using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Money_Circle_Manager
{
   
   
      public class Association
      {
          
          public Member[] Members;

          public string AssociationName { get; set; } 
          public double Amount { get; set; }    
        
        public int numberOfMembers { get; set; }
        public DateTime startDate { get; set; }
        public DateTime endDate { get; set; }


          public Association(string name, int numberOfMembers , double amount , DateTime startDate)
          {
              this.AssociationName = name;
            this .Amount = amount;
            this.startDate = startDate;
            this.numberOfMembers = numberOfMembers;
              this.Members = new Member[numberOfMembers];
            this.endDate = startDate.AddMonths(numberOfMembers);

        }
    }
   
}
