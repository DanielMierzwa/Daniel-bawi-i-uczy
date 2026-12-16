using Learning.App.ViewModels;

namespace Learning.App.Views;

public partial class QuizEditorPage : ContentPage
{
	private readonly QuizEditorViewModel _vm;

	public QuizEditorPage(QuizEditorViewModel vm)
	{
		BindingContext = _vm = vm;
		InitializeComponent();
	}

	protected override void OnAppearing()
	{
		base.OnAppearing();
		_vm.Sync();
	}
}
