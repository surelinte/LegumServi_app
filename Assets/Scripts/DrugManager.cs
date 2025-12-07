using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.EventSystems;
//using System.Runtime.Serialization.Formatters.Binary;
//using Unity.Notifications.Android;
using System;	//for DateTime
//using System.IO;
//using NotificationSamples;

public class DrugManager : MonoBehaviour
{
    private Entry db; //инфобаза
    private Mix mb; //инфобаза
    private TextMeshProUGUI textToEdit;

    public GameObject TimerButton;
    public Image TimerImage;
    public Image AudioStatus;

    public GameObject Status;

    public Button CardButton;
    public RectTransform contentCard;

    public Button Bottom;

    public AudioSource player;

    private float _timeLeft = 0f;
    [SerializeField] private float time;

    private string nameDrug;

    public float time1;
    public float time2;
    public float time3;
    public float time0;

    public GameObject Card1;
    public GameObject Card2;
    public GameObject Card3;
    public GameObject Card4;

   // private GameNotificationsManager manager;
  //  public const string ChannelId = "game_channel0";

    void Start()
    {
        TextAsset asset = Resources.Load("Data/database") as TextAsset;
        db = JsonUtility.FromJson<Entry>(asset.text);

      //  var c1 = new GameNotificationChannel(ChannelId, "Game Alerts", "Game notifications");
      //  manager.Initialize(c1);

        _timeLeft = Static.time;

        /*  enum LockScreenVisibility = LockScreenVisibility.Public;
          enum NotificationStyle = NotificationStyle.BigTextStyle;*/
    }

    void Awake()
    {
       //manager = GetComponent<GameNotificationsManager>();
}


   public void SavePrefs()
    {
       /* int stage = Static.stage;

        BinaryFormatter bf = new BinaryFormatter();
        FileStream file = File.Create(Application.persistentDataPath + "/gamesave.save");

        Static data = new Static();

        data.stage = stage;

        bf.Serialize(file, data);
        file.Close();*/

             PlayerPrefs.SetInt("stage", Static.stage);
              PlayerPrefs.SetInt("sound", Static.sound);
              PlayerPrefs.SetInt("drug", Static.drug);
              PlayerPrefs.SetInt("cat1", Static.cat1);
              PlayerPrefs.SetInt("cat2", Static.cat2);
              PlayerPrefs.SetString("text", Static.text);
              PlayerPrefs.SetString("text1", Static.text1);
              PlayerPrefs.SetString("text2", Static.text2);
              PlayerPrefs.SetString("text3", Static.text3);
              PlayerPrefs.SetString("effect", Static.effect);
              PlayerPrefs.SetString("audio", Static.audio);
              PlayerPrefs.SetString("drug1", Static.drug1);
              PlayerPrefs.SetString("drug2", Static.drug2);
              PlayerPrefs.SetString("Showname", Static.Showname);
              PlayerPrefs.SetFloat("time", Static.time);
              PlayerPrefs.SetFloat("time1", Static.time1);
              PlayerPrefs.SetFloat("time2", Static.time2);
              PlayerPrefs.SetFloat("time3", Static.time3);
              PlayerPrefs.SetFloat("time0", Static.time0);

              PlayerPrefs.Save();
    }

    /*public void SendNotification(string title, string body, DateTime deliveryTime,
        int? badgeNumber = null, bool reschedule = false, string channelId = null,
        string smallIcon = null, string largeIcon = null)
    {
        IGameNotification notification = manager.CreateNotification();
        if (notification == null)
        {
            return;
        }

        notification.Title = title;
        notification.Body = body;
        notification.Group =
            !string.IsNullOrEmpty(channelId) ? channelId : ChannelId;
        notification.DeliveryTime = deliveryTime;
        notification.SmallIcon = smallIcon;
        notification.LargeIcon = largeIcon;


        if (badgeNumber != null)
        {
            notification.BadgeNumber = badgeNumber;
        }

        PendingNotification notificationToDisplay =
            manager.ScheduleNotification(notification);
        notificationToDisplay.Reschedule = reschedule;
    }
    #region UI buttons

    private string smallIconName = "icon_0";
    private string largeIconName = "icon_1";

    #endregion
    private double shortDelay = 0;*/

