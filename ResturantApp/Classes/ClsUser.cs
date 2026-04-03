using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ResturantApp.Classes
{
    public abstract class ClsUser
    {
        #region Proprties
        public int UserId { get; set; }
        public string UserName { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Phone { get; set; } = string.Empty;
        public string City { get; set; } = string.Empty;
        public double Location { get; set; }
        #endregion
        #region Methods
        public ClsUser()
        {

        }
        public ClsUser(string userName, string email, string phon)
        {
            UserName = userName;
            Email = email;  
            Phone = phon;   

        }
        public bool Login(string username, string password)
        {
            return true;
        }
        public abstract void ShowOrders();
   
        public virtual void DisplayInfo()
        {
            Console.WriteLine($"user name {UserName} email {Email} Phone {Phone}");
        }

        #endregion
    }
}
