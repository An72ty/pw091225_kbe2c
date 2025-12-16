using AutoMapper;
using Microsoft.AspNetCore.Mvc;

namespace pw091225_kbe2c;

public class Controller(IAttemptRepository attemptRepository, IMapper mapper) : ControllerBase
{
    private IAttemptRepository _attemptRepository = attemptRepository;
    private IMapper _mapper = mapper;
}