using System;
using System.Collections.Generic;
using System.Linq;
using AM.ApplicationCore.Domain;
using System.Text;
using System.Threading.Tasks;

namespace AM.ApplicationCore.Interfaces
{
    public interface IServicePlane:IService<Plane>
    {
        //public void Add(Plane P);
        //public void Save();

        //public IList<Plane> GetAll();
        public IList<Passenger> GetPassengers(Plane plane);
        public IEnumerable<IGrouping<int, Flight>> GetFlights(int n);
        public bool IsAvailablePlane(Flight flight,int n);
        public void DeletePlanes();

        public int GetFlightNbre(Plane plane);
    }
}
