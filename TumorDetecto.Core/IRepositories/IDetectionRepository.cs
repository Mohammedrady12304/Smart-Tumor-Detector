using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TumorDetector.Core.Entities;

namespace TumorDetecto.Core.IRepositories
{
    public interface IDetectionRepository : IGenericRepository<DetectionData>
    {
        Task<ICollection<DetectionData>> Get(string userId, string baseUrl);

    }
}
