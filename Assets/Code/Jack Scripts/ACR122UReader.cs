using Lando;
using Lando.LowLevel;
using System;
using System.Linq;
using UnityEngine;

public class ACR122UReader : MonoBehaviour
{
    public bool cardConnected;
    public string cardValue;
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
        cardConnected = true;
        ReadData(e);
    }

    private void OnCardDisconnected(object sender, CardreaderEventArgs e) {
        Debug.Log($"ACR122U: Card disconnected");
        cardConnected = false;
    }

    private void OnDestroy() {
        cardReader.StopWatch();

        cardReader.Dispose();
        Debug.Log("Lando: Stopped watching and disposed reader");

        cardReader.CardConnected -= OnCardConnected;
        cardReader.CardDisconnected -= OnCardDisconnected;
    }

    private void ReadData(CardreaderEventArgs e) {
        var loadKey = new byte[] {
            0xFF, // CLA
            0x82, // INS: Load Key
            0x00, // P1: Volatile
            0x00, // P2: Key Slot 0
            0x06, // Lc
            0xFF, 0xFF, 0xFF, 0xFF, 0xFF, 0xFF
        };

        var loadKeyResp = cardReader.LowlevelReader.TransmitApdu(e.Card.Card, loadKey, 2);

        if (loadKeyResp.ReturnCode != 0 ||
            loadKeyResp.RecvBuff[0] != 0x90 ||
            loadKeyResp.RecvBuff[1] != 0x00) {
            cardConnected = false;
            throw new System.Exception("Load key failed");
        }

        //

        var authenticate = new byte[] {
            0xFF, // CLA
            0x86, // INS: General Authenticate
            0x00, // P1
            0x00, // P2
            0x05, // Lc
            0x01, // Version
            0x00, // Reserved
            0x04, // Block Number (Sector 1 Block 0)
            0x60, // Key A (61 = Key B)
            0x00  // Key Slot
        };

        var authResp = cardReader.LowlevelReader.TransmitApdu(e.Card.Card, authenticate, 2);

        if (authResp.ReturnCode != 0 ||
            authResp.RecvBuff[0] != 0x90 ||
            authResp.RecvBuff[1] != 0x00) {
            cardConnected = false;
            throw new System.Exception("Authentication failed");
        }

        //

        var readBlock = new byte[] {
            0xFF, // CLA
            0xB0, // INS: Read Binary
            0x00, // P1
            0x04, // P2: Block Number
            0x10  // Le: 16 Bytes
        };

        var readResp = cardReader.LowlevelReader.TransmitApdu(e.Card.Card, readBlock, 18);

        if (readResp.ReturnCode != 0 ||
            readResp.RecvBuff[16] != 0x90 ||
            readResp.RecvBuff[17] != 0x00) {
            cardConnected = false;
            throw new System.Exception("Read failed");
        }

        byte[] blockData = new byte[16];
        Array.Copy(readResp.RecvBuff, 0, blockData, 0, 16);

        byte[] nonZeroBytes = blockData.Take(8).ToArray();
        string hex = BitConverter.ToString(nonZeroBytes);

        cardValue = new string(hex[..2] + hex[3..8] + hex[9..14] + hex[15..20] + hex[21..]);
        //Debug.LogWarning(hex);
        Debug.LogWarning(cardValue);
    }
}

// D5-42-15-64-04-ED-55-26
// 01234567890123456789012