    /*public void ShortNote()
     {
         string title = "Стадия " + Static.stage;
         string body = Static.text;
         DateTime deliverTime = DateTime.UtcNow.AddSeconds(shortDelay);
         string channel = ChannelId;
         SendNotification(title, body, deliverTime, channelId: channel,
             smallIcon: smallIconName, largeIcon: largeIconName);
     }*/

    public void StartDrug()
    {
        SavePrefs();
        Bottom.onClick.AddListener(StartStage4);

        if (Static.drug == 0) //наркоты нет
        {
            Static.drug1 = Static.entry;
            Static.drug = 1;
            Static.stage = 0;

            Card();
            StartStage0();
        }

        else if (Static.drug1 == Static.entry) //одна наркота + такая же
        {
            Static.drug = 1;
            Static.stage = 3;
            ActiveDrugManager dataScript = GetComponent<ActiveDrugManager>();
            dataScript.OpenActiveCard();
            StartStage3();
        }

        else if (Static.drug == 1) //одна наркота + новая
        {
            Static.drug2 = Static.entry;


            foreach (Database p in db.data)
            {
                if (p.name == Static.drug2)
                {
                    Static.cat2 = p.cat;
                }
            }

            GameObject card = GameObject.Find("Root/Main/Screen/MainMenu/Menu/CardButton");
            card.GetComponent<Button>().enabled = false;
            card.GetComponent<EventTrigger>().enabled = false;
            card.GetComponent<Image>().sprite = Resources.Load<Sprite>("Design/Buttons/counitueButton");

            int result = Static.cat1 + Static.cat2;

            Static.drug1 = "mix" + result;

            if (result == 4)
            {
                Static.drug1 = "mix3";
            }

                if (result == 2) //рандомизируем наркоту
            {
                System.DateTime now = System.DateTime.Now;
                int number = now.Second;
                if ((number % 2) == 0)
                {
                    result = 2;
                }
                if ((number % 2) > 0)
                {
                    result = 1;
                }

                Static.drug1 = "mix" + result;
            }
            Debug.Log(result);
            Debug.Log(Static.drug1);

            TextAsset asset1 = Resources.Load("Data/mixbase") as TextAsset;
            mb = JsonUtility.FromJson<Mix>(asset1.text);

            foreach (Mixbase p in mb.data)
            {
                if (p.name == Static.drug1)
                {
                    Static.Showname = p.Showname;
                    Static.text1 = p.card1;
                    Static.text2 = p.card2;
                    Static.text3 = p.card3;
                    Static.effect = p.effect;
                    Static.time1 = p.time1 * 60;
                    Static.time2 = p.time2 * 60;
                    Static.time3 = p.time3 * 60;
                    Static.time0 = p.time0 * 60;
                    if (p.sound == 1)
                    {
                        Static.audio = "AudioClips/" + p.name + "1";
                        Static.sound = 1;
                    }
                }
            }

            Static.drug = 1;
            Static.stage = 0;

            StartStage0();
        }
    }

        public void Card()
        {
            //  Static.drug1 = Static.entry;
            foreach (Database p in db.data)
            {
                if (p.name == Static.drug1)
                {
                    Static.Showname = p.Showname;
                    Static.text1 = p.card1;
                    Static.text2 = p.card2;
                    Static.text3 = p.card3;
                    Static.effect = p.effect;
                    Static.time1 = p.time1 * 60;
                    Static.time2 = p.time2 * 60;
                    Static.time3 = p.time3 * 60;
                    Static.time0 = p.time0 * 60;
                    Static.cat1 = p.cat;
                    if (p.sound == 1)
                    {
                        Static.audio = "AudioClips/" + p.name + "1";
                        Static.sound = 1;
                    }
                }
            }
        }

