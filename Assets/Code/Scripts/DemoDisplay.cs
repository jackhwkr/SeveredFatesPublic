using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class DemoDisplay : MonoBehaviour
{
    Text text;
    [SerializeField] ACR122UReader reader;

    private void Start() {
        text = transform.GetChild(0).GetComponent<Text>();
    }

    private void Update() {
        if (reader.cardConnected) {
            text.text = $"Card Connected: {reader.cardValue}";
        } else {
            text.text = "No Card Found";
        }
    }
}
