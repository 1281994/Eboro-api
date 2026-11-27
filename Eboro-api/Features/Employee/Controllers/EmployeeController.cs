using Eboro_api.Features.Customer.Services.Queries;
using Eboro_api.Features.Employee.Models;
using Eboro_api.Features.Employee.Services;
using Eboro_api.Features.Employee.Services.Commands.CreateEmployee;
using Eboro_api.Features.Employee.Services.Commands.RouteAssignment;
using Eboro_api.Features.Employee.Services.Commands.UpdateEmployee;
using Eboro_api.Features.Employee.Services.Commands.UpdateEmployeeStatus;
using Eboro_api.Features.Employee.Services.Queries.GetAccessRegistry;
using Eboro_api.Features.Employee.Services.Queries.GetClaimsRole;
using Eboro_api.Features.Employee.Services.Queries.GetCreditOfficers;
using Eboro_api.Features.Employee.Services.Queries.GetEmployeeRoutes;
using Eboro_api.Features.Employee.Services.Queries.GetEmployees;
using Eboro_api.Features.Employee.Services.Queries.GetRoles;
using Eboro_api.Infrastructure.Persistence.Contexts;
using Eboro_api.Shared.Abstractions;
using Eboro_api.Shared.BaseModels;
using Eboro_api.Shared.Utils;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using Swashbuckle.AspNetCore.Annotations;
using Eboro_api.Features.Employee.Services.Commands.CreateRole;
using Eboro_api.Features.Employee.Services.Commands.UpdateRole;

namespace Eboro_api.Features.Employee.Controllers
{
    /// <summary>
    /// Manages employee creation, updates, assignments, and related lookups.
    /// </summary>
    [ApiController]
    //[Authorize]
    [Route("api/[controller]")]
    public class EmployeeController : ControllerBase
    {
        private readonly ICommandHandler<createEmployeeCommand> _createEmployeeHandler;
        private readonly IQueryHandler<GetEmployeesQuery, List<UserWithEmployeeAndRolesResponse>> _getEmployeesHandler;
        private readonly IQueryHandler<GetCreditOfficersQuery, List<creditOfficerResponse>> _getCreditOfficersHandler;
        private readonly ICommandHandler<UpdateEmployeeStatusCommand> _updateEmployeeStatusHandler;
        private readonly ICommandHandler<UpdateEmployeeCommand> _updateEmployeeHandler;
        private readonly IQueryHandler<GetRolesQuery, List<RolesResponse>> _getRolesHandler;
        private readonly IQueryHandler<GetClaimsRoleQuery, RoleClaimResponse> _getClaimsRoleHandler;
        private readonly ICommandHandler<RouteAssignmentCommand> _routeAssignmentHandler;
        private readonly IQueryHandler<GetEmployeeRoutesQuery, List<EmployeeRoutesResponse>> _getEmployeeRoutesHandler;
        private readonly IQueryHandler<GetAccessRegistryQuery, List<EmployeeAccessRegistryResponse>> _getAccessRegistryHandler;
        private readonly ICommandHandler<CreateRoleCommand> _createRoleHandler;
        private readonly ICommandHandler<UpdateRoleCommand> _updateRoleHandler;
        public EmployeeController(
            ICommandHandler<createEmployeeCommand> createEmployeeHandler,
            IQueryHandler<GetEmployeesQuery, List<UserWithEmployeeAndRolesResponse>> getEmployeesHandler,
            IQueryHandler<GetCreditOfficersQuery, List<creditOfficerResponse>> getCreditOfficersHandler,
            ICommandHandler<UpdateEmployeeStatusCommand> updateEmployeeStatusHandler,
            ICommandHandler<UpdateEmployeeCommand> updateEmployeeHandler,
            IQueryHandler<GetRolesQuery, List<RolesResponse>> getRolesHandler,
            IQueryHandler<GetClaimsRoleQuery, RoleClaimResponse> getClaimsRoleHandler,
            ICommandHandler<RouteAssignmentCommand> routeAssignmentHandler,
            IQueryHandler<GetEmployeeRoutesQuery, List<EmployeeRoutesResponse>> getEmployeeRoutesHandler,
            IQueryHandler<GetAccessRegistryQuery, List<EmployeeAccessRegistryResponse>> getAccessRegistryHandler,
            ICommandHandler<CreateRoleCommand> createRoleHandler,
            ICommandHandler<UpdateRoleCommand> updateRoleHandler
        )
        {
            _createEmployeeHandler = createEmployeeHandler;
            _getEmployeesHandler = getEmployeesHandler;
            _getCreditOfficersHandler = getCreditOfficersHandler;
            _updateEmployeeStatusHandler = updateEmployeeStatusHandler;
            _updateEmployeeHandler = updateEmployeeHandler;
            _getRolesHandler = getRolesHandler;
            _getClaimsRoleHandler = getClaimsRoleHandler;
            _routeAssignmentHandler = routeAssignmentHandler;
            _getEmployeeRoutesHandler = getEmployeeRoutesHandler;
            _getAccessRegistryHandler = getAccessRegistryHandler;
            _createRoleHandler = createRoleHandler;
            _updateRoleHandler = updateRoleHandler;
        }

