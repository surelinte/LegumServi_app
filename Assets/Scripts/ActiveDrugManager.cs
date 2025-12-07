using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.EventSystems;


public class ActiveDrugManager : MonoBehaviour
{
    private TextMeshProUGUI textToEdit;

    public GameObject ActiveDrugWindow;//окно для инфы
    public GameObject PhotoCard;
    public Button NameCard;
    public RectTransform contentCard;

    /*public GameObject Card1;
    public GameObject Card2;
    public GameObject Card3;
    public GameObject Card4;*/

    public void NameDefault()
    {
        textToEdit = NameCard.GetComponentInChildren<TextMeshProUGUI>();
        textToEdit.text = "Неизвестно";
        //NameCard.GetComponentInChildren<TextMeshProUGUI>().text = "Неизвестно";
    }

        public void NameDrug()
    {
      //  NameCard.GetComponentInChildren<TextMeshProUGUI>().text = Static.drug1;
        textToEdit = NameCard.GetComponentInChildren<TextMeshProUGUI>();
        textToEdit.text = Static.Showname;
    }

    public void OpenActiveCard()
    {
        NameDefault();

           GameObject[] windows = GameObject.FindGameObjectsWithTag("Window");
        foreach (GameObject obj in windows)
        {
            obj.SetActive(false);
        }

        GameObject card = GameObject.Find("Root/Main/Screen/CardScreen");
        card.SetActive(false);

        ActiveDrugWindow.SetActive(true);

        PhotoCard.GetComponent<Image>().sprite = Resources.Load<Sprite>("Design/Images/" + Static.drug1 + "S");

        /*if (Static.stage == 0)
                    {
            GameObject card = GameObject.Find("Root/Main/Screen/CardScreen");
            card.SetActive(false);
                     }
        if (Static.stage == 1)
                    {
                        textToEdit = Card1.GetComponentInChildren<TextMeshProUGUI>();
                        textToEdit.text = Static.text1;
                    }
        if (Static.stage == 2)
        {
            Card1.GetComponent<Button>().enabled = false;
            Card1.GetComponent<EventTrigger>().enabled = false;


            textToEdit = Card1.GetComponentInChildren<TextMeshProUGUI>();
                        textToEdit.text = Static.text1;
                        textToEdit = Card2.GetComponentInChildren<TextMeshProUGUI>();
                        textToEdit.text = Static.text2;

            Card1.GetComponent<Button>().enabled = false;
        }
        if (Static.stage == 3)
                    {
            Card1.GetComponent<Button>().enabled = false;
            Card1.GetComponent<EventTrigger>().enabled = false;
            Card2.GetComponent<Button>().enabled = false;
            Card2.GetComponent<EventTrigger>().enabled = false;

            textToEdit = Card1.GetComponentInChildren<TextMeshProUGUI>();
                        textToEdit.text = Static.text1;
                        textToEdit = Card2.GetComponentInChildren<TextMeshProUGUI>();
                        textToEdit.text = Static.text2;
                        textToEdit = Card3.GetComponentInChildren<TextMeshProUGUI>();
                        textToEdit.text = Static.text3;
        }

        if (Static.stage == 4)
        {
            Card1.GetComponent<Button>().enabled = false;
            Card1.GetComponent<EventTrigger>().enabled = false;
            Card2.GetComponent<Button>().enabled = false;
            Card2.GetComponent<EventTrigger>().enabled = false;
            Card3.GetComponent<Button>().enabled = false;
            Card3.GetComponent<EventTrigger>().enabled = false;
            Card4.GetComponent<Button>().enabled = false;
            Card4.GetComponent<EventTrigger>().enabled = false;

            textToEdit = Card1.GetComponentInChildren<TextMeshProUGUI>();
            textToEdit.text = Static.text1;
            textToEdit = Card2.GetComponentInChildren<TextMeshProUGUI>();
            textToEdit.text = Static.text2;
            textToEdit = Card3.GetComponentInChildren<TextMeshProUGUI>();
            textToEdit.text = Static.text3;

        }*/

        MainManager.IsMenu = false;
        MainManager Check = GetComponent<MainManager>();
        Check.BackButtonCheck();

    }
}
