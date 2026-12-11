using UnityEngine;
using UnityEngine.UI;
using System.Collections;
using TMPro;

public class UIManager : MonoBehaviour
{
    public TurnManager turnManager;

    public GameObject battleHUDPanel;
    public TextMeshProUGUI playerHealthText;
    public TextMeshProUGUI playerChargeText;
    public TextMeshProUGUI enemyHealthText;
    public TextMeshProUGUI currentPhaseText;

    public TextMeshProUGUI statusMessageText;
    Coroutine clearMessageCoroutine;

    public GameObject guideMenuPanel;
    public Button startBattleButton;

    public GameObject endScreenPanel;
    public TextMeshProUGUI endScreenTitleText;
    public Button playAgainButton;

    void Start()
    {
        if (startBattleButton != null)
        {
            startBattleButton.onClick.RemoveAllListeners();
            startBattleButton.onClick.AddListener(OnStartBattleClicked);
        }
        if (playAgainButton != null)
        {
            playAgainButton.onClick.RemoveAllListeners();
            playAgainButton.onClick.AddListener(OnStartBattleClicked);
        }

        ShowGuideMenu();
    }

    void Update()
    {
        if (!turnManager.isGameOver && battleHUDPanel != null && battleHUDPanel.activeSelf)
        {
            UpdateHUD();
        }
    }

    public void ShowGuideMenu() // disables other GUIs
    {
        if (guideMenuPanel != null) guideMenuPanel.SetActive(true);
        if (endScreenPanel != null) endScreenPanel.SetActive(false);
        if (battleHUDPanel != null) battleHUDPanel.SetActive(false);
        if (startBattleButton != null) startBattleButton.gameObject.SetActive(true);
        if (turnManager.playerUI != null) turnManager.playerUI.DisplayCards(false);
    }

    public void OnStartBattleClicked()
    {
        if (guideMenuPanel != null) guideMenuPanel.SetActive(false);
        if (endScreenPanel != null) endScreenPanel.SetActive(false);
        if (startBattleButton != null) startBattleButton.gameObject.SetActive(false);
        if (battleHUDPanel != null) battleHUDPanel.SetActive(true);
        turnManager.StartBattle();
    }

    public void UpdateHUD()
    {
        if (turnManager == null || turnManager.units == null || turnManager.units.Count < 2) return;

        Unit player = turnManager.units[(int)TurnManager.Units.Player];
        Unit enemy = turnManager.units[(int)TurnManager.Units.Enemy];

        if (playerHealthText != null) playerHealthText.text = $"Player HP: {player.health}";
        if (playerChargeText != null) playerChargeText.text = $"Charge: {player.charge}";
        if (enemyHealthText != null) enemyHealthText.text = $"Enemy HP: {enemy.health}";
        if (currentPhaseText != null) currentPhaseText.text = $"{turnManager.currentUnit}'s Turn - {turnManager.currentPhase} Phase";
    }

    public void ShowStatusMessage(string message, float duration = 2.5f)
    {
        if (statusMessageText == null) return;

        if (clearMessageCoroutine != null) StopCoroutine(clearMessageCoroutine);

        statusMessageText.text = message;
        clearMessageCoroutine = StartCoroutine(ClearStatusMessageAfterDelay(duration));
    }

    IEnumerator ClearStatusMessageAfterDelay(float delay)
    {
        yield return new WaitForSeconds(delay);
        if (statusMessageText != null) statusMessageText.text = "";
    }

    public void ShowEndScreen(string resultText)
    {
        if (endScreenPanel != null)
        {
            endScreenPanel.SetActive(true);
            if (endScreenTitleText != null) endScreenTitleText.text = resultText;
        }
        if (battleHUDPanel != null) battleHUDPanel.SetActive(false);
        if (startBattleButton != null) startBattleButton.gameObject.SetActive(true);
    }
}
