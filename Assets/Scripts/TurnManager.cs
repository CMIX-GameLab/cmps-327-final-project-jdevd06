using UnityEngine;
using System.Collections.Generic;

public class TurnManager : MonoBehaviour
{
    public enum Units { Player, Enemy }
    public enum Phase { Draw, Charge, Main, Attack, Bonus, End}
    public List<Unit> units;
    public Phase currentPhase;
    public Units currentUnit;
    public CameraInBattle cam;
    public CardUIController playerUI;
    public UIManager uiManager;
    BoardManager board;
    bool skipAttack = false;

    public bool isGameOver = true;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        board = GetComponent<BoardManager>();
        //  battle begins via UIManager click
    }

    public void StartBattle()
    {
        isGameOver = false;
        skipAttack = false;
        currentUnit = Units.Player; // for prototyping, player has initiative

        foreach (Unit unit in units)
        {
            if (unit != null) unit.InitializeStats();
        }

        if (cam != null) cam.SwitchCamState(true);   // centers camera on prototype's board

        // create board, place Player and Enemy
        board.InitializeOccupancyMap();
        board.RegisterUnit(units[0], board.tileMap[8]);
        board.RegisterUnit(units[1], board.tileMap[4]);

        currentPhase = Phase.Draw;  // begin draw phase for player
        PlayPhase(currentPhase);
    }

    bool CheckWinCondition()
    {
        if (isGameOver) return true;

        int playerHP = units[(int)Units.Player].health;
        int enemyHP = units[(int)Units.Enemy].health;

        if (enemyHP <= 0 && playerHP <= 0)
        {
            EndBattle("DRAW!");
            return true;
        }
        if (enemyHP <= 0)
        {
            EndBattle("VICTORY!");
            return true;
        }
        if (playerHP <= 0)
        {
            EndBattle("DEFEAT!");
            return true;
        }

        return false;
    }
    void EndBattle(string result)
    {
        isGameOver = true;
        if (playerUI != null) playerUI.DisplayCards(false);
        if (uiManager != null) uiManager.ShowEndScreen(result);
    }

    public void AdvancePhase()
    {
        if (CheckWinCondition()) return;
        currentPhase += 1;
        if (currentPhase >= Phase.End)
        {
            currentUnit = (currentUnit == Units.Player) ? Units.Enemy : Units.Player;
            currentPhase = Phase.Draw;
            skipAttack = false;
        }
        PlayPhase(currentPhase);
    }

    public void DisableAttack()
    {
        skipAttack = true;
    }

    public void PlayPhase(Phase phase)
    {
        if (isGameOver) return;

        switch (phase)
        {
            case Phase.Draw:
                if (units[(int)currentUnit].cardsInHand.Count <= 0)
                {
                    units[(int)currentUnit].AddCard(0);
                    units[(int)currentUnit].AddCard(1);
                }
                AdvancePhase();
                break;

            case Phase.Charge:
                units[(int)currentUnit].RegenCharge();
                AdvancePhase();
                break;

            case Phase.Main:
                units[(int)currentUnit].movement.EnableMove();
                if (currentUnit == Units.Player) playerUI.DisplayCards(true);
                break;

            case Phase.Attack:
                if (skipAttack)
                {
                    skipAttack = false;
                    AdvancePhase();
                    return;
                }
                if (currentUnit == Units.Player) playerUI.DisplayCards(true);
                else
                {
                    ExecuteAIAttack();
                    AdvancePhase();
                }
                break;

            case Phase.Bonus:
                if (currentUnit == Units.Player) playerUI.DisplayCards(true);
                else AdvancePhase();
                break;

            case Phase.End:
                playerUI.DisplayCards(false);
                AdvancePhase();
                break;

        }
    }

    // AI logic
    void ExecuteAIAttack()
    {
        Unit enemy = units[(int)Units.Enemy];
        Unit player = units[(int)Units.Player];
        CardsDatabase database = GetComponent<CardsDatabase>();

        HexTile enemyTile = board.GetCurrentTile(enemy);
        HexTile playerTile = board.GetCurrentTile(player);
        int distToPlayer = board.TileDistance(enemyTile, playerTile);

        int bestCardId = -1;
        int highestPriority = -1;

        foreach (int cardId in enemy.cardsInHand)
        {
            if (cardId < 0 || cardId > database.masterList.Length) continue;
            CardData card = database.masterList[cardId];

            if (card.cardType !=  CardsDatabase.CardType.Attack) continue;

            if (enemy.charge >= card.chargeCost && distToPlayer <= card.range && distToPlayer > 0)
            {
                int priority = 1;

                if (card.range >= 2 && distToPlayer > 1)
                {
                    priority = 2;
                }

                if (card.effectValue >= player.health)
                {
                    priority = 3;
                }

                if (priority > highestPriority)
                {
                    highestPriority = priority;
                    bestCardId = cardId;
                }
            }
        }

        if (bestCardId != -1)
        {
            bool success = database.TryPlayCard(bestCardId, enemy, player, playerTile, board, out string failureReason);
            if (success)
            {
                enemy.RemoveCard(bestCardId);
            }
        }
    }
}
