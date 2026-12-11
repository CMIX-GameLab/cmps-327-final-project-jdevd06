using UnityEngine;
using System.Collections.Generic;
using UnityEngine.UIElements;

public class Unit : MonoBehaviour
{
    public int health, charge;
    const int MAX_HEALTH = 20, DEFAULT_CHARGE = 10;
    public TileMovement movement;
    public HexTile defaultTile;
    public List<int> cardsInHand = new List<int>(); // int == ID

    void Start()
    {
        movement = GetComponent<TileMovement>();
        InitializeStats();
    }

    public void InitializeStats()
    {
        transform.position = new Vector3(defaultTile.GetComponent<Transform>().position.x, transform.position.y, defaultTile.GetComponent<Transform>().position.z);
        health = MAX_HEALTH;
        charge = DEFAULT_CHARGE;
    }

    // negatives are for damage
    public void ChangeHealth(int amount)
    {
        health += amount;
    }

    // negatives are when charge is used
    public void ChangeCharge(int amount)
    {
        charge += amount;
    }

    // a preset alternative to ChangeCharge when starting a new turn;
    public void RegenCharge()
    {
        charge = DEFAULT_CHARGE;
    }

    public void AddCard(int cardId)
    {
        cardsInHand.Add(cardId);
    }
    public void RemoveCard(int cardId)
    {
        cardsInHand.Remove(cardId);
    }
}
