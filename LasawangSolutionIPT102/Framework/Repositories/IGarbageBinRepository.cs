using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Domain.Models;

namespace Framework.Repositories
{
    public interface IGarbageBinRepository
    {
        IEnumerable<GarbageBin> GetAll();
        IEnumerable<GarbageBin> Search(string keyword);
        void Add(GarbageBin bin);
        void Update(GarbageBin bin);
        void Delete(int id);
    }
}
