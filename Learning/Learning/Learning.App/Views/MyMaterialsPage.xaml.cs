using Learning.App.Models;
using Learning.App.ViewModels;

namespace Learning.App.Views;

public partial class MyMaterialsPage : ContentPage
{
    private readonly MyMaterialsPageViewModel _vm;

    public MyMaterialsPage(MyMaterialsPageViewModel vm)
    {
        BindingContext = _vm = vm;
        InitializeComponent();

    }

    // BindingContext przycisku w szablonie to materiał z danego wiersza listy
    private void OnEditClicked(object? sender, EventArgs e)
    {
        if (sender is BindableObject { BindingContext: AbstractMaterial material })
            _vm.EditMaterialCommand.Execute(material);
    }
}