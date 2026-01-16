using TMPro;
using UnityEngine;

public abstract class  Characters : MonoBehaviour
{
    public abstract void TimerTick(TextMeshProUGUI TextOutput, ImageTimer imageTimerHarvesting);

  
    public static int WheatCount { get; set; } = 10;
    public static int VictoryWheat  { get; set; } = 50;

    public static int RaidsCount { get; set; } = 0;

    public virtual int  DamageToTheEnemy {get; set; }

    public virtual int CountTypeCharactersStart{ get; set; }
    
    public virtual int QantityCharacterTypes { get; set; }
    
    public virtual int CountWheatTypeCharacter { get; set; }



    public virtual void UpdateQantityCharactersType(ImageTimer ImageTimerType, TextMeshProUGUI OutputText, int result)
    {

        ImageTimerType.TickOnce();
        OutputText.text = result.ToString();

        if (ImageTimerType.Tick)
        {

            CountTypeCharactersStart++;
            QantityCharacterTypes++;
           
            Debug.Log($"CountTypePeasantsStart: {CountTypeCharactersStart}");

            OutputText.text = result.ToString();
            ImageTimerType.Tick = false;
          

        }
       
    }
}
