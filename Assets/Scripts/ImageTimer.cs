using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ImageTimer : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created

    public float maxTime;
    private Image image;
    public  float currentTime;
    public bool isActive = false;
    public bool Tick = false;
    public bool loopTick  = false;

   
 
    void Start()
    {
       
        image = GetComponent<Image>();
       
        image.fillAmount = 0f;
        currentTime = 0;
    }

    void Update()
    {
        if (loopTick)
        {
            TickLoop();
        }
        else
        {
            TickOnce();
        }
           
    }

    public void StartTimer()
    {
        isActive = true;
        currentTime = 0f;
        image.fillAmount = 0f;
        Tick = false;
      
    }

    public void StartTimerInvert()
    {
        isActive = true;
        currentTime = maxTime;
        image.fillAmount = 0f;
        Tick = false;
    }
 
    //остановка тайммера
    public void StopTimer()
    {
        isActive = false;
        Tick = false;
        image.fillAmount = 0f;
        currentTime = 0f;
        loopTick = false;
    }
    //Функция используется на прогрессбаре, один раз, при  нажатии кнопки. 
    public void TickOnce()
    {
       if (!isActive) return;

        Tick = false;
        currentTime += Time.deltaTime;
        
        if (currentTime >= maxTime)
        {
            currentTime = 0f;
            isActive = false;
            Tick = true;
        }

        image.fillAmount = currentTime / maxTime;
    }

    //Функция используется на прогрессбарах, для постоянного цикла
      public void TickLoop()
    {
      //  if (!isActive) return;
        Tick = false;
        currentTime += Time.deltaTime;
       if ( currentTime >= maxTime)
        {
            currentTime = 0;
            Tick = true;
           

        }
        image.fillAmount = currentTime / maxTime;
    }
}
