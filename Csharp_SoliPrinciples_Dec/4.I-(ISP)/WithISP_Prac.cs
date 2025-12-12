using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Csharp_SoliPrinciples_Dec._4.I__ISP_
{
    public interface IWork
    {
        void Work();
    }

    public interface IEat
    {
        void Eat();
    }

    public interface ISleep
    {
        void Sleep();
    }

    public class HumanWorker : IWork, IEat, ISleep
    {
        public void Work()
        {
            Console.WriteLine("Human working");
        }
        public void Eat() {


            Console.WriteLine("Human eating");
        }
        public void Sleep()
        {
            Console.WriteLine("Human sleeping");
        }
    }

    

    public class RobotWorker : IWork     //Here robot class is not forced to iplement eat and sleep methods
    {
        public void Work() { Console.WriteLine("Robot working"); }
    }


}
