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
    public class AskController : ControllerBase
    {
        private readonly AskService _askService;

        public AskController(AskService askService)
        {
            _askService = askService;
        }

        [HttpGet("{your_name}/{wake_time}")]
        public string Ask(string your_name, string wake_time)
        {
            return _askService.Ask(your_name, wake_time);
        }
    }
}
