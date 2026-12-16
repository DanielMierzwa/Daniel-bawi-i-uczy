using Learning.App.ViewModels;

namespace Learning.App.Views;

public partial class MaterialSavePage : ContentPage
{
    private readonly MaterialSaveViewModel _vm;

    public MaterialSavePage(MaterialSaveViewModel vm)
    {
        BindingContext = _vm = vm;
        InitializeComponent();
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        _vm.LoadEdited();
    }
}
