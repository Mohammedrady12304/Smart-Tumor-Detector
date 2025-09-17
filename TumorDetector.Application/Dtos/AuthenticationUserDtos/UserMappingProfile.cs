using AutoMapper;
using TumorDetector.Core.Entities;

namespace TumorDetector.Application.Dtos.AuthenticationUserDtos
{
    public class UserMappingProfile : Profile
    {
        public UserMappingProfile()
        {
            CreateMap<RegisterModel, ApplicationUser>().ReverseMap();

            CreateMap<LoginModel, ApplicationUser>().ReverseMap();

            CreateMap<PatientDetailsDto, ApplicationUser>().ReverseMap();

            CreateMap<DoctorDetailsDto, ApplicationUser>().ReverseMap();

        }
    }
}
