using AutoMapper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TumorDetector.Core.Entities;

namespace TumorDetector.Application.Dtos.PatientDtos
{
    public class PatientClinicProfile : Profile
    {
        public PatientClinicProfile()
        {
            CreateMap<PatientRateDto , PatientRateClinic>().ReverseMap();
        }
    }
}
