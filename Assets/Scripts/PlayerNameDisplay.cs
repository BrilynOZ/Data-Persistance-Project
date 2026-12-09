using UnityEngine;
using UnityEngine.UI;


public class PlayerNameDisplay : MonoBehaviour
{
    public Text playerNameText;

    void Start()
    {
        string playerName = PlayerPrefs.GetString("PlayerName", "Name");

        playerNameText.text = "Best Score: " + playerName + " : 0";
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
