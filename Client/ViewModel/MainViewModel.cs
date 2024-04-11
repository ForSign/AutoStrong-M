using Client.Command;
using Client.Model;
using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using System.Net;
using System.Net.Http;
using System.Text.Json;
using System.Text;
using System.Windows;
using System.Windows.Input;

namespace Client.ViewModel
{
    class MainViewModel
    {
        public ICommand SendCommand { get; set; }
        public ICommand LoadImageCommand { get; set; }

        public Message Message { get; set; }

        private string url = "http://localhost:7012/api/Message";

        public MainViewModel()
        {
            SendCommand = new RelayCommand(Send, CanSend);
            LoadImageCommand = new RelayCommand(LoadImage);

            Message = new Message();
        }

        /// <summary>
        /// Opens dialog to load image to binded object.
        /// </summary>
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
            
            this.Message.Image = File.ReadAllBytes(dlg.FileName);
        }

        /// <summary>
        /// Check if message image is not null aswell as message text.
        /// </summary>
        /// <param name="obj">Parameter passed by view</param>
        /// <returns>True if message is sendable</returns>
        private bool CanSend(object obj)
        {
            if (string.IsNullOrEmpty(this.Message.Text) || this.Message.Image == null)
                return true;

            return true;
        }

        /// <summary>
        /// Sends <see cref="Model.Message" /> binded object to server.
        /// </summary>
        /// <param name="obj">Parameter passed by view</param>
        private async void Send(object obj)
        {
            try
            {
                var postContent = new
                {
                    text = this.Message.Text,
                    image = Convert.ToBase64String(this.Message.Image),
                    date = this.Message.Date.ToString()
                };

                using (HttpClient client = new HttpClient())
                {
                    string json = JsonSerializer.Serialize(postContent);
                    var content = new StringContent(json, Encoding.UTF8, "application/json");
                    var response = await client.PostAsync(url, content);

                    Trace.WriteLine(response.StatusCode);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
    }
}
