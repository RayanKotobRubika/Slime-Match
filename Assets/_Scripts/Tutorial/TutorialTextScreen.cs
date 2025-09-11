using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class TutorialTextScreen : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI _text;
    [SerializeField] private Image _crabImage;
    [SerializeField] private Image _textBox;

    public void UpdateScreen(TutorialSequenceElement sequenceElement)
    {
        _text.text = sequenceElement.Text;
    }
}
