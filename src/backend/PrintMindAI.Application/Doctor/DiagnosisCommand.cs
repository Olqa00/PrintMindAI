using PrintMindAI.Application.Abstractions.Messaging;
using PrintMindAI.Domain.Doctor;

namespace PrintMindAI.Application.Doctor;

public sealed record DiagnosisCommand(Guid? Id, int ExpectedVersion, DiagnosisInputData? Input,
    string? Status = null, string? Changes = null, string? Outcome = null, string? Feedback = null)
    : ICommand<DiagnosisRevision>;
