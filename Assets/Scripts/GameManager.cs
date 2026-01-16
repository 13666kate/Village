using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
//using UnityEngine.UIElements;

public class GameManager : MonoBehaviour
{
    public Peasents characterPeasantsFermer;
    public Warriior characterWarriorsSwordsman;
    public Warriior characterWarriorsDoubleSlaer;
    public Enemies characterEnemies;


    private Characters character;

    public ImageTimer imageTimerHarvesting;
    public ImageTimer imageTimerEnemyRaid;
    public ImageTimer imageTimerEatWheat;

   

    public TextMeshProUGUI WheatValueText; //—сылка на текст значени€ колличества денег
    public TextMeshProUGUI PeasantsValueText; //—сылка на текст значени€ колличества кресть€н
    public TextMeshProUGUI WarriorsValueText; //——ылка на  колличество воинов Text
    public TextMeshProUGUI CountFermerTwoWheat; //ссылка на количество фермеров на данный момент
    public TextMeshProUGUI CountWarriorsOneAttack; //ссылка на колличество воинов которые за раз убивают одного врага 
    public TextMeshProUGUI CountWarriorsTwoAttack; //ссылка на колличесво воиинов, кооторые за раз убивают вдух врагов
    public TextMeshProUGUI CountEnemies; //ссылка на колличество нападаемых  воинов после циклв

    [SerializeField] private TextMeshProUGUI CoutRaid;
    [SerializeField] private TextMeshProUGUI CountPeasents;
    [SerializeField] private TextMeshProUGUI CountWheat;
    [SerializeField] private TextMeshProUGUI CountDiedWarriors;


    [SerializeField] Button ExitMainMenu;
    public Button Hiring;

    public Image IconMusic;
    public Button ButonMusic;
    public Sprite Music_off;
    public Sprite Music_on;

    public Button PauseButton;
    public Image PauseButtonImage;
    public Sprite PauseSprite;
    public Sprite PlaySprite;
    public TextMeshProUGUI ResumeGeneral;
    public TextMeshProUGUI ResumeDialog;
    public Button ButtonBack;

    [SerializeField] private TextMeshProUGUI RaidText;


    private int QuantityOfWheatPeasants; //колличество пшеницы, приносимое при найме кресть€нина. 
    private int[] HiringWarriorMoneyValue; // стоимость найма воинов. 
    private int QuantityOfMoneyIncrimentPeasants; // олличество приносимых денег при продаже пшеницы.
    private int EnemiesOnTheRaid; //  олличество врагов при набеге, завис€т от пройденных циклов

   private int  CountWarriors = 0;







    // public  image;
    void Start()
    {
        UpdateMusicIcon();
        ButtonBack.gameObject.SetActive(false);
        CountWarriors = characterWarriorsSwordsman.CountTypeCharactersStart + characterWarriorsDoubleSlaer.CountTypeCharactersStart;
        PeasantsValueText.text =  characterPeasantsFermer.CountTypeCharactersStart.ToString();
        CountFermerTwoWheat.text  = characterPeasantsFermer.CountTypeCharactersStart.ToString();
     
        WarriorsValueText.text  = characterWarriorsSwordsman.CountTypeCharactersStart.ToString();

        CountWarriorsOneAttack.text = characterWarriorsSwordsman.CountTypeCharactersStart.ToString();
        CountWarriorsTwoAttack.text = characterWarriorsDoubleSlaer.CountTypeCharactersStart.ToString();

        CountEnemies.text = characterEnemies.QantityCharacterTypes.ToString();

        ExitMainMenu.onClick.AddListener(() =>
        {
            characterPeasantsFermer.AudioSourceWheat.Stop();
            UnityEngine.SceneManagement.SceneManager.LoadScene(
             UnityEngine.SceneManagement.SceneManager.GetActiveScene().buildIndex);
        });

        PauseButton.onClick.AddListener(() => { 
            PauseGame();
        });
        ButonMusic.onClick.AddListener(() => MusicListenner());

        RaidText.text = characterEnemies.cicleAttack.ToString();
    }

      

    // Update is called once per frame
    void Update()
    {
        UpdateUI();
    }
    private void UpdateUI()
    {
        CountWarriorsOneAttack.text = characterWarriorsSwordsman.CountTypeCharactersStart.ToString();
        CountWarriorsTwoAttack.text = characterWarriorsDoubleSlaer.CountTypeCharactersStart.ToString();

        CountWarriors = characterEnemies.GetCountTypeCharactersStart();
        imageTimerHarvesting.TickOnce();


        characterPeasantsFermer.TimerTick(TextOutputPeasents: WheatValueText, imageTimerHarvesting: imageTimerHarvesting);
        characterWarriorsSwordsman.TimerTick(TextOutputPeasents: WheatValueText, imageTimerHarvesting: imageTimerEatWheat);
        characterWarriorsDoubleSlaer.TimerTick(TextOutputPeasents: WheatValueText, imageTimerHarvesting: imageTimerEatWheat);
        characterEnemies.TimerTick(TextOutputPeasents: WheatValueText, imageTimerHarvestings: imageTimerEnemyRaid);

        PeasantsValueText.text = characterPeasantsFermer.CountTypeCharactersStart.ToString();
        WarriorsValueText.text = CountWarriors.ToString();
        CountEnemies.text = characterEnemies.QantityCharacterTypes.ToString();

        CoutRaid.text = characterEnemies.RaidCounts.ToString();
        CountWheat.text = characterEnemies.WheatCounts.ToString();
        CountPeasents.text = characterPeasantsFermer.CountTypeCharactersStart.ToString();
        CountDiedWarriors.text = characterEnemies.DiedWarriors.ToString();

        RaidText.text = characterEnemies.cicleAttack.ToString();
    }

    private bool Pause;

    public void PauseGame()
    { 
        if (Pause)
        {
            Time.timeScale = 1;
            PauseButtonImage.sprite = PlaySprite;
           

        }
        else
        {
            Time.timeScale = 0;
            PauseButtonImage.sprite = PauseSprite;
            ResumeGeneral.text = "ѕродолжить";
            ResumeDialog.text = "ѕродолжить";
            ButtonBack.gameObject.SetActive(true); 

        }
        Pause = !Pause;
    }

    private  static bool music = true;
    public void MusicListenner()
    {
        music = !music;
        UpdateMusicIcon();
    }


    private void UpdateMusicIcon()
    {
        AudioListener.pause = !music;
        IconMusic.sprite = music ? Music_on : Music_off;
    }


}

