using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using TASQuiz.Services;
using TASQuiz.Controllers;
using TASQuiz.Models;

namespace TASQuiz.Controllers
{
    public class SayHelloService
    {
        public string SayHello(string name)
        {
            return $"Hello {name}";
        }


    }
}