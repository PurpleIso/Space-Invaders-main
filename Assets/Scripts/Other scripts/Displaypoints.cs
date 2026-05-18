using UnityEditor.Build.Reporting;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class Displaypoints : MonoBehaviour
{
    public TextMeshProUGUI pointsText;

    private void Update()
    {
        pointsText.text = "Enemies killed: " + Enemy.points;
    }

    //updates the UI text to show how many enemies you have killed
}
