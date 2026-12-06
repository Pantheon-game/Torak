using System.Collections.Generic;
using UnityEngine;

public static class GlobalManager {
    public static readonly string[] suits = { "Club", "Diamond", "Heart", "Spade" };
    public static readonly string[] ranks = { "2", "3", "4", "5", "6", "7", "8", "9", "10", "Jack", "Queen", "King", "Ace" };
    public static List<int> card_ids = new List<int>();

    public static GameObject selected_card;
    public static string trump = suits[UnityEngine.Random.Range(0, suits.Length)];
    public static GridHandler gridHandler;
    public static bool playerTurn = true;

    public static int getStenght(string strength)
    {
        return System.Array.IndexOf(ranks, strength);
    }
}