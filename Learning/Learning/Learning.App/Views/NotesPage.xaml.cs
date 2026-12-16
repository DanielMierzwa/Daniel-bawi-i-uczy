using Learning.App.ViewModels;
namespace Learning.App.Views;

public partial class NotesPage : ContentPage
{
	public NotesPage(NotesViewModel vm)
	{
		BindingContext=vm;
		InitializeComponent();
	}
}