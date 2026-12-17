using System.Collections;
using TMPro;
using Unity.Netcode;
using UnityEngine;
using UnityEngine.UI;

public class GameUI : MonoBehaviour
{
    [SerializeField] private Button startGameButton;
    [SerializeField] private TMP_Text gameResultText;
    [SerializeField] private TMP_Text countDownText;
    [SerializeField] private DeathPlane deathPlane;
    [SerializeField] private GameManager gameManager;

    private void OnEnable()
    {
        Debug.Log(GameManager.Instance == null);
        Debug.Log(GameManager.Instance?.networkCountDown == null);
        //GameManager.Instance.networkCountDown.OnValueChanged += UpdateCountDownText;
        StartCoroutine(WaitForGameManager());
        deathPlane.OnPlayerEleminated += OnPlayerEleminated;
        //GameManager.Instance
    }
    private void OnDisable()
    {
        if (GameManager.Instance != null)
            GameManager.Instance.networkCountDown.OnValueChanged -= UpdateCountDownText;
        deathPlane.OnPlayerEleminated -= OnPlayerEleminated;
    }
    private void Awake()
    {
        startGameButton.onClick.AddListener(OnStartGameButtonClick);
    }
    private void OnStartGameButtonClick()
    {
        //ProjectSceneManager.Instance.LoadNewScene("Game Scene");
        gameManager.StartGame();
    }
    private void UpdateCountDownText(int oldValue, int newValue)
    {
        countDownText.SetText(newValue.ToString());
        if (newValue == 1)
            StartCoroutine(CountDownEndRoutine());

    }
    private void OnPlayerEleminated(NetworkObject obj)
    {
        StartCoroutine(ShowEleminationTextRoutine());
    }
    private IEnumerator CountDownEndRoutine()
    {
        yield return new WaitForSeconds(1);
        countDownText.SetText("GO!");
        countDownText.SetText("");
    }
    public IEnumerator ShowEleminationTextRoutine()
    {
        gameResultText?.gameObject.SetActive(true);
        gameResultText?.SetText("=== YOU LOSE ===");
        yield return new WaitForSeconds(3);
        gameResultText?.gameObject.SetActive(false);
    }
    public IEnumerator ShowWinTextRoutine()
    {
        gameResultText?.gameObject.SetActive(true);
        gameResultText?.SetText("=== WIN ===");
        yield return new WaitForSeconds(3);
        gameResultText?.gameObject.SetActive(false);
    }
    private IEnumerator WaitForGameManager()
    {
        yield return new WaitUntil(() => GameManager.Instance != null);
        GameManager.Instance.networkCountDown.OnValueChanged += UpdateCountDownText;

        Debug.Log(GameManager.Instance != null ? "GameManger != null" : "GameManager == null");
    }
}
