using ElectronicStore.Application.Common.Results;
using MediatR;

namespace ElectronicStore.Application.Features.RecycleBin.Commands.RestoreDeletedRecord;

public sealed record RestoreDeletedRecordCommand(string Bin, int Id) : IRequest<Result>;