        public void StartStage0() //до срабатывания; доступна только 1 стадия
        {
        SavePrefs();
        //manager.Platform.CancelAllScheduledNotifications();

        TimerButton.GetComponent<Image>().sprite = Resources.Load<Sprite>("Design/Buttons/roundButton_timer");

            Color32 color = new Color32(121, 4, 10, 255);
            textToEdit = Card1.GetComponentInChildren<TextMeshProUGUI>();
            textToEdit.text = "Неизвестно";
            textToEdit.color = color;
            textToEdit = Card2.GetComponentInChildren<TextMeshProUGUI>();
            textToEdit.text = "Неизвестно";
            textToEdit.color = color;
            textToEdit = Card3.GetComponentInChildren<TextMeshProUGUI>();
            textToEdit.text = "Неизвестно";
            textToEdit.color = color;
            textToEdit = Card4.GetComponentInChildren<TextMeshProUGUI>();
            textToEdit.text = "Неизвестно";
            textToEdit.color = color;

            textToEdit = Bottom.GetComponentInChildren<TextMeshProUGUI>();
            textToEdit.text = "Принять противоядие";

            Card1.GetComponent<Button>().enabled = true;
            Card1.GetComponent<EventTrigger>().enabled = true;
            Card2.GetComponent<Button>().enabled = false;
            Card2.GetComponent<EventTrigger>().enabled = false;
            Card3.GetComponent<Button>().enabled = false;
            Card3.GetComponent<EventTrigger>().enabled = false;
            Card4.GetComponent<Button>().enabled = false;
            Card4.GetComponent<EventTrigger>().enabled = false;

       // shortDelay = 5;
        Static.text = Static.text1;
        //ShortNote();

        if (Static.sound == 1)
            {
                AudioStatus.GetComponent<Image>().sprite = Resources.Load<Sprite>("Design/Buttons/roundButton_SoundOn");
            }

            //проверка на музыку, если да, то менять картинку AudioStatus
            StopAllCoroutines();

            ActiveDrugManager dataScript = GetComponent<ActiveDrugManager>();
            dataScript.OpenActiveCard();
            StartCoroutine(Stage0());
        }

