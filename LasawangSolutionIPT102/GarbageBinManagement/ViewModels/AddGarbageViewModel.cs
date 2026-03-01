using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Domain.Models;
using Framework.Services;
using GarbageBinManagement.Commands;

namespace GarbageBinManagement.ViewModels
{
    public class AddGarbageViewModel : BaseViewModel
    {
        private readonly IGarbageBinService _service;
        private readonly MainViewModel _main;

        public string BinName { get; set; }
        public string Location { get; set; }
        public string FillLevel { get; set; }
        public string Status { get; set; }
        public DateTime LastCollected { get; set; }
            = DateTime.Now;

        public RelayCommand SaveCommand { get; }
        public RelayCommand BackCommand { get; }

        public AddGarbageViewModel(
            IGarbageBinService service,
            MainViewModel main)
        {
            _service = service;
            _main = main;

            SaveCommand = new RelayCommand(_ => Save());
            BackCommand =
                new RelayCommand(_ =>
                    _main.OpenHomeCommand.Execute(null));
        }

        void Save()
        {
            _service.CreateBin(new GarbageBin
            {
                BinName = BinName,
                Location = Location,
                FillLevel = FillLevel,
                Status = Status,
                LastCollected = LastCollected
            });

            _main.OpenHomeCommand.Execute(null);
        }
    }
}