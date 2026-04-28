using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using ATM.Interface;

namespace ATM.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ATMController : ControllerBase
    {
        private readonly IAtmService _atmService;
        public ATMController(IAtmService atmService)
        {
            _atmService = atmService;
        }

        [HttpPost("insert-card")]
        public IActionResult InsertCard(int cardNumber)
        {
            var result = _atmService.InsertCard(cardNumber);
            return Ok(result);
        }

        [HttpPost("authenticate-pin")]
        public IActionResult AuthenticatePin(string pin)
        {
            var result = _atmService.AuthenticatePin(pin);
            return Ok(result);
        }

        [HttpPost("withdraw")]
        public IActionResult Withdraw(double amount)
        {
            var result = _atmService.Withdraw(amount);
            return Ok(result);
        }

        [HttpPost("deposit")]
        public IActionResult Deposit(double amount)
        {
            var result = _atmService.Deposit(amount);
            return Ok(result);
        }


        [HttpGet("check-balance")]
        public IActionResult CheckBalance()
        {
            var result = _atmService.CheckBalance();
            return Ok(result);
        }
    }

}
