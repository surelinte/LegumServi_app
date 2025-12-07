using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
//using System.IO;
//using System.Runtime.Serialization.Formatters.Binary;


public class MainManager : MonoBehaviour
{
    private Entry db; //инфобаза

    public GameObject DatabaseWindow; //окно меню для кнопок
    public RectTransform content; //frame, куда они ставятся

    public GameObject MainMenu;
    public GameObject TextNorm;
    public GameObject CardCurrent;

    public Button backButton;

    private TextMeshProUGUI textToEdit;

    public static bool IsMenu = true;

    void Awake()
    {
      //  Application.runInBackground = true;
      //  QualitySettings.vSyncCount = 0;
      //  Application.targetFrameRate = 30;
    }

    void Start()
    {
        CloseWindows();
        StatusCheck();
        // тут загрузить статус по наркоте??
        TextAsset asset = Resources.Load("Data/database") as TextAsset;
        db = JsonUtility.FromJson<Entry>(asset.text);
      
    }

    public void LoadPrefs()
    {
        /*if (File.Exists(Application.persistentDataPath + "/gamesave.save"))
        {
            BinaryFormatter bf = new BinaryFormatter();
            FileStream file = File.Open(Application.persistentDataPath + "/gamesave.save", FileMode.Open);

            Static data = (Static)bf.Deserialize(file);
            file.Close();

            int stage = data.stage;
            Debug.Log(stage);*/
     

            Static.stage = PlayerPrefs.GetInt("stage");
            Static.sound = PlayerPrefs.GetInt("sound");
            Static.drug = PlayerPrefs.GetInt("drug");
            Static.cat1 = PlayerPrefs.GetInt("cat1");
            Static.cat2 = PlayerPrefs.GetInt("cat2");
            Static.text = PlayerPrefs.GetString("text");
            Static.text1 = PlayerPrefs.GetString("text1");
            Static.text2 = PlayerPrefs.GetString("text2");
            Static.text3 = PlayerPrefs.GetString("text3");
            Static.effect = PlayerPrefs.GetString("effect");
            Static.audio = PlayerPrefs.GetString("audio");
            Static.drug1 = PlayerPrefs.GetString("drug1");
            Static.drug2 = PlayerPrefs.GetString("drug2");
            Static.Showname = PlayerPrefs.GetString("Showname");
            Static.time = PlayerPrefs.GetFloat("time");
            Static.time1 = PlayerPrefs.GetFloat("time1");
            Static.time2 = PlayerPrefs.GetFloat("time2");
            Static.time3 = PlayerPrefs.GetFloat("time3");
            Static.time0 = PlayerPrefs.GetFloat("time0");
    }

    public void StatusCheck()
    {
        /*      if (есть яд)
             {
                 //забираем описание из карточки и ставим в card

                 GameObject card = GameObject.Find("Root/Main/Center/Card");
                 card.SetActive(true);
                 GameObject text = GameObject.Find("Root/Main/Center/TextNorm");
                 text.SetActive(false);
             }
             else
             {
                 GameObject card = GameObject.Find("Root/Main/Center/Card");
                 card.SetActive(false);
                 GameObject text = GameObject.Find("Root/Main/Center/TextNorm");
                 text.SetActive(true);
             }

             //если в статусе ничего нет - то стандарт, иначе окно
             */
    }

    public void LoadDatabase() //открываем меню веществ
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

        DatabaseWindow.SetActive(true);

        DatabaseManager dataScript = GetComponent<DatabaseManager>();
        dataScript.ListBuild(); //дальше вся работа в DatabaseManager

        IsMenu = false;
        BackButtonCheck();
    }

   public void LoadCard() //открываем меню карточек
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

        DatabaseWindow.SetActive(true);
        CardManager cardScript = GetComponent<CardManager>();
        cardScript.ListBuildCard(); //дальше вся работа в CardManager

        IsMenu = false;
        BackButtonCheck();
    }

   public void CloseWindows() //For Back button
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
        IsMenu = true;

        MainMenu.SetActive(true);
        if (Static.drug == 1 || Static.stage == 4)
        {
            TextNorm.SetActive(false);
            CardCurrent.SetActive(true);
        }
        else
        {
            TextNorm.SetActive(true);
            CardCurrent.SetActive(false); 
        }

        BackButtonCheck();
    }


    public void BackButtonCheck()
    {
        backButton.onClick.RemoveListener(Exit);
        if (IsMenu == false)
        {
            backButton.GetComponent<Image>().sprite = Resources.Load<Sprite>("Design/Buttons/roundButton_back");
            backButton.onClick.AddListener(CloseWindows);
        }
        else
        {
            backButton.GetComponent<Image>().sprite = Resources.Load<Sprite>("Design/Buttons/roundButton_exit");
            backButton.onClick.AddListener(Exit);
        }
    }

    public void Exit()
    {
        Application.Quit();
        Debug.Log("exit");
    }
}