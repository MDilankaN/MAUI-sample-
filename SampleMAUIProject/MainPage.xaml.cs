using SampleMAUIProject.Models;
using SampleMAUIProject.Services;
using System.Threading.Tasks;

namespace SampleMAUIProject
{
    public partial class MainPage : ContentPage
    {

        public MainPage()
        {
            InitializeComponent();
        }

        private async void OnSaveClicked(object? sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(NameEntry.Text))
                return;

            DataStore.Notes.Add(new Note
            {
                Name = NameEntry.Text,
                Message = MessageEntry.Text,
                ImagePath = "dotnet_bot.png"
            });

            await Navigation.PushAsync(new ListPage());
   
        }
    }
}
