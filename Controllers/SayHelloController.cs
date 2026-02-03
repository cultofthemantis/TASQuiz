using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using TASQuiz.Services;
using TASQuiz.Controllers;
using TASQuiz.Models;

namespace TASQuiz.Services
{
    [ApiController]
    [Route("api/[controller]")]
    public class SayHelloController : ControllerBase
    {
        public readonly SayHelloService _service;

        public SayHelloController(SayHelloService service)
        {
            _service = service;
        }

        [HttpGet]
        public string SayHello(string name)
        {
            return _service.SayHello(name);
        }


        
    }
}