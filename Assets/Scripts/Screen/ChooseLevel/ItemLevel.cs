using UnityEngine;
using UnityEngine.UI;

public class ItemLevel : MonoBehaviour
{
    [SerializeField] private Text txtLevel, txtTime;

    [SerializeField] private Image imgBgTime;
    public void ShowView(int level)
    {
        txtLevel.text = $"{level + 1}";
    }
}