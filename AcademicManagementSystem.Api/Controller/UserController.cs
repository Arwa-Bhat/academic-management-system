using AcademicManagementSystem.Application.Command;
using AcademicManagementSystem.Application.Query;
using AcademicManagementSystem.Application.Utilities;
using AcademicManagementSystem.Domain.DTO;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace AcademicManagementSystem.Api.Controller
{
    [Route("[controller]")]
    [ApiController]
    public class UserController : ControllerBase
    {
        private readonly IMediator mediator;

        public UserController(IMediator mediator)
        {
            this.mediator = mediator;
        }

        [HttpGet("[action]")]
        public async Task<ActionResult<AppResult<IEnumerable<UserDto>>>> Get()
        {
            return await mediator.Send(new GetAllUserQuery());

        }
        [HttpPost("[action]")]
        public async Task<AppResult<UserDto>> Add(UserDto dto)
        {
            return await mediator.Send(new AddUserCommand(dto));
        }
        //[HttpPost("[action]")]
        //public async Task<AppResult<UserDto>> ccc(UserDto dto)
        //{
        //    return await mediator.Send(new ccc(dto));
        //}
        //[HttpPost("[action]")]
        //public Task<RazorpayResponse> order(RazorpayRequest model)
        //{
        //    return razorpay.CreateOrder(model);
        //}


        //[HttpPost("[action]")]
        //public Task<PaymentResponse> payment(PaymentRequest model)
        //{
        //    return razorpay.CreatePayment(model);
        //}
    }
}
