// Ignore Spelling: Admin

using AutoMapper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TumorDetector.Core.Entities;

namespace TumorDetector.Application.Dtos.AdminDtos
{
    public class AdminProfile : Profile
    {
        public AdminProfile()
        {
            CreateMap<AdminClinicDto, Clinic>().ReverseMap();
        }
    }
}
