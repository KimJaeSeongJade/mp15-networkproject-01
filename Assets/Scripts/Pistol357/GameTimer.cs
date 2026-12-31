using System.Collections.Generic;
using System.Threading.Tasks;
using TMPro;
using Unity.Netcode;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameTimer : NetworkBehaviour
{
    [SerializeField] private string _gameSceneName = "GameScene";
    [SerializeField] private int _gameSeconds;
    [SerializeField] private TextMeshProUGUI _readyCountText;
    [SerializeField] private TextMeshProUGUI _timerText;

    private NetworkVariable<int> _remainSeconds = new(0);

    // ------------------------------
    public override void OnNetworkSpawn()
    {
        BindValueEvents();
        InitServerTimer();
    }
    public override void OnNetworkDespawn()
    {
        UnbindValueEvents();
        UnbindSceneEvents();
    }
    // ------------------------------

    private void InitServerTimer()
    {
        if (!IsServer) return;

        _remainSeconds.Value = _gameSeconds;
        BindSceneEvents();
    }

    private void BindSceneEvents()
    {
        NetworkManager.SceneManager.OnLoadEventCompleted += HandleLoadEventCompleted;
    }

    private void UnbindSceneEvents()
    {
        if (!IsServer) return;
        if (NetworkManager.SceneManager == null) return;

        NetworkManager.SceneManager.OnLoadEventCompleted -= HandleLoadEventCompleted;
    }

    private void HandleLoadEventCompleted(string sceneName, LoadSceneMode loadSceneMode, List<ulong> clientsCompleted, List<ulong> clientsTimeOut)
    {
        if (sceneName != _gameSceneName) return;

        ReadyAsync();
    }

    private void BindValueEvents()
    {
        _remainSeconds.OnValueChanged += HandleRemainingSecondsChanged;
    }

    private void UnbindValueEvents()
    {
        _remainSeconds.OnValueChanged -= HandleRemainingSecondsChanged;
    }

    private void HandleRemainingSecondsChanged(int prev, int curr)
    {
        ShowRemainingSeconds(curr);
    }

    private void ShowRemainingSeconds(int sec)
    {
        _timerText.text = $"Time : {sec}";
    }

    private async void ReadyAsync()
    {
        int count = 3;

        while (count > 0)
        {
            ShowReadyCount(count);
            count--;
            await Task.Delay(1000);
        }

        StartGame();
    }

    private void StartGame()
    {
        _readyCountText.text = "";
        CountdownAsync();
    }

    private async void CountdownAsync()
    {
        while (_remainSeconds.Value > 0)
        {
            await Task.Delay(1000);
            _remainSeconds.Value--;
        }
    }

    private void ShowReadyCount(int count)
    {
        _readyCountText.text = $"{count}";
    }
}
