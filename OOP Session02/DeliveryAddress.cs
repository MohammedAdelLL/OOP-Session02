using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace C__OOP1
{
    public struct DeliveryAddress
    {
        public string City { get; set; }
        public string Street { get; set; }
        public int BuildingNumber { get; set; }
        public DeliveryAddress(string city,string street,int buildingnumber)
        {
            City = city;
            Street = street;
            BuildingNumber = buildingnumber;
        }

        public string GetFullAddress()
        {

            return $"Your Adress is : \nCity : {City} \nStreet : {Street} \nBuildingNumber : {BuildingNumber}";
        }
    }
}
