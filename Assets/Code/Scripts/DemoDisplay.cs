using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class DemoDisplay : MonoBehaviour
{
    Text text;
    Image sprite;
    [SerializeField] ACR122UReader reader;
    [SerializeField] CardDB cardDB;

    private void Start() {
        text = transform.GetChild(0).GetComponent<Text>();
        sprite = transform.GetChild(1).GetChild(0).GetComponent<Image>();
    }

    private void Update() {
        

        if (reader.cardConnected) {
            // this foreach probably shouldnt be in update but its here for now
            bool targetFound = false;
            foreach (Card card in cardDB.cardDB) {
                if (reader.cardValue == card.id) {
                    text.text = $"Card Connected: {card.name}";// ({card.id})";
                    sprite.sprite = card.sprite;
                    sprite.color = new Color(1, 1, 1, 1);
                    targetFound = true;
                }
            }

            if (!targetFound) {
                text.text = "No Card Found";
                sprite.sprite = null;
                sprite.color = new Color(1, 1, 1, 0);
            }
            //

        } else {
            text.text = "No Card Found";
            sprite.sprite = null;
            sprite.color = new Color(1, 1, 1, 0);
        }
    }
}
