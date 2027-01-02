using Unity.Netcode;
using UnityEngine;
using UnityEngine.UI;

public class ClientTester : MonoBehaviour
{
    [SerializeField] private Button _clientButton;
    [SerializeField] private Button _hostButton;
    
    
    public void OnClickClient()
    {
        NetworkManager.Singleton.StartClient();
        _clientButton.gameObject.SetActive(false);
        _hostButton.gameObject.SetActive(false);
    }

    public void OnClickHost()
    {
        NetworkManager.Singleton.StartHost();
        _hostButton.gameObject.SetActive(false);
        _clientButton.gameObject.SetActive(false);
    }
    
}
