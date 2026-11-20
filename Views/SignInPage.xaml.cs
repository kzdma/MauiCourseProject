using MauiCourseProject.Helpers;
using MauiCourseProject.Services;
namespace MauiCourseProject.Views;

public partial class SignInPage : ContentPage
{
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
				OnPropertyChanged(nameof(IsSignInButtonEnabled));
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
				OnPropertyChanged(nameof(IsSignInButtonEnabled));
			}
		}
	}
	public bool IsSignInButtonEnabled
	{
		get => !(string.IsNullOrEmpty(UserName) || string.IsNullOrEmpty(UserPassword));
	}

	public SignInPage()
	{
		InitializeComponent();
		BindingContext = this;
		_db = new DBMokup();
		LoginMessageIsVisible = false;
		PasswordButtonIcon = FontHelper.OPEN_EYE_ICON;
		EntryAsPassword = true;
	}

	private void ToggleButtonClicked(object sender, EventArgs e)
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

	private void OnSignInButtonClick(object sender, EventArgs e)
	{
		LoginMessageIsVisible = true;

		if(_db.IsExist(UserName,UserPassword))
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

	private void Button_Clicked(object sender, EventArgs e)
	{

	}
}