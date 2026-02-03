using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using TASQuiz.Controllers;
using TASQuiz.Services;

namespace TASQuiz.Services
{
    public class AddTwoService
    {
        public string Add(int num1, int num2)
        {
            int sum = num1 + num2;
            return $"The sum of {num1} and {num2} is {sum}.";
        }
    }
}