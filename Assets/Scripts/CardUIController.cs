using NUnit.Framework;
using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;
using UnityEngine.EventSystems;

public class CardUIController : MonoBehaviour
{
    public GameObject gui;
    public Button[] cards;
    public Button endPhaseButton;
    public TurnManager turnManager;
    public CardsDatabase database;
    public UIManager uiManager;

    List<HexTile> highlightedTiles = new List<HexTile>();

    public void DisplayCards(bool isActive)
    {
        if (gui != null) gui.SetActive(isActive);
        if (isActive) RefreshHandUI();
    }

    public void RefreshHandUI()
    {
        Unit playerUnit = turnManager.units[(int)TurnManager.Units.Player];
        List<int> hand = playerUnit.cardsInHand;

        for (int i = 0; i < cards.Length; i++)
        {
            if (cards[i] == null) continue;

            if (i < hand.Count)
            {
                cards[i].gameObject.SetActive(true);

                int cardId = hand[i];
                if (cardId >= 0 && cardId < database.masterList.Length)
                {
                    CardData cardData = database.masterList[cardId];

                    Image buttonImage = cards[i].GetComponent<Image>();
                    if (buttonImage != null && cardData.cardSprite != null) buttonImage.sprite = cardData.cardSprite;

                    cards[i].onClick.RemoveAllListeners();

                    int capturedCardId = cardId, capturedHandIndex = i;

                    cards[i].onClick.AddListener(() => OnCardButtonClicked(capturedCardId, playerUnit));
                    SetupCardHoverTriggers(cards[i].gameObject, capturedCardId, playerUnit);
                }
            }
            else
            {
                cards[i].gameObject.SetActive(false);
            }
        }
        if (endPhaseButton != null)
        {
            endPhaseButton.gameObject.SetActive(true);
            endPhaseButton.onClick.RemoveAllListeners();
            endPhaseButton.onClick.AddListener(OnEndTurnButton);
        }
        RestoreHighlight();
    }

    void SetupCardHoverTriggers(GameObject cardObject, int cardId, Unit playerUnit)
    {
        EventTrigger trigger = cardObject.GetComponent<EventTrigger>();
        if (trigger == null) trigger = cardObject.AddComponent<EventTrigger>();

        trigger.triggers.Clear();

        EventTrigger.Entry entryEnter = new EventTrigger.Entry();
        entryEnter.eventID = EventTriggerType.PointerEnter;
        entryEnter.callback.AddListener((data) => { HighlightAttackRange(cardId, playerUnit); });
        trigger.triggers.Add(entryEnter);

        EventTrigger.Entry entryExit = new EventTrigger.Entry();
        entryExit.eventID = EventTriggerType.PointerExit;
        entryExit.callback.AddListener((data) => { RestoreHighlight(); });
        trigger.triggers.Add(entryExit);
    }

    void RestoreHighlight()
    {
        ClearHighlight();
        if (turnManager.currentPhase == TurnManager.Phase.Main) HighlightMoveRange(turnManager.units[(int)TurnManager.Units.Player]);
    }

    void HighlightMoveRange(Unit playerUnit)
    {
        ClearHighlight();
        BoardManager board = turnManager.GetComponent<BoardManager>();
        HexTile playerTile = board.GetCurrentTile(playerUnit);
        if (playerTile != null && board != null)
        {
            highlightedTiles = board.GetTilesInRange(playerTile, playerUnit.charge/3, true);

            foreach (HexTile tile in highlightedTiles)
            {
                if (tile != null) tile.SetMaterial(1);
            }
        }
    }

    void HighlightAttackRange(int cardId, Unit playerUnit)
    {
        ClearHighlight();
        BoardManager board = turnManager.GetComponent<BoardManager>();
        HexTile playerTile = board.GetCurrentTile(playerUnit);
        CardData cardData = database.masterList[cardId];

        if (playerTile != null && board != null)
        {
            highlightedTiles = board.GetTilesInRange(playerTile, cardData.range, false);

            foreach (HexTile tile  in highlightedTiles)
            {
                if (tile != null) tile.SetMaterial(2);
            }
        }
    }
    void ClearHighlight()
    {
        foreach (HexTile tile in highlightedTiles)
            if (tile != null) tile.SetMaterial(0);
        highlightedTiles.Clear();
    }

    void OnCardButtonClicked(int cardId, Unit playerUnit)
    {
        Unit enemyUnit = turnManager.units[(int)TurnManager.Units.Enemy];
        BoardManager board = turnManager.GetComponent<BoardManager>();

        // for prototyping purposes, attacks auto-target
        HexTile targetTile = board.GetCurrentTile(enemyUnit);

        bool success = database.TryPlayCard(cardId, playerUnit, enemyUnit, targetTile, board, out string failureReason);

        if (success)
        {
            playerUnit.RemoveCard(cardId);
            RefreshHandUI();

            CardData playedCard = database.masterList[cardId];
            
            // if attack happens SKIP to Bonus phase. attacks fail in Bonus phase
            if (playedCard.cardType == CardsDatabase.CardType.Attack)
            {
                turnManager.DisableAttack();    // Main Phase = skip Attack Phase.
                DisplayCards(false);
                if (turnManager.currentPhase == TurnManager.Phase.Main)
                {
                    playerUnit.movement.EndMoveTurn();  // Main -> Attack -> Bonus
                }
                else
                {
                    turnManager.AdvancePhase(); // Attack -> Bonus
                }
            }
        }
        else
        {
            if (uiManager != null)
            {
                uiManager.ShowStatusMessage(failureReason);
            }
        }
    }

    void OnEndTurnButton()
    {
        Unit playerUnit = turnManager.units[(int)TurnManager.Units.Player];
        ClearHighlight();
        DisplayCards(false);
        if (turnManager.currentPhase == TurnManager.Phase.Main)
        {
            playerUnit.movement.EndMoveTurn();  // Main -> Attack. Main -> Bonus if SkipAttack was enabled
        }
        if (turnManager.currentPhase == TurnManager.Phase.Attack)
        {
            turnManager.AdvancePhase();
        }
        turnManager.AdvancePhase();
    }
}
