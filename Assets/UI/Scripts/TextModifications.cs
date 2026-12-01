using TMPro;
using UnityEngine;

[RequireComponent(typeof(TMP_Text))]
public class TextModifications : MonoBehaviour
{
    TMP_Text text;

    void Awake()
    {
        text = GetComponent<TMP_Text>();
    }

    public void Bold()
    {
        text.fontStyle |= FontStyles.Bold;
    }

    public void UnBold()
    {
        text.fontStyle &= ~FontStyles.Bold;
    }
}
