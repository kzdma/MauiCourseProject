using MauiCourseProject.ViewModels;

namespace MauiCourseProject.Views;

public partial class SignUpPage : ContentPage
{
	public SignUpPage()
	{
		InitializeComponent();
		BindingContext = new SignUpPageViewModel(this.Navigation);
	}
}