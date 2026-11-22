using SafeShift.Api.Domain;


namespace SafeShift.Api.Incidents;

public record IncidentSummary (int Id,string ReferenceNo, IncidentType Type, string Title,Severity Severity,IncidentStatus Status,DateTimeOffset ReportedAt);

