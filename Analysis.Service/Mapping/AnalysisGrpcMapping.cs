using Analysis.Service.Data.Entities;
using Timestamp = Google.Protobuf.WellKnownTypes.Timestamp;
using GrpcReport = Analysis.Service.Contracts.Report;
using GrpcWorkStatus = Analysis.Service.Contracts.WorkStatus;
using GrpcReportType = Analysis.Service.Contracts.ReportType;
using GrpcReportStatus = Analysis.Service.Contracts.ReportStatus;
using DomainWorkStatus = Analysis.Service.Domain.Enums.WorkStatus;
using DomainReportType = Analysis.Service.Domain.Enums.ReportType;
using DomainReportStatus = Analysis.Service.Domain.Enums.ReportStatus;

namespace Analysis.Service.Mapping;

public static class AnalysisGrpcMapping
{
    public static GrpcWorkStatus ToGrpc(this DomainWorkStatus s) => (GrpcWorkStatus)(int)s;

    public static GrpcReportType ToGrpc(this DomainReportType t) => (GrpcReportType)(int)t;

    public static GrpcReportStatus ToGrpc(this DomainReportStatus s) => (GrpcReportStatus)(int)s;

    public static GrpcReportType ToGrpcReportType(string type)
    {
        if (System.Enum.TryParse<DomainReportType>(type, true, out var t))
        {
            return t.ToGrpc();
        }

        return (GrpcReportType)0; 
    }

    public static GrpcReportStatus ToGrpcReportStatus(string status)
    {
        if (System.Enum.TryParse<DomainReportStatus>(status, true, out var s))
        {
            return s.ToGrpc();
        }

        return (GrpcReportStatus)0;
    }

    public static GrpcReport ToGrpc(this ReportEntity e)
    {
        return new GrpcReport
        {
            ReportId = e.Id.ToString(),
            Type = ToGrpcReportType(e.Type),
            Status = ToGrpcReportStatus(e.Status),
            Summary = e.Summary ?? "",
            ArtifactUri = e.ArtifactUri ?? "",
            PayloadJson = e.PayloadJson ?? "",
            CreatedAt = Timestamp.FromDateTime(DateTime.SpecifyKind(e.CreatedAtUtc, DateTimeKind.Utc))
        };
    }
}
