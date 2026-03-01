using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Framework.Services;
using GarbageBinManagement.Commands;

namespace GarbageBinManagement.ViewModels
{
    public class MainViewModel : BaseViewModel
    {
        private BaseViewModel _currentView;

        public BaseViewModel CurrentView
        {
            get => _currentView;
            set { _currentView = value; OnPropertyChanged(); }
        }

        public RelayCommand OpenHomeCommand { get; }
        public RelayCommand OpenAddCommand { get; }

        private readonly IGarbageBinService _service;

        public MainViewModel(IGarbageBinService service)
        {
            _service = service;

            OpenHomeCommand =
                new RelayCommand(_ => OpenHome());

            OpenAddCommand =
                new RelayCommand(_ => OpenAdd());

            OpenHome();
        }

        void OpenHome()
            => CurrentView =
            new HomeGarbageViewModel(_service, this);

        void OpenAdd()
            => CurrentView =
            new AddGarbageViewModel(_service, this);
    }
}
