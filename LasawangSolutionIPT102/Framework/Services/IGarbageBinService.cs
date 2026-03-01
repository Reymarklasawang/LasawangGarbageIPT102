using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Domain.Models;

namespace Framework.Services
{
    public interface IGarbageBinService
    {
        IEnumerable<GarbageBin> GetBins();
        IEnumerable<GarbageBin> SearchBins(string keyword);
        void CreateBin(GarbageBin bin);
        void EditBin(GarbageBin bin);
        void RemoveBin(int id);
    }
}
