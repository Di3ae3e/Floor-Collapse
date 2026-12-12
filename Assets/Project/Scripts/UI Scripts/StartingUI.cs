using System;
using System.Collections;
using System.Threading.Tasks;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class StartingUI : MonoBehaviour
{
    [Header("Panels")]
    [SerializeField] private GameObject buttonsPanel;
    [SerializeField] private GameObject hostStartPanel;
    [SerializeField] private GameObject clientStartPanel;
    [SerializeField] private GameObject errorPanel;

    [Header("Buttons")]
    [SerializeField] private Button hostButton;
    [SerializeField] private Button clientButton;
    [SerializeField] private Button disconnectButton;

    [Header("Text related")]
    [SerializeField] private TMP_InputField codeInputField;
    [SerializeField] private TMP_Text joinCodeText;
    [SerializeField] private TMP_Text errorMessageText;

    [SerializeField]
    [Tooltip("Duration in seconds")]
    private float errorPanelDuration;

    [SerializeField] private RelayConnection connection;


    private void OnEnable()
    {
        connection.GetJoinCode += DisplayJoinCode;
    }
    private void OnDisable()
    {
        connection.GetJoinCode -= DisplayJoinCode;
    }
    private void Start()
    {
        hostButton.onClick.AddListener(OnHostButtonClick);
        clientButton.onClick.AddListener(OnClientButtonClick);
        disconnectButton.onClick.AddListener(OnDisconnectButtonClick);

        if (connection == null)
            connection = GameObject.FindAnyObjectByType<RelayConnection>();
    }
    private void OnHostButtonClick() => _ = HostButton();
    private void OnClientButtonClick() => _ = ClientButton();
    private void OnDisconnectButtonClick()
    {
        connection.DisconnectClient();
    }
    private void DisplayJoinCode(string joinCode)
    {
        joinCodeText.SetText(joinCode);
    }
    private async Task HostButton()
    {
        try
        {
            hostStartPanel?.SetActive(true);
            await connection.HostStart();
            buttonsPanel.SetActive(false);
        }
        catch (Exception exc)
        {
            StartCoroutine(ShowErrorPanel(exc.Message));
            buttonsPanel.SetActive(true);
        }
        finally
        {
            hostStartPanel?.SetActive(false);
        }
    }
    private async Task ClientButton()
    {
        try
        {
            clientStartPanel.SetActive(true);
            await connection.ClientStart(codeInputField.text);
            buttonsPanel.SetActive(false);
        }
        catch (Exception exc)
        {
            StartCoroutine(ShowErrorPanel(exc.Message));
            buttonsPanel.SetActive(true);
        }
        finally
        {
            clientStartPanel.SetActive(false);
        }
    }
    private IEnumerator ShowErrorPanel(string errorMessage)
    {
        errorPanel.SetActive(true);
        errorMessageText.SetText(errorMessage);
        yield return new WaitForSeconds(errorPanelDuration);
        errorPanel.SetActive(false);
    }
}
