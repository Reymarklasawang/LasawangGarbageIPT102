using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Domain.Models;
using Framework.Repositories;

namespace Framework.Services
{
    public class GarbageBinService : IGarbageBinService
    {
        private readonly IGarbageBinRepository _repository;

        public GarbageBinService(IGarbageBinRepository repository)
        {
            _repository = repository;
        }

        public IEnumerable<GarbageBin> GetBins()
            => _repository.GetAll();

        public IEnumerable<GarbageBin> SearchBins(string keyword)
            => _repository.Search(keyword);

        public void CreateBin(GarbageBin bin)
        {
            if (string.IsNullOrWhiteSpace(bin.BinName))
                throw new Exception("Bin Name Required");

            _repository.Add(bin);
        }

        public void EditBin(GarbageBin bin)
            => _repository.Update(bin);

        public void RemoveBin(int id)
            => _repository.Delete(id);
    }
}