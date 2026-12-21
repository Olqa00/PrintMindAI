using PrintMindAI.Application.Abstractions.Messaging;
using PrintMindAI.Domain.Doctor;

namespace PrintMindAI.Application.Doctor;

public sealed record DiagnosisQuery(Guid? Id) : IQuery<DiagnosisRevision[]>;
