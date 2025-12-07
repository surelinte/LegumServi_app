using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class CardManager : MonoBehaviour
{
    private Entry db; //инфобаза
    private TextMeshProUGUI textToEdit;

    public Button entryButton; //префаб для кнопок
    public RectTransform content; //окно, куда они ставятся

    public GameObject CardWindow;//окно для инфы
    public GameObject PhotoCard;
    public Button NameCard;
    public RectTransform contentCard;

    public GameObject Card1;
    public GameObject Card2;
    public GameObject Card3;
    public GameObject Card4;

    void Start()
    {
        TextAsset asset = Resources.Load("Data/database") as TextAsset;
        db = JsonUtility.FromJson<Entry>(asset.text);
    }

    public void ListBuildCard() //список карточек
    {
        foreach (Database p in db.data)
        {
            Button entry = Instantiate(entryButton, Vector3.zero, Quaternion.identity) as Button;
            entry.transform.SetParent(content.transform, false);
            entry.GetComponent<Image>().sprite = Resources.Load<Sprite>("Design/Images/" + p.name);
            textToEdit = entry.GetComponentInChildren<TextMeshProUGUI>();
            textToEdit.text = "";
            entry.onClick.AddListener(() => OpenEntryCard(p.name));
        }
        content.anchoredPosition = new Vector2(0, 0);
    }

    public void OpenEntryCard(string name)
    {
        GameObject[] windows = GameObject.FindGameObjectsWithTag("Window");
        foreach (GameObject obj in windows)
        {
            obj.SetActive(false);
        }
        foreach (RectTransform entry in content)
        {
            Destroy(entry.gameObject);
        }

        Static.entry = name;
        CardWindow.SetActive(true);
        EntryBuildCard();
    }


    void EntryBuildCard()
    {
            foreach (Database p in db.data)
            {
                if (p.name == Static.entry)
                {
               //     ShowNameCard(p.name);
                    ShowImageCard("Design/Images/" + p.name + "S");
                }

                textToEdit = Card1.GetComponentInChildren<TextMeshProUGUI>();
                textToEdit.text = "Неизвестно";
                textToEdit = Card2.GetComponentInChildren<TextMeshProUGUI>();
                textToEdit.text = "Неизвестно";
                textToEdit = Card3.GetComponentInChildren<TextMeshProUGUI>();
                textToEdit.text = "Неизвестно";
            }

      /*  void ShowNameCard(string Text)
        {
            textToEdit = NameCard.GetComponentInChildren<TextMeshProUGUI>();
            textToEdit.text = Text;
        }*/

        void ShowImageCard(string img)
        {
            PhotoCard.GetComponent<Image>().sprite = Resources.Load<Sprite>(img);
        }

    }
}