        public void StartStage1() //1 стадия, доступна 2 стадия
        {
        SavePrefs();
        //manager.Platform.CancelAllScheduledNotifications();

        StopAllCoroutines();
            Static.stage = 1;

        Static.text = Static.text2;
        //shortDelay = Static.time1;
        //ShortNote();

        Card1.GetComponent<Button>().enabled = true;
            Card1.GetComponent<EventTrigger>().enabled = true;
            Card2.GetComponent<Button>().enabled = true;
            Card2.GetComponent<EventTrigger>().enabled = true;
            Card3.GetComponent<Button>().enabled = false;
            Card3.GetComponent<EventTrigger>().enabled = false;
            Card4.GetComponent<Button>().enabled = false;
            Card4.GetComponent<EventTrigger>().enabled = false;

            Color32 color = new Color32(121, 4, 10, 255);
            textToEdit = Card1.GetComponentInChildren<TextMeshProUGUI>();
            textToEdit.text = "Неизвестно";
            textToEdit.color = color;
            textToEdit = Card2.GetComponentInChildren<TextMeshProUGUI>();
            textToEdit.text = "Неизвестно";
            textToEdit.color = color;
            textToEdit = Card3.GetComponentInChildren<TextMeshProUGUI>();
            textToEdit.text = "Неизвестно";
            textToEdit.color = color;
            textToEdit = Card4.GetComponentInChildren<TextMeshProUGUI>();
            textToEdit.text = "Неизвестно";
            textToEdit.color = color;

            textToEdit = Card1.GetComponentInChildren<TextMeshProUGUI>(); //открыть карточку
            textToEdit.text = Static.text1;
            textToEdit = Status.GetComponentInChildren<TextMeshProUGUI>(); //поставить статус
            textToEdit.text = Static.text1;

            StartCoroutine(Stage1());
        }
        public void StartStage2() //2 стадия, доступны 1 и 3, 1 серая
        {
        SavePrefs();
        //manager.Platform.CancelAllScheduledNotifications();

        StopAllCoroutines();
            Static.stage = 2;

        Static.text = Static.text3;
        //shortDelay = Static.time2;
        //ShortNote();

        Card1.GetComponent<Button>().enabled = true;
            Card1.GetComponent<EventTrigger>().enabled = true;
            Card2.GetComponent<Button>().enabled = true;
            Card2.GetComponent<EventTrigger>().enabled = true;
            Card3.GetComponent<Button>().enabled = true;
            Card3.GetComponent<EventTrigger>().enabled = true;
            Card4.GetComponent<Button>().enabled = false;
            Card4.GetComponent<EventTrigger>().enabled = false;

            Color32 color = new Color32(121, 4, 10, 255);

            textToEdit = Card1.GetComponentInChildren<TextMeshProUGUI>(); //открыть карточку
            textToEdit.text = Static.text1;
            textToEdit.color = Color.gray;
            textToEdit = Card2.GetComponentInChildren<TextMeshProUGUI>(); //открыть карточку
            textToEdit.text = Static.text2;
            textToEdit.color = color;
            textToEdit = Status.GetComponentInChildren<TextMeshProUGUI>(); //поставить статус
            textToEdit.text = Static.text2;
        textToEdit = Card3.GetComponentInChildren<TextMeshProUGUI>();
        textToEdit.text = "Неизвестно";
        textToEdit.color = color;
        textToEdit = Card4.GetComponentInChildren<TextMeshProUGUI>();
        textToEdit.text = "Неизвестно";
        textToEdit.color = color;

        StartCoroutine(Stage2());
        }
        public void StartStage3() //3 стадия, доступны 2 и 4, 1 и 2 серые
        {
        SavePrefs();
        //manager.Platform.CancelAllScheduledNotifications();

        StopAllCoroutines();
            Static.stage = 3;

        Static.text = Static.effect;
        //shortDelay = Static.time3;
        //ShortNote();

        Card1.GetComponent<Button>().enabled = false;
            Card1.GetComponent<EventTrigger>().enabled = false;
            Card2.GetComponent<Button>().enabled = true;
            Card2.GetComponent<EventTrigger>().enabled = true;
            Card3.GetComponent<Button>().enabled = true;
            Card3.GetComponent<EventTrigger>().enabled = true;
            Card4.GetComponent<Button>().enabled = true;
            Card4.GetComponent<EventTrigger>().enabled = true;

            Color32 color = new Color32(121, 4, 10, 255);

            textToEdit = Card1.GetComponentInChildren<TextMeshProUGUI>(); //открыть карточку
            textToEdit.text = Static.text1;
            textToEdit.color = Color.gray;
            textToEdit = Card2.GetComponentInChildren<TextMeshProUGUI>(); //открыть карточку
            textToEdit.text = Static.text2;
            textToEdit.color = Color.gray;
            textToEdit = Card3.GetComponentInChildren<TextMeshProUGUI>(); //открыть карточку
            textToEdit.text = Static.text3;
            textToEdit.color = color;
            textToEdit = Status.GetComponentInChildren<TextMeshProUGUI>(); //поставить статус
            textToEdit.text = Static.text3;
            textToEdit = Card4.GetComponentInChildren<TextMeshProUGUI>();
            textToEdit.text = "Неизвестно";
            textToEdit.color = color;

            StartCoroutine(Stage3());
        }

        public void StartStage4() //4 стадия, 1-3 серые, 1-2 недоступы, противоядие недоступно
        {
        SavePrefs();
        //manager.Platform.CancelAllScheduledNotifications();

        StopAllCoroutines();
            Static.stage = 4;

        Static.text = "Нормальное состояние";
        //shortDelay = Static.time0;
        //ShortNote();

        Static.drug = 0;

            Card1.GetComponent<Button>().enabled = false;
            Card1.GetComponent<EventTrigger>().enabled = false;
            Card2.GetComponent<Button>().enabled = false;
            Card2.GetComponent<EventTrigger>().enabled = false;
            Card3.GetComponent<Button>().enabled = true;
            Card3.GetComponent<EventTrigger>().enabled = true;
            Card4.GetComponent<Button>().enabled = true;
            Card4.GetComponent<EventTrigger>().enabled = true;

            Color32 color = new Color32(121, 4, 10, 255);

            textToEdit = Card1.GetComponentInChildren<TextMeshProUGUI>(); //открыть карточку
            textToEdit.text = Static.text1;
            textToEdit.color = Color.gray;
            textToEdit = Card2.GetComponentInChildren<TextMeshProUGUI>(); //открыть карточку
            textToEdit.text = Static.text2;
            textToEdit.color = Color.gray;
            textToEdit = Card3.GetComponentInChildren<TextMeshProUGUI>(); //открыть карточку
            textToEdit.text = Static.text3;
            textToEdit.color = Color.gray;
            textToEdit = Card4.GetComponentInChildren<TextMeshProUGUI>(); //открыть карточку
            textToEdit.text = Static.effect;
            textToEdit.color = color;

            textToEdit = Status.GetComponentInChildren<TextMeshProUGUI>(); //поставить статус
            textToEdit.text = Static.effect;

            textToEdit = Bottom.GetComponentInChildren<TextMeshProUGUI>();
            textToEdit.text = "Снять симптомы";

        Bottom.onClick.RemoveListener(StartStage4);
        Bottom.onClick.AddListener(TakeAntidote);

        StartCoroutine(Stage4());
        }



