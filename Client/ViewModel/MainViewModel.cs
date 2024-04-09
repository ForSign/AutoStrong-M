using Client.Command;
using Client.Model;
using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using System.Net.Http;
using System.Windows;
using System.Windows.Input;

namespace Client.ViewModel
{
    class MainViewModel
    {
        public ICommand SendCommand { get; set; }
        public ICommand LoadImageCommand { get; set; }

        public Message Message { get; set; }

        private string url = "http://localhost:3000/api/StoreMessage";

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
                return false;

            return true;
        }

        /// <summary>
        /// Sends <see cref="Model.Message" /> binded object to server.
        /// </summary>
        /// <param name="obj">Parameter passed by view</param>
        private void Send(object obj)
        {
            var postContent = new Dictionary<string, string>()
            {
                { "txt", this.Message.Text },
                { "image", Convert.ToBase64String(this.Message.Image) },
                { "date", this.Message.Date.ToString() }
            };
            
            using (HttpClient client = new HttpClient())
            {
                using var request = new HttpRequestMessage(HttpMethod.Post, url);

                request.Headers.Add("Content-Type", "application/x-www-form-urlencoded");
                request.Content = new FormUrlEncodedContent(postContent);

                using var response = client.SendAsync(request);
                Trace.Write(response);
            }
        }
    }
}
