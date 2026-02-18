
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CSharpDay1
{
    internal class ObjectsReview
    {

    }

    public class Vehicle
    {
        //properties
        public string Make { get; set; }
        public string Model { get; set; }
        public string Year { get; set; }

        //methods
        public Vehicle(string make, string model, string year)
        {
            Make = make;
            Model = model;
            Year = year;
            
        }
    }

    public class Car : Vehicle
    {
        public int NumberOfDoors { get; set; }

        public Car(string make, string model, string year, int numberOfDoors) : base(make, model, year)
        {
            NumberOfDoors = numberOfDoors;
        }

        public void Drive()
        {
                Console.WriteLine($"The {Year} {Make} {Model} is driving.");
        }
    }

    public class Motorcycle : Vehicle
    {
        public bool HasSidecar { get; set; }

        public Motorcycle(string make, string model, string year, bool hasSidecar) : base(make, model, year)
        {
            HasSidecar = hasSidecar;
        }

        public void Drive()
        {
                       Console.WriteLine($"The {Year} {Make} {Model} is popping a wheelie.");
        }
    }

    public interface IDrivable
    {
        void Drive();
    }
    

 

}
