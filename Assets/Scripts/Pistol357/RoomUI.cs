using Firebase.Auth;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using TMPro;
using Unity.Services.Multiplayer;
using UnityEngine;
using UnityEngine.UI;

public class RoomUI : MonoBehaviour
{
    private const int MIN_PLAYER = 4;
    private const int ID_LENGTH = 5;

    [SerializeField] private string _nameKey = "name";
    [SerializeField] private string _readyKey = "ready";
    [SerializeField] private string _readyTrue = "true";
    [SerializeField] private string _readyFalse = "false";

    [Header("Room Panel")]
    [SerializeField] private GameObject _roomPanel;
    [SerializeField] private TextMeshProUGUI _roomNameText;
    [SerializeField] private TextMeshProUGUI _roomCodeText;
    [SerializeField] private Button _readyButton;
    [SerializeField] private Button _startButton;
    [SerializeField] private Button _leaveButton;

    [Header("Player")]
    [SerializeField] private List<GameObject> _players;
    [SerializeField] private List<TextMeshProUGUI> _playerIdTexts;
    [SerializeField] private List<TextMeshProUGUI> _readyTexts;

    private ISession _session;
    private bool _isSaving;
    private bool _isStarting;

    public event Action OnLeft;

    // ------------------------------
    private void OnEnable() => BindButtonEvents();
    private void OnDisable() => UnbindButtonEvents();
    private void OnDestroy() => UnbindSessionEvents();
    // ------------------------------

    public void Open(ISession session)
    {
        _session = session;
        _isSaving = false;
        _isStarting = false;
        _roomPanel.SetActive(true);
        BindSessionEvents();
        ShowRoom();
        SaveMyName();
    }

    private void BindButtonEvents()
    {
        _readyButton.onClick.AddListener(OnReadyButtonClicked);
        _startButton.onClick.AddListener(OnStartButtonClicked);
        _leaveButton.onClick.AddListener(OnLeaveButtonClicked);
    }

    private void UnbindButtonEvents()
    {
        _readyButton.onClick.RemoveListener(OnReadyButtonClicked);
        _startButton.onClick.RemoveListener(OnStartButtonClicked);
        _leaveButton.onClick.RemoveListener(OnLeaveButtonClicked);
    }

    private void BindSessionEvents()
    {
        _session.Changed += HandleSessionChanged;
    }

    private void UnbindSessionEvents()
    {
        if (_session == null) return;

        _session.Changed -= HandleSessionChanged;
    }

    private void HandleSessionChanged()
    {
        if (_session.State != SessionState.Connected)
        {
            CloseRoom();
            return;
        }

        ShowRoom();
    }

    private async void OnReadyButtonClicked()
    {
        _isSaving = true;
        ShowRoom();

        try
        {
            string value = IsReady(_session.CurrentPlayer) ? _readyFalse : _readyTrue;
            PlayerProperty property = new(value, VisibilityPropertyOptions.Member);
            _session.CurrentPlayer.SetProperty(_readyKey, property);

            await _session.SaveCurrentPlayerDataAsync();
        }
        catch (SessionException e)
        {
            Debug.LogError($"RoomUI : 준비 상태 저장 실패 - {e.Error} / {e.Message}");
        }

        _isSaving = false;

        if (_session != null) ShowRoom();
    }

    private async void OnStartButtonClicked()
    {
        if (!CanStartGame()) return;

        _isStarting = true;
        ShowRoom();

        try
        {
            await LockSessionAsync();
            GameManager.Instance.GameStart();
        }
        catch (SessionException e)
        {
            Debug.LogError($"RoomUI : 방 잠금 실패 - {e.Error} / {e.Message}");

            _isStarting = false;
            if (_session != null) ShowRoom();
        }
    }

    private async void OnLeaveButtonClicked()
    {
        try
        {
            await LeaveSessionAsync();

            Debug.Log("RoomUI : 방에서 나감");

            CloseRoom();
        }
        catch (SessionException e)
        {
            Debug.Log($"RoomUI : 방 나가기 실패 - {e.Error} / {e.Message}");
        }
    }

