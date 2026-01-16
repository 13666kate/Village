using System.Collections.Generic;
using System.Threading;
using TMPro;
using Unity.VisualScripting;
using UnityEditorInternal;
using UnityEngine;
using UnityEngine.UI;

public class Enemies : Characters
{



    [SerializeField] private Warriior warriiorOneAttack; //ссылка на первый тип воинов
    [SerializeField] private Warriior warriiorTwoAttack; //ссылка на второй тип воинов 
    public List<Warriior> allWarriors = new List<Warriior>();  //заносим все данные в лист, для подсчета определенных значений 
    [SerializeField] private new Audio audio;                                                           //  [SerializeField] private GameObject DiedScreen; // экран окончания игры
    
    public List<Peasents> allPeasnts = new List<Peasents>();
    public StateMachine statemashine;
    public AudioSource Buttle;

   
    //  public TextMeshProUGUI StartButtonGameText;

    private int countAttact = 3; // через  какое колличество циклов будут увеличиваться количесво врагов
    public int cicleAttack = 0; // счетчик для подсчета пройденных циклов атак-
    private int countEnemies = 2; // на сколько будут увеличиваться количество врагов после определенного колличества циклов 
    public int RaidCounts = 0;
    public int WheatCounts = 0;
    public int DiedWarriors = 0;


    [SerializeField] private int qantityCharacterTypes = 2;
    public override int QantityCharacterTypes { get => qantityCharacterTypes; set => qantityCharacterTypes = value; } //общее количество  нападаемых  врагов

    public List<ImageTimer> imageTimerList; //лист хранящий все imagetimer Loop, для остановки всех таймеров или определенных манипуляций с ними
    public TextMeshProUGUI CountTypeTwoWheat;

    private void Start()
    {
        
        //добавляем в лист всех  типы воинов
        allWarriors.Add(warriiorOneAttack);
        allWarriors.Add(warriiorTwoAttack);
        // присваиваем колличество необходимых циклов, уоторые нужно пройти прежде чем прибавить врагов
        cicleAttack = countAttact;
        WheatCount = 10;
       

    }


    //сколько пшеницы будут тратить  общее колличество воинов по окончанию  таймера трапезы бойцов. 
    public override void TimerTick(TextMeshProUGUI TextOutputPeasents,
                            ImageTimer imageTimerHarvestings)
    {
        //WheatCount += personCount * WheatPerPerson;
        if (imageTimerHarvestings.Tick)
        {

            EnemiesDied(imageTimers: imageTimerList);

            cicleAttack--; // кажый цикл таймера отнимаем значение от общего 

            if (cicleAttack == 0) // если прошли определенное колличество циклов 
            {
                QantityCharacterTypes += countEnemies; //прибавляем воинов
                cicleAttack = countAttact; //возобновляем колличество циклов 
                RaidCounts = RaidsCount++;
                WheatCounts = WheatCount;
                //считаем  общее количество рейдов
            }
            audio.PlaySounds(Buttle);
        }

        TextOutputPeasents.text = WheatCount.ToString(); // 

    }
    //функция для подсчета общего колличества урона со всех воинов
    public int GetTotalDamage()
    {
        int totalDamage = 0;
        foreach (var warrior in allWarriors)
        {
            totalDamage += warrior.CountTypeCharactersStart * warrior.DamageToTheEnemy;
        }
        return totalDamage;
    }

    public int GetCountTypeCharactersStart()
    {
        int totaCountTypeCharactersStart = 0;
        foreach (var warrior in allWarriors)
        {
            totaCountTypeCharactersStart += warrior.CountTypeCharactersStart;
        }
        return totaCountTypeCharactersStart;
    }


    //Функция для подсчета смерти воинов в зависмости от общего урона и нападаемых врагов 
    public void EnemiesDied(List<ImageTimer> imageTimers)
    {
        int totalDamage = GetTotalDamage(); // общий урон воинов
        int enemiesToKill = QantityCharacterTypes; // общее колличество врагов

      // StartButtonGameText.text = "Начать Игру";
        Debug.Log($"Общий урон войск: {totalDamage}");
        Debug.Log($"Количество врагов: {QantityCharacterTypes}");
        // если общий урон наносимый бойцами иссяк, а враги остались 
        if (totalDamage < enemiesToKill)
        {
            //останавливаем все таймеры
            foreach (var imageTimer in imageTimers)
            {
                if (imageTimer != null)
                {
                    //переходим на экран смерти
                    imageTimer.StopTimer();
                    audio.StopSounds(Buttle);
                    Debug.Log("Урон меньше, чем враги — таймер остановлен!");

                }
            }
            statemashine.GeneralScreen.SetActive(true);
            statemashine.StateScreen(statemashine.DiedScreen);

            return;
        }

        // Урона достаточно — убиваем врагов

        foreach (var warrior in allWarriors)
        {
            if (enemiesToKill <= 0) break;

            // Суммарный урон всех воинов этого типа
            int totalWarriorDamage = warrior.CountTypeCharactersStart * warrior.DamageToTheEnemy;
            int enemiesKilledByWarrior = Mathf.Min(totalWarriorDamage, enemiesToKill);

            // Сколько воинов реально участвует в убийстве
            int warriorsUsed = Mathf.CeilToInt((float)enemiesKilledByWarrior / warrior.DamageToTheEnemy);

            // Уменьшаем количество воинов
            warrior.CountTypeCharactersStart -= warriorsUsed;
            // DamegeCount =-Mathf.Max(0, DamegeCount - enemiesKilledByWarrior);
            if (warrior.CountTypeCharactersStart < 0) warrior.CountTypeCharactersStart = 0;

            enemiesToKill -= enemiesKilledByWarrior;
            DiedWarriors += warriorsUsed;
            if (RaidsCount == 3 && WheatCount >= 50)
            {
                //делаем постоянную проверку, если  пережито 3 нападения и пшеницы больше  или  50 едениц то выйигрываем
                //Показываем эеран смерти но переделанный (превращаем в эран победы)
                statemashine.imageBagroundDiedScreen.color = new Color32(r: 22, g: 149, b: 26, 50);
                statemashine.imageBagroundDiedScreenArch.color = new Color32(r: 22, g: 149, b: 26, 255);
                statemashine.colorFrame.color = new Color32(r: 74, g: 101, b: 75, 255);
                 audio.StopSounds(Buttle);
                statemashine.textSuccsesfullGame.text = "Победа";
                statemashine.GeneralScreen.SetActive(true);
                statemashine.StateScreen(statemashine.DiedScreen);
                return;

            }
            Debug.Log($"{warrior.name} убил {enemiesKilledByWarrior} врагов, осталось {enemiesToKill}, воинов осталось {warrior.CountTypeCharactersStart}");
        }
    }



    }





