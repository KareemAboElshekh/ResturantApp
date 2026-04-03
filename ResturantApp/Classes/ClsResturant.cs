using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ResturantApp.Classes
{
    public class ClsResturant : ClsUser ,Interface1<ClsResturant>
    {
        #region proprties
        public string Logo { get; set; } = string.Empty;
        public string TaxCard { get; set; } = string.Empty;
        public string Telephone { get; set; } = string.Empty;
        #endregion

        #region Methods

        public void ApproveOrde()
        {

        }
        public void DeliverOrde()
        {

        }
        public override void ShowOrders()
        {
            Console.WriteLine("sho orders from resturant side");
        } 
        public override void DisplayInfo()
        {
            base.DisplayInfo();
            Console.WriteLine("display info from resturant side");
        }

        public List<ClsResturant> GetAll()
        {
            throw new NotImplementedException();
        }

        public ClsResturant GetById(int id)
        {
            throw new NotImplementedException();
        }

        public bool Add(ClsResturant enitty)
        {
            throw new NotImplementedException();
        }

        public bool Edit(ClsResturant enitty)
        {
            throw new NotImplementedException();
        }

        public bool Delete(int id)
        {
            throw new NotImplementedException();
        }
        #endregion
    }
}
