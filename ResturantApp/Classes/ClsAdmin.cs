using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ResturantApp.Classes
{
    public class ClsAdmin : ClsUser
    {
        #region proprties
        public string JobName { get; set; } = string.Empty;
        
        #endregion

        #region Methods

        public void CancelOrde()
        {

        }
        public void ContactUser()
        {

        }
        public override void ShowOrders()
        {
            Console.WriteLine("sho orders from admin side");
        }
        public override void DisplayInfo()
        {
            Console.WriteLine("display info from admin side");
        }
        #endregion
    }
}
