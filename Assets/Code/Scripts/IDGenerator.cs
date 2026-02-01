using UnityEngine;
using Lando;
//using Assets.Code.Scripts;


public class IDGenerator : MonoBehaviour {
    public static ulong GenerateID() {
        ulong denValue = 0;
        for (int i = 0; i < 64; i++) {
            if (Random.Range(0, 2) == 1) {
                denValue += (ulong)Mathf.Pow(2, i);
            }
        }

        //denValue -= 18446744000000000000;
        Debug.Log($"ID generated! Denary value is {denValue.ToString("F")}");
        Debug.Log($"Hex value is {denValue.ToString("X")}");

        return denValue;
    }
}
