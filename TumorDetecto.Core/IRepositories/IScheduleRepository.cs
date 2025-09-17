using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TumorDetector.Core.Entities;
using TumorDetecto.Core.ModelsDtos.PatientDtos;

namespace TumorDetecto.Core.IRepositories
{
    public interface IScheduleRepository
    {
        Task<IEnumerable<Schedule>> GetClinicSchedulesById(int clinicId);

        bool IsPatientInClinic(PatientRateDto dto);

        Task<int?> GetClinicId(int scheduleId);


    }
}
