using Client.Command;
using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Input;

namespace Client.ViewModel
{
    class MainViewModel : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler PropertyChanged;

        public ICommand SendCommand { get; set; }
        public ICommand LoadImageCommand { get; set; }

        public string Message { get; set; } = string.Empty;

        private string _imageFilename = string.Empty;

        public string ImageFilename
        {
            get => _imageFilename;
            private set
            {
                _imageFilename = value;
                NotifyPropertyChanged();
            }
        }

        public MainViewModel()
        {

            SendCommand = new RelayCommand(Send, CanSend);
            LoadImageCommand = new RelayCommand(LoadImage);
        }

        private void LoadImage(object obj)
        {
            var dlg = new OpenFileDialog();

            dlg.DefaultExt = ".png";
            dlg.Filter = "Image files (.png)|*.png|*.jpg|*.jpeg";
            dlg.Multiselect = false;

            Nullable<bool> dialogResult = dlg.ShowDialog();

            if (dialogResult != true)
            {
                MessageBox.Show("You need to select image to open");
                return;
            }

            ImageFilename = dlg.FileName;
        }

        private bool CanSend(object obj) => true;

        private void Send(object obj)
        {
            throw new NotImplementedException();
        }

        private void NotifyPropertyChanged([CallerMemberName] String propertyName = "")
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
