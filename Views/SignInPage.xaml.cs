using MauiCourseProject.Helpers;
using MauiCourseProject.Services;
using MauiCourseProject.ViewModels;
namespace MauiCourseProject.Views;

public partial class SignInPage : ContentPage
{
	public SignInPage()
	{
		InitializeComponent();
		BindingContext = new SignInPageViewModel(this.Navigation);		
	}
}