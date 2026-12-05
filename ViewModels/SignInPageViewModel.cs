using MauiCourseProject.Helpers;
using MauiCourseProject.Services;
using MauiCourseProject.Views;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;

namespace MauiCourseProject.ViewModels
{
    public class SignInPageViewModel : BaseViewModel
	{
		#region Properties
		private INavigation _navigation;
		private string _userName;
		private string _password;
		private bool _entryAsPassword;
		private DBMokup _db;

		private string _passwordButtonIcon;
		private bool _loginMessageIsVisible;
		private string _loginMessageText;
		private Color _loginMessageColor;


		public bool EntryAsPassword
		{
			get { return _entryAsPassword; }
			set
			{
				if (value != _entryAsPassword)
				{
					_entryAsPassword = value;
					OnPropertyChanged();
				}
			}
		}
		public string PasswordButtonIcon
		{
			get { return _passwordButtonIcon; }
			set
			{
				if (value != _passwordButtonIcon)
				{
					_passwordButtonIcon = value;
					OnPropertyChanged();
				}
			}
		}
		public bool LoginMessageIsVisible
		{
			get { return _loginMessageIsVisible; }
			set
			{
				if (value != _loginMessageIsVisible)
				{
					_loginMessageIsVisible = value;
					OnPropertyChanged();
				}
			}
		}
		public string LoginMessageText
		{
			get { return _loginMessageText; }
			set
			{
				if (value != _loginMessageText)
				{
					_loginMessageText = value;
					OnPropertyChanged();
				}
			}
		}
		public Color LoginMessageColor
		{
			get { return _loginMessageColor; }
			set
			{
				if (value != _loginMessageColor)
				{
					_loginMessageColor = value;
					OnPropertyChanged();
				}
			}
		}
		public string UserName
		{
			get => _userName;
			set
			{
				if (_userName != value)
				{
					_userName = value;
					OnPropertyChanged(nameof(UserName));
					//OnPropertyChanged(nameof(IsSignInButtonEnabled));
					(SignInCommand as Command)!.ChangeCanExecute();
				}
			}
		}
		public string UserPassword
		{
			get => _password;
			set
			{
				if (_password != value)
				{
					_password = value;
					OnPropertyChanged(nameof(UserPassword));
					(SignInCommand as Command)!.ChangeCanExecute();
				}
			}
		}

		public ICommand ShowPasswordCommand { get; }
		public ICommand SignInCommand { get; }
		public ICommand GoToSignUpCommand	 { get; }
		#endregion

		public SignInPageViewModel(INavigation navigation)
        {
			_navigation = navigation;
			_db = new DBMokup();
			LoginMessageIsVisible = false;
			PasswordButtonIcon = FontHelper.OPEN_EYE_ICON;
			EntryAsPassword = true;

			ShowPasswordCommand = new Command(ToggleButtonClicked);
			SignInCommand = new Command(OnSignInButtonClick, CanSignIn);
			GoToSignUpCommand = new Command(async () => await _navigation.PushAsync(new SignUpPage()));
		}
		private void ToggleButtonClicked()
		{
			if (EntryAsPassword)
			{
				PasswordButtonIcon = FontHelper.CLOSED_EYE_ICON;
			}
			else
			{
				PasswordButtonIcon = FontHelper.OPEN_EYE_ICON;
			}

			EntryAsPassword = !EntryAsPassword;
		}
		private void OnSignInButtonClick()
		{
			LoginMessageIsVisible = true;

			if (_db.IsExist(UserName, UserPassword))
			{
				LoginMessageText = AppMessages.SIGNIN_SUCCESS;
				LoginMessageColor = Colors.Green;
			}
			else
			{
				LoginMessageText = AppMessages.SIGNIN_FAIL;
				LoginMessageColor = Colors.Red;
			}
		}
		private bool CanSignIn()
		{
			return !(string.IsNullOrEmpty(UserName) || string.IsNullOrEmpty(UserPassword));
		}
	}
}
