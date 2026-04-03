using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ResturantApp.Classes
{
    public class ClsClient : ClsUser , Interface1<ClsClient>
    {
        #region proprties
        public int FlatNo { get; set; }
        public int FloorNo { get; set; }
        public string SecondPhone { get; set; }
        public double DelivryLocation { get; set; }
        public ClsClient(int flatNo, int floorNo, string secondPhone, double delivryLocation
            ,string userame, string email, string telephon) 
           
            : base (userame, email , telephon)
           
        {
            FlatNo = flatNo;
            FloorNo = floorNo;
            SecondPhone = secondPhone;
            DelivryLocation = delivryLocation;
        }
        #endregion
        #region Methods
        public void SendOrde()
        {

        }
        public void ReceiveOrde()
        {

        }
        public override void ShowOrders()
        {

        }
        public override void DisplayInfo()
        {
            base.DisplayInfo();
            Console.WriteLine($" flat number {FlatNo} floor number {FloorNo} Second Phone {SecondPhone}");
        }

        public List<ClsClient> GetAll()
        {
            throw new NotImplementedException();
        }

        public ClsClient GetById(int id)
        {
            throw new NotImplementedException();
        }

        public bool Add(ClsClient enitty)
        {
            throw new NotImplementedException();
        }

        public bool Edit(ClsClient enitty)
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
