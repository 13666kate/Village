using TMPro;
using UnityEngine;
using UnityEngine.UI;
using static UnityEngine.Rendering.GPUSort;

public class StateMachine : MonoBehaviour
{

    [SerializeField] public GameObject GeneralScreen;
    [SerializeField] public GameObject DialogScreen;
    [SerializeField] public GameObject VillageGameScreen;
    [SerializeField] public  GameObject DiedScreen;
    [SerializeField] private GameObject[] cards; // все карточки

    [SerializeField] public Image imageBagroundDiedScreen;
    [SerializeField] public TextMeshProUGUI textSuccsesfullGame;
    [SerializeField] public Image imageBagroundDiedScreenArch;
    [SerializeField] public Image colorFrame;

    private GameObject currentCard;
    private GameObject currentScreen;
    private GameObject currentScreenGeneral;

    void Start()
    {
        GeneralScreen.SetActive(true);
        currentScreenGeneral = GeneralScreen;
    }

    public void StateScreen(GameObject state)
    {
        if (currentScreen == state)
            return;

        if (currentScreen != null)
        {
            currentScreen.SetActive(false);
        }

        // Включаем новый экран
        state.SetActive(true);
        currentScreen = state;
    }

    public void ShowCard(GameObject cardToShow)
    {
        try
        {
            if (currentCard == cardToShow) return;

            // Выключаем все карточки
            foreach (GameObject card in cards)
            {
                card.SetActive(false);
            }

            // Включаем нужную карточку
            if (cardToShow != null)
            {
                cardToShow.SetActive(true);
                currentCard = cardToShow;
            }
        }
        catch (System.Exception ex)
        {
            Debug.LogError("Ошибка: " + ex.Message);
        }

    }
}

   
