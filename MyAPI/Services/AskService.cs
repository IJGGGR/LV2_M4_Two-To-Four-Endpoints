using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace MyAPI.Services
{
    public class AskService
    {
        public string Ask(string one, string two)
        {
            return $"Your name is {one} and you woke up at {two}.";
        }
    }
}
