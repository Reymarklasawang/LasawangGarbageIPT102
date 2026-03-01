using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Domain.Models;
using Framework.Services;
using GarbageBinManagement.Commands;
using System.Collections.ObjectModel;

namespace GarbageBinManagement.ViewModels
{
    public class HomeGarbageViewModel : BaseViewModel
    {
        private readonly IGarbageBinService _service;
        private readonly MainViewModel _main;

        public ObservableCollection<GarbageBin> Bins { get; set; }

        public GarbageBin SelectedBin { get; set; }

        public string SearchText { get; set; }

        public RelayCommand SearchCommand { get; }
        public RelayCommand DeleteCommand { get; }
        public RelayCommand UpdateCommand { get; }
        public RelayCommand OpenAddCommand { get; }

        public HomeGarbageViewModel(
            IGarbageBinService service,
            MainViewModel main)
        {
            _service = service;
            _main = main;

            Bins = new ObservableCollection<GarbageBin>(
                _service.GetBins());

            SearchCommand = new RelayCommand(_ => Search());
            DeleteCommand = new RelayCommand(_ => Delete());
            UpdateCommand = new RelayCommand(_ => Update());

            OpenAddCommand =
                new RelayCommand(_ =>
                    _main.OpenAddCommand.Execute(null));
        }

        void Search()
        {
            var result = _service.SearchBins(SearchText);

            Bins.Clear();
            foreach (var b in result)
                Bins.Add(b);
        }

        void Delete()
        {
            if (SelectedBin == null) return;

            _service.RemoveBin(SelectedBin.BinId);
            Bins.Remove(SelectedBin);
        }

        void Update()
        {
            if (SelectedBin == null) return;

            _service.EditBin(SelectedBin);
        }
    }
}