using Eboro_api.Infrastructure.Persistence.Contexts;
using Eboro_api.Shared.Abstractions;
using Microsoft.EntityFrameworkCore;
using System.Text.Json;

namespace Eboro_api.Features.Employee.Services.Queries.GetAccessRegistry
{
    public class GetAccessRegistryQueryHandler : IQueryHandler<GetAccessRegistryQuery, List<EmployeeAccessRegistryResponse>>
    {
        private readonly BoroContext _context;
        public GetAccessRegistryQueryHandler(BoroContext context)
        {
            _context = context;
        }
        public async Task<List<EmployeeAccessRegistryResponse>> Handle(GetAccessRegistryQuery query, CancellationToken cancellationToken = default)
        {
            var auditEntries = await _context.AuditLogs
                .Where(a => a.TbEntity == "user_devices")
                .OrderBy(a => a.CreateAt)
                .ToListAsync(cancellationToken);

            var grouped = auditEntries
                .GroupBy(a => a.UserId)
                .ToList();

            var result = new List<EmployeeAccessRegistryResponse>();

            foreach (var grp in grouped)
            {
                var userId = grp.Key;
                var employeeName = await _context.Users
                    .Where(u => u.UserId == userId)
                    .Select(u => u.Employee.Names + " " + u.Employee.Surname)
                    .FirstOrDefaultAsync(cancellationToken) ?? string.Empty;

                var history = grp.Select(a => new AccessHistoryItem
                {
                    Action = a.Action,
                    Date = a.CreateAt,
                    PreviousData = TryParseDeviceData(a.PreviousData),
                    NewData = TryParseDeviceData(a.NewData)
                })
                .OrderBy(h => h.Date)
                .ToList();

                result.Add(new EmployeeAccessRegistryResponse
                {
                    EmployeeName = employeeName,
                    Historial = history
                });
            }

            return result;
        }

        private DeviceData? TryParseDeviceData(string json)
        {
            if (string.IsNullOrWhiteSpace(json) || json.Trim().ToLower() == "null")
                return null;

            try
            {
                var options = new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                };
                return JsonSerializer.Deserialize<DeviceData>(json, options);
            }
            catch
            {
                return null;
            }
        }
    }
}