        public IEnumerator Stage0()
        {
            _timeLeft = 5f * 60;
            time = 5f * 60;

            TimerImage.GetComponent<Image>().enabled = true;
            while (_timeLeft > 0)
            {
                _timeLeft -= Time.deltaTime;
                var normalizedValue = Mathf.Clamp(_timeLeft / time, 0.0f, 1.0f);
                TimerImage.fillAmount = normalizedValue; //визуал таймера
                yield return null;
            }
            TimerImage.GetComponent<Image>().enabled = false;
            TimerImage.fillAmount = 1;

          //  Handheld.Vibrate();

        StartStage1();
        }

        public IEnumerator Stage1()
        {
            if (Static.sound == 1)
            {
            AudioStatus.GetComponent<Image>().sprite = Resources.Load<Sprite>("Design/Buttons/roundButton_SoundOn");
                player.Stop();
                Static.audio = "AudioClips/" + Static.drug1 + "1";
                AudioClip click = Resources.Load<AudioClip>(Static.audio);
                player.clip = click;
                player.Play();
            }

            _timeLeft = Static.time1;
            time = Static.time1;

            TimerImage.GetComponent<Image>().enabled = true;
            while (_timeLeft > 0)
            {
                _timeLeft -= Time.deltaTime;
                var normalizedValue = Mathf.Clamp(_timeLeft / time, 0.0f, 1.0f);
                TimerImage.fillAmount = normalizedValue; //визуал таймера

            if ((_timeLeft % 5) == 0)
            {
                Static.time = _timeLeft;
                SavePrefs();
            }

                yield return null;
            }
            TimerImage.GetComponent<Image>().enabled = false;
            TimerImage.fillAmount = 1;
        
           // Handheld.Vibrate();

        StartStage2();
        }

        public IEnumerator Stage2()
        {
            if (Static.sound == 1)
            {
                AudioStatus.GetComponent<Image>().sprite = Resources.Load<Sprite>("Design/Buttons/roundButton_SoundOn");
                player.Stop();
                Static.audio = "AudioClips/" + Static.drug1 + "2";
                AudioClip click = Resources.Load<AudioClip>(Static.audio);
                player.clip = click;
                player.Play();
            }

            _timeLeft = Static.time2;
            time = Static.time2;

            TimerImage.GetComponent<Image>().enabled = true;
            while (_timeLeft > 0)
            {
                _timeLeft -= Time.deltaTime;
                var normalizedValue = Mathf.Clamp(_timeLeft / time, 0.0f, 1.0f);
                TimerImage.fillAmount = normalizedValue; //визуал таймера

            if ((_timeLeft % 5) == 0)
            {
                Static.time = _timeLeft;
                SavePrefs();
            }

            yield return null;
            }
            TimerImage.GetComponent<Image>().enabled = false;
            TimerImage.fillAmount = 1;

           // Handheld.Vibrate();

        StartStage3();
        }

