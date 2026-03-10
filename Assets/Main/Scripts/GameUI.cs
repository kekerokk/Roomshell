using TMPro;
using UnityEngine;
public class GameUI : MonoBehaviour {
    [SerializeField] TMP_Text _fullScreenText;
    
    public void ShowFullscreenMessage(string msg) => _fullScreenText.SetText(msg);

    public void Hide() => _fullScreenText.SetText(string.Empty);
}
