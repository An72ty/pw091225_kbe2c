using AutoMapper;


namespace pw091225_kbe2c;

public class MappingProfile : Profile {
    public MappingProfile() {
        CreateMap<AttemptDto, AttemptEntity>();
    }
 }