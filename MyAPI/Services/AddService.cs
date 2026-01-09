using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace MyAPI.Services
{
    public class AddService
    {
        public string Add(double one, double two)
        {
            return $"The sum of {one} and {two} is {one + two}.";
        }
    }
}
