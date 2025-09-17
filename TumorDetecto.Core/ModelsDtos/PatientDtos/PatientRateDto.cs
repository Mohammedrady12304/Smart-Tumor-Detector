using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TumorDetecto.Core.ModelsDtos.PatientDtos
{
    public class PatientRateDto
    {
        public byte Rate { get; set; }

        public string PatientId { get; set; }

        public int ClinicId { get; set; }

    }
}
