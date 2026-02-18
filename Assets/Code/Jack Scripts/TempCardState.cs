using UnityEngine;
using Lando;
//using Assets.Code.Scripts;

public class TempCardState : MonoBehaviour
{
    bool cardState;
    public static bool actionBuffer = false; //temp

    public void SetCardState(bool state) {
        cardState = state;
    }

    private void Update() {
        if (Input.GetKey(KeyCode.Space) && !actionBuffer) {
            actionBuffer = true;
            IDGenerator.GenerateID();
        }

        if (Input.GetKey(KeyCode.A) && !actionBuffer) {
            actionBuffer = true;

        }

        if (!Input.GetKey(KeyCode.Space) && actionBuffer) { 
            //Debug.Log("Reset spacebuffer");
            actionBuffer = false;
        }
    }
}

// CARDS SO FAR:
// CARD_1 - D542-1564-04ED-5526
// CARD_2 - A937-1DD3-F942-31A3
// CARD_3 - B6B9-1A08-68E9-A3D8