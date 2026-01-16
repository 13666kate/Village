using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.TextCore.Text;
using UnityEngine.UI;

public  class Peasents : Characters

{

    [SerializeField] private new Audio audio;
    public virtual int CoutnMoneyTypePeasants => 2; //Это колличество денег по найму крестьянина по умолчанию  не зависимо от его типа (2 монеты)
    public virtual float TimeHiringPeasants => 60f; //Время сбора по умолчанию  каждого крестьянина


  
   
    [SerializeField] private int countTypeCharactersStart = 0;
    public override int CountTypeCharactersStart { get => countTypeCharactersStart; set => countTypeCharactersStart = value; }



    [SerializeField] private int qantityCharacterTypes = 0;
    public override int QantityCharacterTypes { get => qantityCharacterTypes; set => qantityCharacterTypes = value; }




    [SerializeField] private int countWheatTypeCharacter = 1; 
    public override int CountWheatTypeCharacter {get => countWheatTypeCharacter; set => countWheatTypeCharacter = value; }



    public ImageTimer imageTimerHarvesting;
    public Button Hiring;
    public TextMeshProUGUI CountTypeTwoWheat;
    public AudioSource AudioSourceWheat;




    public void Start()
    {
        Hiring.onClick.AddListener(() => StartImageTimer(ImageTimerType: imageTimerHarvesting));

    }


    public void Update()
    {
        imageTimerHarvesting.TickOnce();  
        UpdateQantityCharactersType(imageTimerHarvesting, CountTypeTwoWheat, CountTypeCharactersStart);
    }



    //сколько пшеницы будут приносить общее колличество крестьян по окончанию  таймера сбора пшеницы. 
    public override void  TimerTick(TextMeshProUGUI TextOutputPeasents,
                              ImageTimer imageTimerHarvesting)
    {
       
        //WheatCount += personCount * WheatPerPerson;
        if (imageTimerHarvesting.Tick)
        {
            
           
            WheatCount += QantityCharacterTypes * CountWheatTypeCharacter;
            audio.PlaySounds(AudioSourceWheat);
        }
        TextOutputPeasents.text = WheatCount.ToString();
     
    }

    //Запускает Timer 
    public void StartImageTimer(ImageTimer ImageTimerType)
    {
        if (!ImageTimerType.isActive)
        {
            Hiring.interactable = false;
            ImageTimerType.StartTimer();

        }
        

            Hiring.interactable = true;

        
  

    }
    
       



    }




