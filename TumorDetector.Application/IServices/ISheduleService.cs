using Microsoft.AspNetCore.Mvc;
using TumorDetecto.Core.Entities;
using TumorDetector.Application.Dtos.ScheduleDtos;
using TumorDetector.Core.AuthModels;

namespace TumorDetector.Application.IServices
{
    public interface IScheduleService
    {
        Task<ProcessResult> CreateSchedule(ScheduleDto dto);

        Task<ProcessResult> UpdateSchedule(UpdateScheduleDto dto);

        Task<ProcessResult> BookScheduleAsync(BookScheduleDto dto);

        Task<IEnumerable<ScheduleDetailsDto>> GetSchedulesByClinicIdAsync(int clinicId);

        Task<IEnumerable<PatientScheduleDetailsDto>> GetClinicBookedSchedules(int clinicId);

        Task<IEnumerable<PatientScheduleDetailsDto>> GetPatientSchedules(string patientId);
    /*
         dayes---> data
    schdule

    id clinicId DateTile            isBooked
    1   1       10/10/2023 9am       true
    2   1       10/10/2023 10pm      false
    3   2       10/10/2023 10pm      true


   p => 1 2  3 4 
   1-> endpoing select * from schdule where clincId==cid

        Appointment
        asdasd  1
        ghdfsh  1   --->select apppintment where

         */
    }
}