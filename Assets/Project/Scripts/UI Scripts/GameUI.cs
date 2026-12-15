using System.Collections;
using TMPro;
using Unity.Netcode;
using UnityEngine;

public class GameUI : MonoBehaviour
{
    [SerializeField] private TMP_Text gameResultText;
    [SerializeField] private TMP_Text countDownText;
    [SerializeField] private DeathPlane deathPlane;

    private void OnEnable()
    {
        GameManager.Instance.networkCountDown.OnValueChanged += UpdateCountDownText;
        deathPlane.OnPlayerEleminated += OnPlayerEleminated;
        //GameManager.Instance
    }
    private void OnDisable()
    {
        GameManager.Instance.networkCountDown.OnValueChanged -= UpdateCountDownText;
    }
    private void UpdateCountDownText(int oldValue, int newValue)
    {
        if (newValue == 0)
            StartCoroutine(CountDownEndRoutine());
        else
            countDownText.SetText(newValue.ToString());
    }
    private void OnPlayerEleminated(NetworkObject obj)
    {
        StartCoroutine(ShowEleminationTextRoutine());
    }
    private IEnumerator CountDownEndRoutine()
    {
        countDownText.SetText("GO!");
        yield return new WaitForSeconds(1);
        countDownText.SetText("");
    }
    private IEnumerator ShowEleminationTextRoutine()
    {
        gameResultText?.gameObject.SetActive(true);
        gameResultText?.SetText("=== YOU LOSE ===");
        yield return new WaitForSeconds(3);
        gameResultText?.gameObject.SetActive(false);
    }
}
