using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class TileMovement : MonoBehaviour
{
    Unit unit;
    public TurnManager battle;
    public BoardManager board;
    public bool isPlayer, moveTurn;        // moveTurn starts false
    bool wasMoveTurn, isMoving;

    public int range;
    public float speed;
    public LayerMask tileLayer;
    public CanvasGroup playerUI;

    HexTile currentTile, targetTile;
    List<HexTile> possibleTiles;

    void Awake()
    {
        unit = GetComponent<Unit>();
        wasMoveTurn = isMoving = false;
    }

    // handles detection and turn state
    void Update()
    {
        if (battle != null && battle.isGameOver) return;

        if (!moveTurn)  // movement should not be enabled
        {
            if (wasMoveTurn) EndMoveTurn(); // if a previous turn ended incorrectly, clean it up
            return;     // skip movement updates
        }
        
        // will run only if moveTurn == true
        if (!wasMoveTurn)
        {
            StartMoveTurn();
            wasMoveTurn = true;
        }

        if (!isMoving)
        {
            if (isPlayer) HandlePlayerClick();
            else ExecuteAIMove();
        }
    }

    // handles ingame update logic
    void FixedUpdate()
    {
        if (!moveTurn || !isMoving || targetTile == null) return;   // if nothing to update, don't waste resources
        if (playerUI.interactable == true) playerUI.interactable = false;
        Vector3 destination = new Vector3(targetTile.transform.position.x, transform.position.y, targetTile.transform.position.z);  // maintain height when moving

        transform.position = Vector3.MoveTowards(transform.position, destination, speed * Time.fixedDeltaTime); // glide toward destination

        if (Vector3.Distance(transform.position, destination) < .01f)
        {
            transform.position = destination;
            board.UpdateUnitPosition(unit, currentTile, targetTile);
            unit.ChangeCharge(-3 * board.TileDistance(currentTile, targetTile));
            currentTile = targetTile;
            if (playerUI != null) playerUI.interactable = true;
            EndMoveTurn();  // Main -> Attack
        }
    }

    void StartMoveTurn()
    {
        currentTile = board.GetCurrentTile(unit);
        range = (int)(unit.charge / 3); // movement costs 3 charge
        possibleTiles = board.GetTilesInRange(currentTile, range, true);
    }

    public void EndMoveTurn()
    {
        possibleTiles.Clear();
        targetTile = null;
        isMoving = false;
        wasMoveTurn = false;
        moveTurn = false;
        battle.AdvancePhase();  // Main -> Attack
    }

    // ONLY ran for player's turn
    void HandlePlayerClick()
    {
        if (Mouse.current.leftButton.wasPressedThisFrame)    // when left click happens
        {
            Ray ray = Camera.main.ScreenPointToRay(Mouse.current.position.ReadValue());    // detect where the screen was clicked
            if (Physics.Raycast(ray, out RaycastHit hit, 100f, tileLayer))  // if the spot clicked contained a tile
            {
                HexTile tile = hit.collider.gameObject.GetComponentInParent<HexTile>();     // mark the tile clicked

                if (tile != null && possibleTiles.Contains(tile))   // if tile is valid
                {
                    if (tile == currentTile) EndMoveTurn();             
                    else SetTarget(tile);                                                        
                }
                    
            }
        }
    }

    void SetTarget(HexTile target)
    {
        targetTile = target;
        isMoving = true;
    }

    // to be called by TurnManager
    public void EnableMove()
    {
        moveTurn = true;
        wasMoveTurn = false;
        currentTile = board.GetCurrentTile(unit);
        range = (int)(unit.charge / 3);
        possibleTiles = board.GetTilesInRange(currentTile, range, true);
        if (!possibleTiles.Contains(currentTile)) possibleTiles.Add(currentTile);
    }

    // AI logic
    void ExecuteAIMove()
    {
        Unit enemyUnit = unit;
        Unit playerUnit = battle.units[(int)TurnManager.Units.Player];
        CardsDatabase database = battle.GetComponent<CardsDatabase>();

        HexTile enemyTile = board.GetCurrentTile(enemyUnit);
        HexTile playerTile = board.GetCurrentTile(playerUnit);

        // allow enemy to stay in place
        List<HexTile> candidateTiles = new List<HexTile>(possibleTiles);
        if (!candidateTiles.Contains(enemyTile)) candidateTiles.Add(enemyTile);

        List<HexTile> lethalTiles = new List<HexTile>();
        List<HexTile> safeAttackTiles = new List<HexTile>();
        List<HexTile> regularAttackTiles = new List<HexTile>();
        List<HexTile> approachTiles = new List<HexTile>();

        int minDistanceToPlayer = int.MaxValue;

        foreach (HexTile tile in candidateTiles)
        {
            int moveDist = board.TileDistance(enemyTile, tile);
            int moveCost = moveDist * 3;
            int remainingCharge = enemyUnit.charge - moveCost;
            int distToPlayerFromTile = board.TileDistance(tile, playerTile);

            bool canLethal = false, canSafeAttack = false, canRegularAttack = false;

            // Check capabilities
            foreach (int cardId in enemyUnit.cardsInHand)
            {
                if (cardId < 0 || cardId >= database.masterList.Length) continue;
                CardData card = database.masterList[cardId];

                if (card.cardType != CardsDatabase.CardType.Attack) continue;

                if (remainingCharge >= card.chargeCost && distToPlayerFromTile <= card.range && distToPlayerFromTile > 0)
                {
                    canRegularAttack = true;

                    // top priority
                    if (card.effectValue >= playerUnit.health) canLethal = true;

                    // second-to-top priority
                    if (card.range >= 2 && distToPlayerFromTile > 1)
                    {
                        canSafeAttack = true;
                    }
                }

            }

            if (canLethal) lethalTiles.Add(tile);
            if (canSafeAttack) safeAttackTiles.Add(tile);
            if (canRegularAttack) regularAttackTiles.Add(tile);

            // lowest priority
            if (distToPlayerFromTile < minDistanceToPlayer)
            {
                minDistanceToPlayer = distToPlayerFromTile;
                approachTiles.Clear();
                approachTiles.Add(tile);
            }
            else if (distToPlayerFromTile == minDistanceToPlayer) approachTiles.Add(tile);

        }

        // pick highest priority group
        HexTile chosenTile = null;

        if (lethalTiles.Count > 0)
        {
            chosenTile = lethalTiles[Random.Range(0, lethalTiles.Count)];
        }
        else if (safeAttackTiles.Count > 0)
        {
            chosenTile = safeAttackTiles[Random.Range(0, lethalTiles.Count)];
        }
        else if (regularAttackTiles.Count > 0)
        {
            chosenTile = regularAttackTiles[Random.Range(0, lethalTiles.Count)];
        }
        else if (approachTiles.Count > 0)
        {
            chosenTile = approachTiles[Random.Range(0, lethalTiles.Count)];
        }

        if (chosenTile != null && chosenTile != enemyTile)
        {
            SetTarget(chosenTile);
        }
        else
        {
            EndMoveTurn();
        }
    }
    
}
