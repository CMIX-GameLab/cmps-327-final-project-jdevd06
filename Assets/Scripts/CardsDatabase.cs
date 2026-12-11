using UnityEngine;
using static CardsDatabase;

[System.Serializable]
public struct CardData
{
    public int id;
    public string cardName;
    public Sprite cardSprite;
    public CardType cardType;
    public EffectType effectType;
    public TargetType targetType;
    public int range;
    public int effectValue;
    public int chargeCost;
    public bool disablesAttackPhase;
}

public class CardsDatabase : MonoBehaviour
{
    TurnManager turnManager;
    public enum CardType { Attack, Effect }
    public enum EffectType { Damage, Heal, ChargeRegen}
    public enum TargetType { SingleEnemy, Self, AreaTile}

    public CardData[] masterList;


    // use to populate Database
    private void Awake()
    {
                
    }

    void Start()
    {
        turnManager = GetComponent<TurnManager>();
    }

    // returns if the Effect is valid to take place
    public bool TryPlayCard(int cardId, Unit caster, Unit target, HexTile targetTile, BoardManager board, out string failureReason)
    {
        if (cardId < 0 || cardId > masterList.Length)
        {
            failureReason = "Invalid Card ID";
            return false;
        }
        CardData card = masterList[cardId];

        failureReason = "";

        if (caster.charge < card.chargeCost) 
        {
            failureReason = $"Not enough Charge! (Cost: {card.chargeCost}, Have: {caster.charge})";
            return false;
        }

        if (card.cardType == CardType.Attack && turnManager.currentPhase == TurnManager.Phase.Bonus)
        {
            failureReason = "Cannot play an Attack card right now!";
            return false;
        }

        if (card.targetType == TargetType.SingleEnemy && target != null)
        {
            HexTile casterTile = board.GetCurrentTile(caster);
            HexTile targetTilePos = board.GetCurrentTile(target);
            int dist = board.TileDistance(casterTile, targetTilePos);
            if (dist > card.range || dist <= 0)
            {
                failureReason = "No Target in range!";
                return false;
            }
        }

        caster.ChangeCharge(-card.chargeCost);

        bool attackDisable = card.disablesAttackPhase;
        ApplyCardEffect(card, caster, target, attackDisable);

        return true;
    }

    void ApplyCardEffect(CardData card, Unit caster, Unit target, bool disablesPhase)
    {
        switch (card.effectType)
        {
            case EffectType.Damage:
                if (target != null) target.ChangeHealth(-card.effectValue);
                if (target.health < 0) target.health = 0;
                break;
            case EffectType.Heal:
                caster.ChangeHealth(card.effectValue);
                break;
            case EffectType.ChargeRegen:
                caster.ChangeCharge(card.effectValue);
                if (disablesPhase) turnManager.DisableAttack();
                break;
        }
    }
}
