using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class DatabaseManager : MonoBehaviour
{
    private Entry db; //инфобаза
    private string entry; //забирать строки
    private TextMeshProUGUI textToEdit;

    public Button entryButton; //префаб для кнопок ДОРАБОТАТЬ КАРТИНКУ + С
    public RectTransform content; //окно, куда они ставятся

    public GameObject Data; //окно для инфы
    public GameObject Name; //название вещества
    public GameObject Photo; //картинка
    public GameObject Card; //описание


    void Start()
    {
        TextAsset asset = Resources.Load("Data/database") as TextAsset;
        db = JsonUtility.FromJson<Entry>(asset.text);
    }

    public void ListBuild() //для справочника список веществ
    {
        foreach (Database p in db.data)
        {
            Button entry = Instantiate(entryButton, Vector3.zero, Quaternion.identity) as Button;
            entry.transform.SetParent(content.transform, false);
            entry.GetComponent<Image>().sprite = Resources.Load<Sprite>("Design/Images/" + p.name + "C");
            textToEdit = entry.GetComponentInChildren<TextMeshProUGUI>();
            textToEdit.text = p.Showname;

            entry.onClick.AddListener(() => OpenEntry(p.name));
        }
        content.anchoredPosition = new Vector2(0, 0);
    }

    public void OpenEntry(string name)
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
        Data.SetActive(true);
        EntryBuild();
    }

    void EntryBuild()
    {
        entry = Static.entry;

        foreach (Database p in db.data)
        {
            if (p.name == entry)
            {
                ShowName(p.Showname);
                ShowImage("Design/Images/" + p.name + "S");
                ShowDesc(p.desc);
            }
            content.anchoredPosition = new Vector2(0, 0);
        }
    }

    void ShowName(string Text)
    {
        textToEdit = Name.GetComponentInChildren<TextMeshProUGUI>();
        textToEdit.text = Text;
    }

    void ShowImage(string img)
    {
        Photo.GetComponent<Image>().sprite = Resources.Load<Sprite>(img);
    }

    void ShowDesc(string text)
    {
        textToEdit = Card.GetComponentInChildren<TextMeshProUGUI>();
        textToEdit.text = text;
    }

}
