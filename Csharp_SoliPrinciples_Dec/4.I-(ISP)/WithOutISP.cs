using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SolidPrinciples_WithoutISP_4
{
    interface IRestaurant
    {
        void Cook();
        void ManageAccounts();
        void CleanTables();
    }
                    //here chef is forced to implement all methods of irestaurat interfaceeven though it is not related to chef
    class Chef : IRestaurant
    {
        //Bad
        public void CleanTables()
        {
            throw new NotImplementedException();
        }

        //Good
        public void Cook()
        {
            throw new NotImplementedException();
        }


        //Bad
        public void ManageAccounts()
        {
            throw new NotImplementedException();
        }
    }

}