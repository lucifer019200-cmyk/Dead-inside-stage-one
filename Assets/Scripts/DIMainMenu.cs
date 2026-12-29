using UnityEngine;
using UnityEngine.SceneManagement;

public class DIMainMenu : MonoBehaviour
{
    void OnGUI()
    {
        float w = Mathf.Min(420, Screen.width * 0.8f);
        float x = (Screen.width - w) / 2;
        float y = Screen.height * 0.3f;

        GUIStyle title = new GUIStyle(GUI.skin.label);
        title.fontSize = 42;
        title.fontStyle = FontStyle.Bold;
        title.alignment = TextAnchor.MiddleCenter;

        GUI.Box(new Rect(x, y, w, 280), "");
        GUI.Label(new Rect(x, y + 20, w, 70), "DEAD INSIDE", title);

        if (GUI.Button(new Rect(x + 35, y + 125, w - 70, 55), "START"))
            SceneManager.LoadScene("StageOne");

        if (GUI.Button(new Rect(x + 35, y + 195, w - 70, 45), "QUIT"))
            Application.Quit();
    }
}
