using Eboro_api.Features.Employee.Models;

namespace Eboro_api.Features.Employee.Services.Commands.CreateEmployee
{
    public class createEmployeeCommand
    {
        public required EmployeeRegistrationDto EmployeeDto { get; set; }
    }
}
