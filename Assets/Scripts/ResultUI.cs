
using UnityEngine;
using UnityEngine.UI;
using TMPro;

// Generated with AI assistance - ChatGPT.
// Customizes the victory and defeat screens.

public class ResultUI : MonoBehaviour
{
    public TMP_Text resultTitle;
    public TMP_Text resultMessage;
    public TMP_Text encouragementText;
    public TMP_Text restartHint;

    public Image resultIcon;
    public Sprite victoryIcon;
    public Sprite defeatIcon;

    private void LateUpdate()
    {
        if (resultTitle == null)
            return;

        string title = resultTitle.text.ToUpperInvariant();

        // Display the victory interface.
        if (title.Contains("VICTORY"))
        {
            resultTitle.color =
                new Color32(213, 245, 139, 255);

            resultIcon.sprite = victoryIcon;

            resultMessage.text =
                "You restored the Emerald Swamp!";

            encouragementText.text =
                "Nature thanks you, Guardian!";

            encouragementText.color =
                new Color32(213, 245, 139, 255);

            restartHint.text =
                "Press R to play again";
        }

        // Display the defeat interface.
        else if (title.Contains("GAME OVER"))
        {
            resultTitle.color =
                new Color32(240, 128, 128, 255);

            resultIcon.sprite = defeatIcon;

            resultMessage.text =
                "The swamp still needs your help.";

            encouragementText.text =
                "Every guardian deserves another chance.";

            encouragementText.color =
                new Color32(255, 190, 160, 255);

            restartHint.text =
                "Press R to try again";
        }
    }
}
