using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TumorDetector.Application.Dtos.ScheduleDtos
{
    public class UpdateScheduleDto
    {
        public int Id { get; set; }

        public DateTime Date { get; set; }
    }
}
