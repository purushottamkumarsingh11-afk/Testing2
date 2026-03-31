using Microsoft.AspNetCore.Mvc;

namespace WebApplication3.Controllers
{
    public class EmployeeController : Controller
    {
        public IActionResult Index()
        {
            return View();



            ArgIterator argIterator = new ArgIterator(__arglist(1, "Hello", 3.14));
            while (argIterator.GetRemainingCount() > 0)
            {
                object arg = argIterator.GetNextArg();
                Console.WriteLine(arg);
            }
            return View();


        }
         
        ArgIterator DFV(ArgIterator argIterator)
        {
            while (argIterator.GetRemainingCount() > 0)
            {
                object arg = argIterator.GetNextArg();
                Console.WriteLine(arg);
            }
            return argIterator; 

            KYGKUYGKUYV

        }
}
