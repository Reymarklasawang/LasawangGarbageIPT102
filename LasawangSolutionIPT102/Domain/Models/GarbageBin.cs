using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Domain.Models;

namespace Domain.Models
{
    public class GarbageBin
    {
        public int BinId { get; set; }
        public string BinName { get; set; }
        public string Location { get; set; }
        public string FillLevel { get; set; }
        public string Status { get; set; }
        public DateTime? LastCollected { get; set; }
    }
}