        public IEnumerator Stage3()
        {
            if (Static.sound == 1)
            {
                AudioStatus.GetComponent<Image>().sprite = Resources.Load<Sprite>("Design/Buttons/roundButton_SoundOn");
                player.Stop();
                Static.audio = "AudioClips/" + Static.drug1 + "3";
                AudioClip click = Resources.Load<AudioClip>(Static.audio);
                player.clip = click;
                player.Play();
            }

            _timeLeft = Static.time3;
            time = Static.time3;

            TimerImage.GetComponent<Image>().enabled = true;
            while (_timeLeft > 0)
            {
                _timeLeft -= Time.deltaTime;
                var normalizedValue = Mathf.Clamp(_timeLeft / time, 0.0f, 1.0f);
                TimerImage.fillAmount = normalizedValue; //визуал таймера

            if ((_timeLeft % 5) == 0)
            {
                Static.time = _timeLeft;
                SavePrefs();
            }

            yield return null;
            }
            TimerImage.GetComponent<Image>().enabled = false;
            TimerImage.fillAmount = 1;

          //  Handheld.Vibrate();

        StartStage4();
        }

        public IEnumerator Stage4()
        {
            player.Stop();
            AudioStatus.GetComponent<Image>().sprite = Resources.Load<Sprite>("Design/Buttons/roundButton_soundOff_off");
            Static.sound = 0;

            _timeLeft = Static.time0;
            time = Static.time0;
            player.Stop();

            TimerImage.GetComponent<Image>().enabled = true;
            while (_timeLeft > 0)
            {
                _timeLeft -= Time.deltaTime;
                var normalizedValue = Mathf.Clamp(_timeLeft / time, 0.0f, 1.0f);
                TimerImage.fillAmount = normalizedValue; //визуал таймера

            if ((_timeLeft % 5) == 0)
            {
                Static.time = _timeLeft;
                SavePrefs();
            }

            yield return null;
            }
            TimerImage.GetComponent<Image>().enabled = false;
            TimerImage.fillAmount = 1;

           // Handheld.Vibrate();

        TakeAntidote();
    }


        public void TakeAntidote()         //стопаем таймер, приходим на главный экран
        {
            StopAllCoroutines();
        //   Handheld.Vibrate();
        SavePrefs();

        Color32 color = new Color32(121, 4, 10, 255);
            textToEdit = Card1.GetComponentInChildren<TextMeshProUGUI>();
            textToEdit.text = "Неизвестно";
            textToEdit.color = color;
            textToEdit = Card2.GetComponentInChildren<TextMeshProUGUI>();
            textToEdit.text = "Неизвестно";
            textToEdit.color = color;
            textToEdit = Card3.GetComponentInChildren<TextMeshProUGUI>();
            textToEdit.text = "Неизвестно";
            textToEdit.color = color;
            textToEdit = Card4.GetComponentInChildren<TextMeshProUGUI>();
            textToEdit.text = "Неизвестно";
            textToEdit.color = color;

        textToEdit = Status.GetComponentInChildren<TextMeshProUGUI>(); //поставить статус
        textToEdit.text = "Неизвестно";

        Static.stage = 0;
        Static.time = 0;

        Card1.GetComponent<Button>().enabled = true;
            Card1.GetComponent<EventTrigger>().enabled = true;
            Card2.GetComponent<Button>().enabled = true;
            Card2.GetComponent<EventTrigger>().enabled = true;
            Card3.GetComponent<Button>().enabled = true;
            Card3.GetComponent<EventTrigger>().enabled = true;
            Card4.GetComponent<Button>().enabled = true;
            Card4.GetComponent<EventTrigger>().enabled = true;

            TimerImage.GetComponent<Image>().enabled = false;
            AudioStatus.GetComponent<Image>().sprite = Resources.Load<Sprite>("Design/Buttons/roundButton_soundOff_off");
            Static.sound = 0;
            Static.drug = 0;
            Static.drug1 = "";
            player.Stop();

            TimerButton.GetComponent<Image>().sprite = Resources.Load<Sprite>("Design/Buttons/roundButton_timer_off");

            MainManager Check = GetComponent<MainManager>();
            Check.CloseWindows();

        Bottom.onClick.RemoveListener(TakeAntidote);
        Bottom.onClick.AddListener(StartStage4);

        GameObject card = GameObject.Find("Root/Main/Screen/MainMenu/Menu/CardButton");
        card.GetComponent<Button>().enabled = true;
        card.GetComponent<EventTrigger>().enabled = true;
        card.GetComponent<Image>().sprite = Resources.Load<Sprite>("Design/Buttons/menuButton");

        textToEdit = Bottom.GetComponentInChildren<TextMeshProUGUI>();
        textToEdit.text = "Принять противоядие";
    }
}
