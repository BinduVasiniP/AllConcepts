using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AllConcepts.OOPS.Interfaces
{
    interface ICar
    {
        void Drive();
    }

    interface IBoat
    {
        void Sail();
    }

    // Class implementing two interfaces at once
    class AmphibianVehicle : ICar, IBoat
    {
        public void Drive()
        {
            Console.WriteLine("Driving on road...");
        }

        public void Sail()
        {
            Console.WriteLine("Sailing on water...");
        }
    }

    class MultipleInterfaceDemo
    {
        static void Main()
        {
            AmphibianVehicle av = new AmphibianVehicle();
            av.Drive();
            av.Sail();
        }
    }
}
