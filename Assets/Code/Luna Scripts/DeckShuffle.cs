using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DeckShuffle : MonoBehaviour
{
    string[] currentDeckLeft = new string[] { "C1", "C2", "C3", "C4", "C5", "C6", "C7", "C8", "C9", "C10", "C11", "C12", "C13", "C14", "C15", "C16", "C17", "C18", "C19", "C20" };
    List<string> cardsInHand = new List<string>();

    public void DrawCard()
    {
        int drawnCard = Random.Range(0, currentDeckLeft.Length);
        Debug.Log("Card Drawn:" + drawnCard);
        //cardsInHand.Add(drawnCard);
    }
  //  public void CheckHand()
  //  {
  //       Debug.Log("Cards In Hand:" + cardsInHand);
  //   }
}
