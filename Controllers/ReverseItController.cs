using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using TASQuiz.Services;

namespace TASQuiz.Services
{
    [ApiController]
    [Route("api/[controller]")]
    public class ReverseItController : ControllerBase
    {
        readonly ReverseItService _service;

        public ReverseItController(ReverseItService service)
        {
            _service = service;
        }

        [HttpGet]
        public string Reverse(string input)
        {
            return _service.Reverse(input);
        }
    }
}