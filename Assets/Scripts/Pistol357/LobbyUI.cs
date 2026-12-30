using System.Collections.Generic;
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

    [Header("Room Panel")]
    [SerializeField] private RoomPanel _roomPanel;

    private ISession _session;

    // ------------------------------
    private void OnEnable() => BindButtonEvents();
    private void Start() => BindNetworkEvents();
    private void OnDisable() => UnbindButtonEvents();
    private void OnDestroy() => UnbindNetworkEvents();
    // ------------------------------

    private void BindButtonEvents()
    {
        _createButton.onClick.AddListener(OnCreateButtonClicked);
        _refreshButton.onClick.AddListener(OnRefreshButtonClicked);
    }

    private void UnbindButtonEvents()
    {
        _createButton.onClick.RemoveListener(OnCreateButtonClicked);
        _refreshButton.onClick.RemoveListener(OnRefreshButtonClicked);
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
            HideSessionPanel();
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
            ShowSessionList(sessions);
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

    private async void OnRoomButtonClicked(string sessionId)
    {
        SetButtonsInteractable(false);

        try
        {
            _session = await MultiplayerService.Instance.JoinSessionByIdAsync(sessionId);
            ShowRoomPanel();
            HideSessionPanel();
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
        // options.Count = _listSize;
        FilterOption filter = new(FilterField.IsLocked, "false", FilterOperation.Equal);
        options.FilterOptions.Add(filter);

        QuerySessionsResults results = await MultiplayerService.Instance.QuerySessionsAsync(options);

        return results.Sessions;
    }

    private void ShowSessionList(IList<ISessionInfo> sessions)
    {
        if (_roomList.childCount > 0)
        {
            foreach (Transform child in _roomList)
            {
                Destroy(child.gameObject);
            }
        }

        for (int i = 0; i < sessions.Count; i++)
        {
            Button roomButton = Instantiate(_roomButtonPrefab, _roomList);
            SetRoomButton(roomButton, sessions[i]);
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
        _roomPanel.Open(_session);
    }

    private void HideSessionPanel()
    {
        SetButtonsInteractable(true);
        _lobbyPanel.SetActive(false);
    }

    private void HandleConnectionEvent(NetworkManager networkManager, ConnectionEventData eventData)
    {
        Debug.Log($"SessionUI : {eventData.EventType}, 클라이언트 {eventData.ClientId}");
    }

    private void SetButtonsInteractable(bool interactable)
    {
        _createButton.interactable = interactable;
        _refreshButton.interactable = interactable;
        _joinButton.interactable = interactable;
    }
}
