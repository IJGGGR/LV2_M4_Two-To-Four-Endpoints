using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using MyAPI.Services;

namespace MyAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AddController : ControllerBase
    {
        private readonly AddService _addService;

        public AddController(AddService addService)
        {
            _addService = addService;
        }

        [HttpGet("{num_one}/{num_two}")]
        public string Add(double num_one, double num_two)
        {
            return _addService.Add(num_one, num_two);
        }
    }
}
