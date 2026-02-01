using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Lando;

public class ACR122UReader : MonoBehaviour
{
    private Cardreader cardReader;

    // Start is called before the first frame update
    void Start() {
        cardReader = new Cardreader();

        cardReader.CardConnected += OnCardConnected;
        cardReader.CardDisconnected += OnCardDisconnected;

        cardReader.StartWatch();
        Debug.Log("Lando: Started watching for cards"); ;
    }

    private void OnCardConnected(object sender, CardreaderEventArgs e) {
        string cardId = e.Card.Id;
        Debug.Log($"ACR122U: Card connected with UID: {cardId}");
    }

    private void OnCardDisconnected(object sender, CardreaderEventArgs e) {
        Debug.Log($"ACR122U: Card disconnected");
    }

    private void OnDestroy() {
        cardReader.StopWatch();

        cardReader.Dispose();
        Debug.Log("Lando: Stopped watching and disposed reader");

        cardReader.CardConnected -= OnCardConnected;
        cardReader.CardDisconnected -= OnCardDisconnected;
    }
}
