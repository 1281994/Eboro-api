using Eboro_api.Features.Employee.Models;

namespace Eboro_api.Features.Employee.Services.Commands.UpdateEmployee
{
    public class UpdateEmployeeCommand
    {
        public int Id { get; set; }
        public  UpdateEmployeeDto Employee { get; set; }
    }
}
