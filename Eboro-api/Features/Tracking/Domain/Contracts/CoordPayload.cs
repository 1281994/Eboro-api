using System.Text.Json.Serialization;

namespace Eboro_api.Features.Tracking.Domain.Contracts
{
    public class CoordPayload
    {
        [JsonPropertyName("lat")] public double Lat { get; set; }
        [JsonPropertyName("lng")] public double Lng { get; set; }
        [JsonPropertyName("speed")] public double? Speed { get; set; }
        [JsonPropertyName("bearing")] public double? Bearing { get; set; }
        [JsonPropertyName("accuracy")] public double? Accuracy { get; set; }
        [JsonPropertyName("timestampUtc")] public DateTimeOffset? TimestampUtc { get; set; }

        // Optional fields to carry employee identification and full name
        [JsonPropertyName("employeeId")] public string? EmployeeId { get; set; }
        [JsonPropertyName("employeeName")] public string? EmployeeName { get; set; }
    }

    // New payload for status messages (e.g. location enabled/disabled)
    public class StatusPayload
    {
        [JsonPropertyName("locationEnabled")] public bool? LocationEnabled { get; set; }
        [JsonPropertyName("timestampUtc")] public DateTimeOffset? TimestampUtc { get; set; }

        // Optional fields to carry employee identification and full name
        [JsonPropertyName("employeeId")] public string? EmployeeId { get; set; }
        [JsonPropertyName("employeeName")] public string? EmployeeName { get; set; }
    }

    public class WsEnvelope<TPayload>
    {
        [JsonPropertyName("type")] public string Type { get; set; } = default!;
        [JsonPropertyName("fromRole")] public string FromRole { get; set; } = default!;
        // Employee Id
        [JsonPropertyName("fromId")] public string FromId { get; set; } = default!;
        [JsonPropertyName("toRole")] public string? ToRole { get; set; }
        [JsonPropertyName("payload")] public TPayload Payload { get; set; } = default!;
    }
}