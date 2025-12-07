using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class DiceManager : MonoBehaviour
{
    public Button diceButton;

    void Start()
    {
        diceButton.GetComponentInChildren<TextMeshProUGUI>().text = "КУБИК";
    }

    public void RollDice() //кинуть кубик
    {
        System.DateTime now = System.DateTime.Now;
        int number = now.Second;
        if ((number % 2) == 0)
        {
            diceButton.GetComponentInChildren<TextMeshProUGUI>().text = "ДА";
        }
        if ((number % 2) > 0)
        {
            diceButton.GetComponentInChildren<TextMeshProUGUI>().text = "НЕТ";
        }
        diceButton.GetComponent<Image>().sprite = Resources.Load<Sprite>("Design/Buttons/diceButton"); //вызвать стрелку
        diceButton.onClick.RemoveListener(RollDice);
        diceButton.onClick.AddListener(NullDice);
    }

    public void NullDice() //вернуть на дефолт при нажатии
    {
        diceButton.GetComponent<Image>().sprite = Resources.Load<Sprite>("Design/Buttons/MenuButton");
        diceButton.GetComponentInChildren<TextMeshProUGUI>().text = "КУБИК";
        diceButton.onClick.RemoveListener(NullDice);
        diceButton.onClick.AddListener(RollDice);
    }
}
