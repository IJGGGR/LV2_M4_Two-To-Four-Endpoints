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
    public class CompareController : ControllerBase
    {
        private readonly CompareService _compareService;

        public CompareController(CompareService compareService)
        {
            _compareService = compareService;
        }

        [HttpGet("{num_one}/{num_two}")]
        public string Compare(double num_one, double num_two)
        {
            return _compareService.Compare(num_one, num_two);
        }
    }
}
