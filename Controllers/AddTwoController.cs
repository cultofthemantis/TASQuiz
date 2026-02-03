using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using TASQuiz.Services;
using TASQuiz.Controllers;

namespace TASQuiz.Services
{
    [ApiController]
    [Route("api/[controller]")]
    public class AddTwoController : ControllerBase
    {
        public readonly AddTwoService _service;

        public AddTwoController(AddTwoService service)
        {
            _service = service;
        }

        [HttpGet]
        public string Add(int num1, int num2)
        {
            return _service.Add(num1, num2);
        }
    }
}