using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace MyAPI.Services
{
    public class CompareService
    {
        public string Compare(double one, double two)
        {
            if (one > two)
            {
                return $"{one} is greater than {two}.\n{two} is less than {one}.";
            }
            else if (one < two)
            {
                return $"{one} is less than {two}.\n{two} is greater than {one}.";
            }
            else if (one == two)
            {
                return $"{one} is equal to {two}.\n{two} is equal to {one}.";
            }
            return "";
        }
    }
}
