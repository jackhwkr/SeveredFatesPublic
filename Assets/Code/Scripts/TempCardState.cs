using UnityEngine;
using Lando;
using Assets.Code.Scripts;

public class TempCardState : MonoBehaviour
{
    bool cardState;
    public static bool spaceBuffer = false; //temp

    public void SetCardState(bool state) {
        cardState = state;
    }

    private void Update() {
        //Debug.Log(spaceBuffer);
        if (Input.GetKey(KeyCode.Space)) {
            Debug.LogError("WHAT??");
        }

        if (Input.GetKey(KeyCode.Space) && !spaceBuffer) {
            
            spaceBuffer = true;
            IDGenerator.GenerateID();
        }

        if (!Input.GetKey(KeyCode.Space) && spaceBuffer) { 
            Debug.Log("Reset spacebuffer");
            spaceBuffer = false;
        }
    }
}
