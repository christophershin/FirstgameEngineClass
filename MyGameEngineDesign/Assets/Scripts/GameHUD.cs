using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEditor.PackageManager;
using UnityEngine;

public class GameHUD : MonoBehaviour, IObserver
{

    [SerializeField] private List<Subject> playerSubject;
    [SerializeField] RectTransform playerHealthBar;
    [SerializeField] private TextMeshProUGUI ammoText;
    [SerializeField] private TextMeshProUGUI Score;
    private int scoreCount = 0;

    private void OnEnable()
    {
        foreach (Subject i in playerSubject)
        {

            i.AddObserver(this);
        }
    }

    private void OnDisable()
    {

        foreach (Subject i in playerSubject)
        {

            i.RemoveObserver(this);
        }
    }



    public void OnNotify(Events events, float value, float maxValue)
    {

        if (events == Events.shoot)
        {
            ammoText.text = value + " / " + maxValue + " ammo";
        }

        if(events == Events.EnemyDied)
        {
            scoreCount += 10;
            Score.text = "Score: " + scoreCount;
        }
    }

}
