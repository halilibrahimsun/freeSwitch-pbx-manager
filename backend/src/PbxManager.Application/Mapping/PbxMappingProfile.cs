using AutoMapper;
using PbxManager.Application.DTOs;
using PbxManager.Domain.Entities;

namespace PbxManager.Application.Mapping;

public sealed class PbxMappingProfile : Profile
{
    public PbxMappingProfile()
    {
        CreateMap<Extension, ExtensionDto>();
        CreateMap<ActiveCall, ActiveCallDto>();
        CreateMap<CallRecord, CallRecordDto>();
        CreateMap<Queue, QueueDto>();
        CreateMap<Recording, RecordingDto>();
    }
}
