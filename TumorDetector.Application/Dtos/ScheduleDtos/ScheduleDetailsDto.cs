using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TumorDetector.Application.Dtos.ScheduleDtos
{
    public class ScheduleDetailsDto
    {
        public int Id { get; set; } 

        public DateTime Date { get; set; }

        public bool IsBooked { get; set; } = false;

        public string? PatientId { get; set; }
    }
}
