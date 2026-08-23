using UnityEngine;
using UnityEngine.UI;

public class LoginUI : MonoBehaviour
{
    private Button loginButton;
    private Button sendButton;

    private void Start()
    {
        loginButton = transform.Find("ConnectButton").GetComponent<Button>();
        loginButton.onClick.AddListener(Connect);

        sendButton = transform.Find("SendButton").GetComponent<Button>();
        sendButton.onClick.AddListener(Send);
    }

    private void Connect()
    {
        Debug.Log("Connecting to The Server");
    }

    private void Send()
    {
        Debug.Log("Sending Message to the Server");
    }
}
