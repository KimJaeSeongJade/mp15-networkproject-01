using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using TMPro;
using Unity.Netcode;
using Unity.Services.Authentication;
using Unity.Services.Core;
using Unity.Services.Multiplayer;
using UnityEngine;
using UnityEngine.UI;

public class LobbyUI : MonoBehaviour
{
    private const int MAX_PLAYER = 4;

    [Header("Lobby Panel")]
    [SerializeField] private GameObject _lobbyPanel;
    [SerializeField] private TMP_InputField _roomNameInput;
    [SerializeField] private TMP_InputField _roomCodeInput;
    [SerializeField] private Transform _roomList;
    [SerializeField] private Button _createButton;
    [SerializeField] private Button _refreshButton;
    [SerializeField] private Button _joinButton;
    [SerializeField] private Button _roomButtonPrefab;
    [SerializeField] private List<Button> _roomButtons;

    [Header("Room Panel")]
    [SerializeField] private RoomUI _roomUI;

    private ISession _session;

    // ------------------------------
    private void OnEnable()
    {
        BindButtonEvents();
        BindRoomPanelEvents();
    }
    private void Start()
    {
        BindNetworkEvents();
        RestoreRoom();
    }
    private void OnDisable()
    {
        UnbindButtonEvents();
        UnbindRoomPanelEvents();
    }
    private void OnDestroy() => UnbindNetworkEvents();
    // ------------------------------

    private void BindButtonEvents()
    {
        _createButton.onClick.AddListener(OnCreateButtonClicked);
        _refreshButton.onClick.AddListener(OnRefreshButtonClicked);
        _joinButton.onClick.AddListener(OnJoinButtonClicked);
    }

    private void UnbindButtonEvents()
    {
        _createButton.onClick.RemoveListener(OnCreateButtonClicked);
        _refreshButton.onClick.RemoveListener(OnRefreshButtonClicked);
        _joinButton.onClick.RemoveListener(OnJoinButtonClicked);
    }

    private void BindRoomPanelEvents()
    {
        _roomUI.OnLeft += HandleRoomLeft;
    }

    private void UnbindRoomPanelEvents()
    {
        _roomUI.OnLeft -= HandleRoomLeft;
    }

    private void BindNetworkEvents()
    {
        NetworkManager.Singleton.OnConnectionEvent += HandleConnectionEvent;
    }

    private void UnbindNetworkEvents()
    {
        if (NetworkManager.Singleton == null) return;

        NetworkManager.Singleton.OnConnectionEvent -= HandleConnectionEvent;
    }

    private async void OnCreateButtonClicked()
    {
        if (!TryReadRoomName(out string roomName)) return;

        SetButtonsInteractable(false);

        try
        {
            await SignInAsync();
            _session = await CreateSessionAsync(roomName);
            ShowRoomPanel();
            HideLobbyPanel();
        }
        catch (ServicesInitializationException e)
        {
            Debug.LogError($"LobbyUI : 서비스 초기화 실패 - {e.Message}");

            SetButtonsInteractable(true);
        }
        catch (SessionException e)
        {
            Debug.LogError($"LobbyUI : 방 생성 실패 - {e.Error} / {e.Message}");

            SetButtonsInteractable(true);
        }
        catch (RequestFailedException e)
        {
            Debug.LogError($"LobbyUI : 로그인 실패 - {e.Message}");

            SetButtonsInteractable(true);
        }
    }

    private async void OnRefreshButtonClicked()
    {
        SetButtonsInteractable(false);

        try
        {
            await SignInAsync();
            IList<ISessionInfo> sessions = await QuerySessionAsync();
            ShowRoomList(sessions);
        }
        catch (ServicesInitializationException e)
        {
            Debug.LogError($"LobbyUI : 서비스 초기화 실패 - {e.Message}");
        }
        catch (SessionException e)
        {
            Debug.LogError($"LobbyUI : 방 목록 조회 실패 - {e.Error} / {e.Message}");
        }
        catch (RequestFailedException e)
        {
            Debug.LogError($"LobbyUI : 로그인 실패 - {e.Message}");
        }

        SetButtonsInteractable(true);
    }

    private async void OnJoinButtonClicked()
    {
        if (!TryReadRoomCode(out string roomCode)) return;

        SetButtonsInteractable(false);

        try
        {
            await SignInAsync();
            _session = await MultiplayerService.Instance.JoinSessionByCodeAsync(roomCode);
            ShowRoomPanel();
            HideLobbyPanel();
        }
        catch (ServicesInitializationException e)
        {
            Debug.LogError($"LobbyUI : 서비스 초기화 실패 - {e.Message}");

            SetButtonsInteractable(true);
        }
        catch (SessionException e)
        {
            Debug.LogError($"LobbyUI : 방 참가 실패 - {e.Error} / {e.Message}");

            SetButtonsInteractable(true);
        }
        catch (RequestFailedException e)
        {
            Debug.LogError($"LobbyUI : 로그인 실패 - {e.Message}");

            SetButtonsInteractable(true);
        }
    }

