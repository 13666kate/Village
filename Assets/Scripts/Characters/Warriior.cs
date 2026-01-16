using System;
using System.Threading;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class Warriior:Characters
{
    [SerializeField] private  Enemies enemies;
    [SerializeField] private new Audio audio;
    [SerializeField] private StateMachine stateMachine;
    
    public virtual int CoutnMoneyTypeWarriors => 2; //Это колличество денег по найму крестьянина по умолчанию  не зависимо от его типа (2 монеты)
    public virtual float TimeHiringWarriors => 60f; //Время сбора по умолчанию  каждого крестьянина


    [SerializeField] private int damageToTheEnemy = 0;
    public override int DamageToTheEnemy { get => damageToTheEnemy; set => damageToTheEnemy = value; }


    //Колличество определенного типа Воинов
    [SerializeField] private int countTypeCharactersStart = 0;
    public override int CountTypeCharactersStart { get => countTypeCharactersStart; set => countTypeCharactersStart = value; }




    //сколько съедает пшеницы  по умолчанию один    воин 
    [SerializeField] private int countWheatTypeCharacter = 0; 
    public override int CountWheatTypeCharacter { get => countWheatTypeCharacter; set => countWheatTypeCharacter = value; }


    public ImageTimer imageTimerHarvesting;
    public Button Hiring;
    public TextMeshProUGUI CountTypeTwoWheat;
    public AudioSource Eat;
    



    public void Start()
    {
      
        Hiring.onClick.AddListener(() => {
            StartImageTimer(ImageTimerType: imageTimerHarvesting);

            }
        ); 
       
    }


    public void Update()
    {
        imageTimerHarvesting.TickOnce();
        UpdateQantityCharactersType(imageTimerHarvesting, CountTypeTwoWheat, CountTypeCharactersStart);
        if (!imageTimerHarvesting.isActive)
        {
            Hiring.interactable = true;
        }
    }



    //сколько пшеницы будут приносить общее колличество крестьян по окончанию  таймера сбора пшеницы. 
    public override void TimerTick(TextMeshProUGUI TextOutputPeasents,
                              ImageTimer imageTimerHarvesting)
    {
     
        if (imageTimerHarvesting.Tick)
        {
            WheatCount = Mathf.Max(0, WheatCount - CountTypeCharactersStart * CountWheatTypeCharacter);
            if (WheatCount < CountWheatTypeCharacter)
            {
                foreach (var imageTimer in enemies.imageTimerList)
                {
                    if (imageTimer != null)
                    {
                        //переходим на экран смерти
                        imageTimer.StopTimer();
                       
                        Debug.Log("Нет возможности прокормить бойцов- проигрыш!");

                    }
                }
                stateMachine.GeneralScreen.SetActive(true);
                stateMachine.StateScreen(stateMachine.DiedScreen);

                return;
            

        }
            audio.PlaySounds(Eat);
         

        }
        
        TextOutputPeasents.text = WheatCount.ToString();

    }


    //Запускает Timer 
    public void StartImageTimer(ImageTimer ImageTimerType)
    {
        if (WheatCount < CountWheatTypeCharacter)
        {
            Hiring.interactable = false;
            return;
        }

        if (!ImageTimerType.isActive)
        {
            Hiring.interactable = false;  // выключаем кнопку пока идёт таймер
            ImageTimerType.StartTimer();
        }

    }

    public void StopButtleSound()
    {
        audio.StopSounds(Eat);
    }

}













