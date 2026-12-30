using Firebase;
using Firebase.Auth;
using System;
using System.Threading.Tasks;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class TitleUI : MonoBehaviour
{
    [SerializeField] private string _nextSceneName;

    [Header("Start Panel")]
    [SerializeField] private GameObject _startPanel;
    [SerializeField] private TextMeshProUGUI _statusText;
    [SerializeField] private Button _startButton;
    [SerializeField] private Button _exitButton;

    [Header("Login Panel")]
    [SerializeField] private GameObject _loginPanel;
    [SerializeField] private TMP_InputField _emailInput;
    [SerializeField] private TextMeshProUGUI _emailText;
    [SerializeField] private TMP_InputField _passwordInput;
    [SerializeField] private TextMeshProUGUI _passwordText;
    [SerializeField] private TMP_InputField _nameInput;
    [SerializeField] private TextMeshProUGUI _nameText;
    [SerializeField] private Button _signUpButton;
    [SerializeField] private Button _loginButton;

    [Header("Verify Panel")]
    [SerializeField] private GameObject _verifyPanel;
    [SerializeField] private TextMeshProUGUI _verifyText;
    [SerializeField] private Button _checkButton;
    [SerializeField] private Button _resendButton;
    [SerializeField] private Button _verifyLogOutButton;

    private FirebaseAuth _auth;

    // ------------------------------
    private void OnEnable() => BindButtonEvents();
    private async void Start() => await InitFirebaseAsync();
    private void OnDisable() => UnbindButtonEvents();
    private void OnDestroy() => UnbindAuthEvents();
    // ------------------------------

    private void BindButtonEvents()
    {
        _startButton.onClick.AddListener(OnStartButtonClicked);
        _signUpButton.onClick.AddListener(OnSignUpButtonClicked);
        _loginButton.onClick.AddListener(OnLoginButtonClicked);
        _checkButton.onClick.AddListener(OnCheckButtonClicked);
        _resendButton.onClick.AddListener(OnResendButtonClicked);
        _verifyLogOutButton.onClick.AddListener(OnLogOutButtonClicked);
    }

    private void UnbindButtonEvents()
    {
        _startButton.onClick.RemoveListener(OnStartButtonClicked);
        _signUpButton.onClick.RemoveListener(OnSignUpButtonClicked);
        _loginButton.onClick.RemoveListener(OnLoginButtonClicked);
        _checkButton.onClick.RemoveListener(OnCheckButtonClicked);
        _resendButton.onClick.RemoveListener(OnResendButtonClicked);
        _verifyLogOutButton.onClick.RemoveListener(OnLogOutButtonClicked);
    }

    private void BindAuthEvents()
    {
        _auth.StateChanged += HandleStateChanged;
    }

    private void UnbindAuthEvents()
    {
        if (_auth == null) return;

        _auth.StateChanged -= HandleStateChanged;
    }

    private async Task InitFirebaseAsync()
    {
        SetButtonInteractable(false);
        _statusText.text = "Connecting...";

        DependencyStatus status = await FirebaseApp.CheckAndFixDependenciesAsync();
        if (status != DependencyStatus.Available)
        {
            Debug.LogError($"TitleUI : Firebase 준비 실패 - {status}");
            _statusText.text = "Firebase is not available";
            return;
        }

        _auth = FirebaseAuth.DefaultInstance;
        BindAuthEvents();
        _statusText.text = "";
        ShowAuthState();
        SetButtonInteractable(true);
    }

    private void OnStartButtonClicked()
    {
        SceneManager.LoadScene(_nextSceneName);
    }

    private async void OnSignUpButtonClicked()
    {
        _emailText.text = "";
        _passwordText.text = "";
        _nameText.text = "";
        string email = _emailInput.text.Trim();
        string password = _passwordInput.text.Trim();
        string playerName = _nameInput.text.Trim();
        if (string.IsNullOrEmpty(playerName))
        {
            _nameText.text = "Enter a name.";
            return;
        }

        SetButtonInteractable(false);
        _statusText.text = "Signing up...";

        try
        {
            AuthResult result = await _auth.CreateUserWithEmailAndPasswordAsync(
                email,
                password
            );

            await SetDisplayNameAsync(result.User, playerName);
            ShowAuthState();
            await SendVerificationMailAsync(result.User);

            Debug.Log($"LoginUI : 가입 완료 - {result.User.UserId} / {result.User.DisplayName}");
            _statusText.text = "";
        }
        catch (FirebaseException e)
        {
            AuthError errorCode = (AuthError)e.ErrorCode;
            if (errorCode == AuthError.MissingEmail || errorCode == AuthError.InvalidEmail)
            {
                _emailText.text = e.Message;
            }
            if (errorCode == AuthError.MissingPassword || errorCode == AuthError.WeakPassword)
            {
                _passwordText.text = e.Message;
            }
            _statusText.text = "Sign up failed.";

            Debug.LogWarning($"LoginUI : 가입 실패 - {errorCode} / {e.Message}");
        }

        SetButtonInteractable(true);
    }

    private async void OnLoginButtonClicked()
    {
        SetButtonInteractable(false);
        _statusText.text = "Logging in...";

        try
        {
            AuthResult result = await _auth.SignInWithEmailAndPasswordAsync(
                _emailInput.text.Trim(),
                _passwordInput.text.Trim()
            );

            Debug.Log($"LoginUI : 로그인 완료 - {result.User.UserId}");
            _statusText.text = "";
        }
        catch (FirebaseException e)
        {
            _nameText.text = "Log in Failed.";

            Debug.LogWarning($"LoginUI : 로그인 실패 - {(AuthError)e.ErrorCode} / {e.Message}");
        }

        SetButtonInteractable(true);
    }

    private async void OnCheckButtonClicked()
    {
        SetButtonInteractable(false);

        try
        {
            await _auth.CurrentUser.ReloadAsync();
            if (!_auth.CurrentUser.IsEmailVerified)
            {
                _verifyText.text = "Not verified";
            }

            ShowAuthState();
        }
        catch (FirebaseException e)
        {
            Debug.Log($"LoginUI : 인증 확인 실패 - {(AuthError)e.ErrorCode} / {e.Message}");
            _verifyText.text = "Failed to check.";
        }

        SetButtonInteractable(true);
    }

    private async void OnResendButtonClicked()
    {
        SetButtonInteractable(false);

        await SendVerificationMailAsync(_auth.CurrentUser);

        SetButtonInteractable(true);
    }

    private void OnLogOutButtonClicked()
    {
        _auth.SignOut();
        _emailInput.text = "";
        _emailText.text = "";
        _passwordInput.text = "";
        _passwordText.text = "";
        _nameText.text = "";
        _statusText.text = "Logged out.";
        _verifyText.text = "Verify User Email.";
        Debug.Log("LoginUI : 로그아웃");
    }

    private async Task SetDisplayNameAsync(FirebaseUser user, string name)
    {
        UserProfile profile = new();
        profile.DisplayName = name;
        await user.UpdateUserProfileAsync(profile);
    }

    private async Task SendVerificationMailAsync(FirebaseUser user)
    {
        try
        {
            await user.SendEmailVerificationAsync();

            Debug.Log($"LoginUI : 인증 메일 전송 - {user.Email}");
            _verifyText.text = $"Mail sent to {user.Email}";
        }
        catch (FirebaseException e)
        {
            Debug.LogWarning($"LoginUI : 인증 메일 전송실패 - {(AuthError)e.ErrorCode} / {e.Message}");
            _verifyText.text = "Failed to send mail";
        }
    }

    private void HandleStateChanged(object sender, EventArgs e)
    {
        ShowAuthState();
    }

    private void ShowAuthState()
    {
        FirebaseUser user = _auth.CurrentUser;
        bool isLoggedIn = user != null;
        bool isVerified = isLoggedIn && user.IsEmailVerified;

        _loginPanel.SetActive(!isLoggedIn);
        _verifyPanel.SetActive(isLoggedIn && !isVerified);
        _startPanel.SetActive(isVerified);

        if (!isLoggedIn) return;

        string userName = string.IsNullOrEmpty(user.DisplayName) ? user.Email : user.DisplayName;
        _statusText.text = $"Welcome! {userName}";
    }

    private void SetButtonInteractable(bool interactable)
    {
        _startButton.interactable = interactable;
        _signUpButton.interactable = interactable;
        _loginButton.interactable = interactable;
        _checkButton.interactable = interactable;
        _resendButton.interactable = interactable;
        _verifyLogOutButton.interactable = interactable;
    }
}