    private async void OnRoomButtonClicked(string sessionId)
    {
        SetButtonsInteractable(false);

        try
        {
            _session = await MultiplayerService.Instance.JoinSessionByIdAsync(sessionId);
            ShowRoomPanel();
            HideLobbyPanel();
        }
        catch (SessionException e)
        {
            Debug.Log($"LobbyUI : 방 참가 실패 - {e.Error} / {e.Message}");

            SetButtonsInteractable(true);
        }
    }

    private bool TryReadRoomName(out string roomName)
    {
        roomName = _roomNameInput.text.Trim();

        if (!string.IsNullOrEmpty(roomName)) return true;

        Debug.LogWarning($"LobbyUI : 방 이름을 입력하세요");
        return false;
    }

    private bool TryReadRoomCode(out string roomCode)
    {
        roomCode = _roomCodeInput.text.Trim();

        if (!string.IsNullOrEmpty(roomCode)) return true;

        Debug.LogWarning($"LobbyUI : 방 코드를 입력하세요");
        return false;
    }

    private async Task SignInAsync()
    {
        if (UnityServices.State != ServicesInitializationState.Initialized)
        {
            await UnityServices.InitializeAsync();
        }

        if (!AuthenticationService.Instance.IsSignedIn)
        {
            await AuthenticationService.Instance.SignInAnonymouslyAsync();

            Debug.Log($"LobbyUI : 로그인 완료, PlayerId {AuthenticationService.Instance.PlayerId}");
        }
    }

    private async Task<ISession> CreateSessionAsync(string roomName)
    {
        SessionOptions options = new();
        options.Name = roomName;
        options.MaxPlayers = MAX_PLAYER;

        IHostSession session = await MultiplayerService.Instance.CreateSessionAsync(options.WithRelayNetwork());

        return session;
    }

    private async Task<IList<ISessionInfo>> QuerySessionAsync()
    {
        QuerySessionsOptions options = new();
        FilterOption filter = new(FilterField.IsLocked, "false", FilterOperation.Equal);
        options.FilterOptions.Add(filter);

        QuerySessionsResults results = await MultiplayerService.Instance.QuerySessionsAsync(options);

        return results.Sessions;
    }

    private void ShowRoomList(IList<ISessionInfo> sessions)
    {
        if (_roomList.childCount > 0)
        {
            foreach (Transform child in _roomList)
            {
                Destroy(child.gameObject);
            }
        }

        _roomButtons.Clear();
        for (int i = 0; i < sessions.Count; i++)
        {
            Button roomButton = Instantiate(_roomButtonPrefab, _roomList);
            SetRoomButton(roomButton, sessions[i]);
            _roomButtons.Add(roomButton);
        }
    }

    private void SetRoomButton(Button roomButton, ISessionInfo info)
    {
        int playerCount = info.MaxPlayers - info.AvailableSlots;
        roomButton.GetComponentInChildren<TextMeshProUGUI>().text = $"{info.Name} - ({playerCount}/{info.MaxPlayers})";

        string sessionId = info.Id;
        roomButton.onClick.RemoveAllListeners();
        roomButton.onClick.AddListener(() => OnRoomButtonClicked(sessionId));
    }

    private void ShowRoomPanel()
    {
        _roomUI.Open(_session);
    }

    private void ShowLobbyPanel()
    {
        _lobbyPanel.SetActive(true);
    }

    private void HideLobbyPanel()
    {
        SetButtonsInteractable(true);
        _lobbyPanel.SetActive(false);
    }

    private void HandleConnectionEvent(NetworkManager networkManager, ConnectionEventData eventData)
    {
        Debug.Log($"LobbyUI : {eventData.EventType}, 클라이언트 {eventData.ClientId}");
    }

    private void SetButtonsInteractable(bool isInteractable)
    {
        _createButton.interactable = isInteractable;
        _refreshButton.interactable = isInteractable;
        _joinButton.interactable = isInteractable;

        if (_roomButtons.Count > 0)
        {
            foreach (Button roomButton in _roomButtons)
            {
                roomButton.interactable = isInteractable;
            }
        }
    }

    private void HandleRoomLeft()
    {
        _session = null;
        ShowLobbyPanel();
    }

    private void RestoreRoom()
    {
        if (!NetworkManager.Singleton.IsListening) return;

        _session = MultiplayerService.Instance.Sessions.Values.FirstOrDefault();
        if (_session == null) return;

        HideLobbyPanel();
        ShowRoomPanel();
    }
}
