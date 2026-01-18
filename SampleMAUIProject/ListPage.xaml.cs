using SampleMAUIProject.Services;

namespace SampleMAUIProject;

public partial class ListPage : ContentPage
{
	public ListPage()
	{
		InitializeComponent();
		NotesList.ItemsSource = DataStore.Notes;
	}
}