        /// <summary>
        /// Creates a new employee profile with associated user data.
        /// </summary>
        /// <response code="200">Employee created successfully.</response>
        /// <response code="400">If validation fails or the creation cannot be completed.</response>
        [HttpPost("create-employee")]
        [Produces("application/json")]
        [SwaggerOperation(Summary = "Create employee", Description = "Registers a new employee record.")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> CreateEmployee([FromBody] EmployeeRegistrationDto employeeDto)
        {
            // 1. Validar el modelo
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            try
            {
                var command = new createEmployeeCommand
                {
                    EmployeeDto = employeeDto
                };
                var result = await _createEmployeeHandler.Handle(command);
                if (result.Success)
                {
                    return Ok(new { message = "Empleado creado exitosamente." });
                }
                else
                {
                    return BadRequest(new { message = result.Message });
                }
            }
            catch (Exception)
            {
                return BadRequest(new { message = "An error occurred while creating the employee." });
            }
        }

        /// <summary>
        /// Retrieves the complete employee list.
        /// </summary>
        /// <response code="200">List returned successfully.</response>
        /// <response code="400">If retrieving employees fails.</response>
        [HttpGet("get-employees")]
        [Produces("application/json")]
        [SwaggerOperation(Summary = "Get employees", Description = "Returns all registered employees with their roles and metadata.")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> GetEmployees()
        {
            try
            {
                var result = await _getEmployeesHandler.Handle(new GetEmployeesQuery());
                return Ok(result);
            }
            catch (Exception)
            {
                return BadRequest(new { message = "An error occurred while retrieving employee information." });
            }

        }

        /// <summary>
        /// Retrieves employees that have the credit officer role.
        /// </summary>
        /// <response code="200">List returned successfully.</response>
        /// <response code="400">If retrieving officers fails.</response>
        [HttpGet("get-credit-officers")]
        [Produces("application/json")]
        [SwaggerOperation(Summary = "Get credit officers", Description = "Returns employees filtered by the credit officer role.")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> GetCreditOfficers()
        {
            try
            {
                var result = await _getCreditOfficersHandler.Handle(new GetCreditOfficersQuery());
                return Ok(result);
            }
            catch (Exception)
            {
                return BadRequest(new { message = "An error occurred while retrieving credit officers." });
            }


        }

        /// <summary>
        /// Toggles the active status for a specific employee.
        /// </summary>
        /// <param name="id">User identifier.</param>
        /// <response code="200">Status updated successfully.</response>
        /// <response code="400">If the update fails.</response>
        [HttpPut("update-employee-status/{id}")]
        [Produces("application/json")]
        [SwaggerOperation(Summary = "Update employee status", Description = "Changes the active flag for the specified employee.")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> ChangeEmployeeStatus(int id)
        {
            try
            {
                var command = new UpdateEmployeeStatusCommand
                {
                    UserId = id
                };
                var result = await _updateEmployeeStatusHandler.Handle(command);
                if (result.Success)
                {
                    return Ok(new { message = "Employee status updated successfully." });
                }
                else
                {
                    return BadRequest(new { message = result.Message });
                }

            }
            catch (Exception)
            {
                return BadRequest(new { message = "An error occurred while updating employee status." });
            }
        }

        /// <summary>
        /// Updates the profile information for a specific employee.
        /// </summary>
        /// <param name="id">Employee identifier.</param>
        /// <param name="employeeDto">Payload containing the updated data.</param>
        /// <response code="200">Employee updated successfully.</response>
        /// <response code="400">If validation fails or the update cannot be completed.</response>
        [HttpPut("update-employee/{id}")]
        [Produces("application/json")]
        [SwaggerOperation(Summary = "Update employee", Description = "Updates general information for the specified employee.")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> UpdateEmployee(int id, [FromBody] UpdateEmployeeDto employeeDto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            try
            {
                var command = new UpdateEmployeeCommand
                {
                    Id = id,
                    Employee = employeeDto
                };
                var result = await _updateEmployeeHandler.Handle(command);
                if (result.Success)
                {
                    return Ok(new { message = "Employee updated successfully." });
                }
                else
                {
                    return BadRequest(new { message = result.Message });
                }

            }
            catch (Exception)
            {
                return BadRequest(new { message = "An error occurred while updating the employee." });
            }

        }

        /// <summary>
        /// Retrieves all system roles.
        /// </summary>
        /// <response code="200">Roles retrieved successfully.</response>
        /// <response code="400">If the lookup fails.</response>
        [HttpGet("get-roles")]
        [Produces("application/json")]
        [SwaggerOperation(Summary = "Get roles", Description = "Returns the catalog of application roles and their permissions.")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> GetRoles()
        {
            try
            {
                var result = await _getRolesHandler.Handle(new GetRolesQuery());
                return Ok(result);
            }
            catch (Exception)
            {
                return BadRequest(new { message = "An error occurred while retrieving roles." });
            }
        }

        /// <summary>
        /// Retrieves the current user role and associated employee identifier from claims.
        /// </summary>
        /// <response code="200">Role data returned successfully.</response>
        /// <response code="400">If the user claim information is missing or lookup fails.</response>
        [Authorize]
        [HttpGet("get-role")]
        [Produces("application/json")]
        [SwaggerOperation(Summary = "Get user role", Description = "Returns the caller role plus the mapped employee id from claims.")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> GetUserRoleAsync()
        {
            try
            {
                var role = User.FindFirst(ClaimTypes.Role)?.Value;
                var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
                if (userId == null)
                {
                    return BadRequest(new { message = "User ID not found in claims." });
                }
                else
                {
                    var result = await _getClaimsRoleHandler.Handle(new GetClaimsRoleQuery { UserId = (int.Parse(userId)) });
                    return Ok(new { Role = role, result.EmployeeId });
                }
            }
            catch (Exception)
            {
                return BadRequest(new { message = "An error occurred while retrieving the employee ID." });
            }
        }

        /// <summary>
        /// Assigns a route to an employee, including optional route points.
        /// </summary>
        /// <param name="routeAssignmentDto">Assignment payload.</param>
        /// <response code="200">Route assigned successfully.</response>
        /// <response code="400">If validation fails or the operation cannot be completed.</response>
        [HttpPost("assign-route")]
        [Produces("application/json")]
        [SwaggerOperation(Summary = "Assign route", Description = "Creates or updates a route assignment for an employee.")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> AssignRouteToEmployee([FromBody] RouteAssignmentDto routeAssignmentDto)
        {
            // validate the model
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            try
            {
                var command = new RouteAssignmentCommand
                {
                    EmployeeId = routeAssignmentDto.EmployeeId ?? 0,
                    RouteName = routeAssignmentDto.RouteName ?? "",
                    Description = routeAssignmentDto.Description ?? "",
                    Priority = routeAssignmentDto.Priority,
                    Status = routeAssignmentDto.Status,
                    CreatedAt = routeAssignmentDto.CreatedAt,
                    UpdatedAt = routeAssignmentDto.UpdatedAt?.UtcDateTime ?? DateTime.UtcNow,
                    ProgrammedAt = routeAssignmentDto.ProgrammedAt,
                    Active = routeAssignmentDto.Active,
                    RoutePoints = routeAssignmentDto.CustomerRoutePoints
                };
                var result = await _routeAssignmentHandler.Handle(command);
                if (result.Success)
                {
                    return Ok(new { message = "Route assigned successfully." });
                }
                else
                {
                    return BadRequest(new { message = result.Message });
                }
            }
            catch (Exception)
            {
                return BadRequest(new { message = "An error occurred while assigning the route." });
            }


        }

        /// <summary>
        /// Retrieves the routes currently assigned to the specified employee.
        /// </summary>
        /// <param name="employeeId">Employee identifier.</param>
        /// <response code="200">Routes returned successfully.</response>
        /// <response code="400">If the lookup fails.</response>
        [HttpGet("get-assigned-routes/{employeeId}")]
        [Produces("application/json")]
        [SwaggerOperation(Summary = "Get assigned routes", Description = "Returns route assignments for the given employee id.")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> GetAssignedRoutes(int employeeId)
        {
            try
            {
                var query = new GetEmployeeRoutesQuery
                {
                    EmployeeId = employeeId,

                };
                var routes = await _getEmployeeRoutesHandler.Handle(query);
                return Ok(routes);
            }
            catch (Exception)
            {
                return BadRequest(new { message = "An error occurred while retrieving assigned routes." });
            }
        }

        /// <summary>
        /// Retrieves the employee access registry history.
        /// </summary>
        /// <response code="200">Registry returned successfully.</response>
        /// <response code="400">If the lookup fails.</response>
        [HttpGet("get-access-registry")]
        [Produces("application/json")]
        [SwaggerOperation(Summary = "Get access registry", Description = "Returns the audit trail of employee access events.")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> GetAccessRegistry()
        {
            try
            {
                var result = await _getAccessRegistryHandler.Handle(new GetAccessRegistryQuery());
                return Ok(result);
            }
            catch (Exception)
            {
                return BadRequest(new { message = "An error occurred while retrieving access registry." });
            }
        }

        // Create role endpoint
        /// <summary>
        /// Assigns a new role with permissions.
        /// </summary>
        /// <response code="200">Role created successfully.</response>
        /// <response code="400">If validation fails or the creation cannot be completed.</response>
        /// 
        [HttpPost("create-role")]
        [Produces("application/json")]
        [SwaggerOperation(Summary = "Create role", Description = "Creates a new role with associated permissions.")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> CreateRole([FromBody] CreateRoleRequestDto createRoleDto)
        {
            // 1. Validate the model
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            try
            {
                var command = new CreateRoleCommand
                {
                    roleDto = createRoleDto.roleDto,
                    Permissions = createRoleDto.Permissions
                };
                var result = await _createRoleHandler.Handle(command);
                if (result.Success)
                {
                    return Ok(new { message = "Role created successfully.", Role = result.Data });
                }
                else
                {
                    return BadRequest(new { message = result.Message });
                }
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = $"An error occurred while creating the role: {ex.Message}" });
            }
        }

        /// <summary>
        /// Update the role by the provided id
        /// </summary>
        /// <response code="200">Role updated successfully.</response>
        /// <response code="400">If validation fails or the update cannot be completed.</response>
        [HttpPut("update-role/{roleId}")]
        [Produces("application/json")]
        [SwaggerOperation(Summary = "Update role", Description = "Updates an existing role with new permissions.")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> UpdateRole(int roleId, [FromBody] UpdateRolePermissionsDto updateRoleDto)
        {
            // 1. Validate the model
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            try
            {
                var command = new UpdateRoleCommand
                {
                    RoleId = roleId,
                    Permissions = updateRoleDto.Permissions
                };
                var result = await _updateRoleHandler.Handle(command);
                if (result.Success)
                {
                    return Ok(new { message = "Role updated successfully.", Role = result.Data });
                }
                else
                {
                    return BadRequest(new { message = result.Message });
                }
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = $"An error occurred while updating the role: {ex.Message}" });
            }
        }
    }
}
