using UnityEngine;
using UnityEngine.UI;

public class LoginUI : MonoBehaviour
{
    private Button loginButton;
    private Button sendButton;

    private void Start()
    {
        loginButton = transform.Find("ConnectButton")?.GetComponent<Button>();

        if (loginButton == null)
        {
            Debug.LogError("ConnectButton not found!");
            return;
        }

        loginButton.onClick.AddListener(Connect);

        sendButton = transform.Find("SendButton")?.GetComponent<Button>();

        if (sendButton == null)
        {
            Debug.LogError("SendButton not found!");
            return;
        }

        sendButton.onClick.AddListener(Send);

        Debug.Log("LoginUI initialized!");
    }

    private void Connect()
    {
        Debug.Log("Connect button clicked!");

        if (NetworkClient.Instance == null)
        {
            Debug.LogError("NetworkClient.Instance is NULL!");
            return;
        }

        NetworkClient.Instance.Connect();
    }

    private void Send()
    {
        Debug.Log("Sending Message to the Server");
    }
}