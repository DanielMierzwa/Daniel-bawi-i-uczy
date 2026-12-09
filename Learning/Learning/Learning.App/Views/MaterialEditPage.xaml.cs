using Learning.App.ViewModels;

namespace Learning.App.Views;

public partial class MaterialEditPage : ContentPage
{
    public MaterialEditPage(MaterialEditViewModel vm)
    {
        BindingContext = vm;
        InitializeComponent();
    }
}
