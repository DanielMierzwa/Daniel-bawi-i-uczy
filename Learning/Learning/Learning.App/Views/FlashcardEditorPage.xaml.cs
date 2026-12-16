using Learning.App.ViewModels;
namespace Learning.App.Views;

public partial class FlashcardEditorPage : ContentPage
{
	private readonly FlashcardEditorViewModel _vm;

	public FlashcardEditorPage(FlashcardEditorViewModel vm)
	{
		InitializeComponent();
		BindingContext = _vm = vm;
	}

	protected override void OnAppearing()
	{
		base.OnAppearing();
		_vm.Sync();
	}
}