    private async Task LeaveSessionAsync()
    {
        if (_session.IsHost)
        {
            await _session.AsHost().DeleteAsync();
            return;
        }

        await _session.LeaveAsync();
    }

    private async Task LockSessionAsync()
    {
        IHostSession host = _session.AsHost();
        host.IsLocked = true;
        await host.SavePropertiesAsync();

        Debug.Log("RoomUI : 방 잠금");
    }

    private async Task UnlockSessionAsync()
    {
        if (_session == null || !_session.IsHost || !_session.IsLocked) return;

        IHostSession host = _session.AsHost();
        host.IsLocked = false;
        await host.SavePropertiesAsync();

        Debug.Log("RoomUI : 방 잠금 해제");
    }

    private void ShowRoom()
    {
        _roomNameText.text = _session.Name;
        _roomCodeText.text = _session.Code;
        ShowPlayers();
        ShowStartButton();
    }

    private void ShowPlayers()
    {
        IReadOnlyList<IReadOnlyPlayer> players = _session.Players;

        for (int i = 0; i < _players.Count; i++)
        {
            bool hasPlayer = i < players.Count;
            _players[i].SetActive(hasPlayer);

            if (!hasPlayer) continue;

            SetPlayer(i, players[i]);
        }
    }

    private void ShowStartButton()
    {
        _startButton.gameObject.SetActive(_session.IsHost);
        _readyButton.gameObject.SetActive(!_session.IsHost);
        _startButton.interactable = CanStartGame();
    }

    private void CloseRoom()
    {
        if (_session == null) return;

        UnbindSessionEvents();
        _session = null;
        _roomPanel.SetActive(false);
        OnLeft?.Invoke();
    }

    private void SetPlayer(int index, IReadOnlyPlayer player)
    {
        _playerIdTexts[index].text = $"{ResolvePlayerName(player)}";
        _readyTexts[index].text = player.Id == _session.Host ? "(Host)" : IsReady(player) ? "Ready" : "Not Ready";
    }

    private bool IsReady(IReadOnlyPlayer player)
    {
        if (!player.Properties.TryGetValue(_readyKey, out PlayerProperty property)) return false;

        return property.Value == _readyTrue;
    }

    private bool CanStartGame()
    {
        if (!_session.IsHost || _isStarting || _isSaving) return false;

        return AreAllPlayersReady();
    }

    private bool AreAllPlayersReady()
    {
        IReadOnlyList<IReadOnlyPlayer> players = _session.Players;
        if (players.Count < MIN_PLAYER) return false;

        foreach (IReadOnlyPlayer player in players)
        {
            if (player.Id != _session.Host && !IsReady(player)) return false;
        }

        return true;
    }

    private async void SaveMyName()
    {
        _isSaving = true;
        ShowRoom();

        try
        {
            PlayerProperty nameProperty = new(ResolveMyName(), VisibilityPropertyOptions.Member);
            PlayerProperty readyProperty = new(_readyFalse, VisibilityPropertyOptions.Member);
            _session.CurrentPlayer.SetProperty(_nameKey, nameProperty);
            _session.CurrentPlayer.SetProperty(_readyKey, readyProperty);

            await _session.SaveCurrentPlayerDataAsync();

            Debug.Log($"RoomUI : 이름 저장 - {nameProperty.Value}");

            await UnlockSessionAsync();
        }
        catch (SessionException e)
        {
            Debug.LogError($"RoomUI : 이름 저장 실패 - {e.Error} / {e.Message}");
        }

        _isSaving = false;
        if (_session != null) ShowRoom();
    }

    private string ResolveMyName()
    {
        FirebaseUser user = FirebaseAuth.DefaultInstance.CurrentUser;
        return user == null ? "" : user.DisplayName;
    }

    private string ResolvePlayerName(IReadOnlyPlayer player)
    {
        string shortId = player.Id.Substring(0, ID_LENGTH);
        if (!player.Properties.TryGetValue(_nameKey, out PlayerProperty property))
        {
            return shortId;
        }

        return string.IsNullOrEmpty(property.Value) ? shortId : property.Value;
    }
}
