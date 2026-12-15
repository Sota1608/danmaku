using System.Collections;
using UnityEngine;
using UnityEngine.UIElements;

[RequireComponent(typeof(PanelRenderer))]
public class GameOverManager : MonoBehaviour
{
    public float typingSpeed = 0.15f;

    private PanelRenderer panelRenderer;
    private Label gameOverLabel;
    private bool isShowing = false;
    private int uiVersion = -1;

    void Awake()
    {
        Time.timeScale = 1f;

        panelRenderer = GetComponent<PanelRenderer>();
        panelRenderer.RegisterUIReloadCallback(OnUIReload);
    }

    void OnDestroy()
    {
        if (panelRenderer != null)
        {
            panelRenderer.UnregisterUIReloadCallback(OnUIReload);
        }
    }

    void OnUIReload(
        PanelRenderer renderer,
        VisualElement root,
        int version)
    {
        if (version == uiVersion) return;

        uiVersion = version;

        gameOverLabel = new Label("");

        gameOverLabel.style.position = Position.Absolute;
        gameOverLabel.style.left = 0;
        gameOverLabel.style.right = 0;
        gameOverLabel.style.top = 0;
        gameOverLabel.style.bottom = 0;

        gameOverLabel.style.unityTextAlign =
            TextAnchor.MiddleCenter;

        gameOverLabel.style.fontSize = 64;
        gameOverLabel.style.color = Color.red;
        gameOverLabel.style.unityFontStyleAndWeight =
            FontStyle.Bold;

        gameOverLabel.style.display = DisplayStyle.None;

        root.Add(gameOverLabel);
    }

    public void ShowGameOver()
    {
        if (isShowing || gameOverLabel == null) return;

        isShowing = true;

        gameOverLabel.style.display = DisplayStyle.Flex;

        Time.timeScale = 0f;

        StartCoroutine(DisplayText());
    }

    IEnumerator DisplayText()
    {
        string message = "GAME OVER!";

        gameOverLabel.text = "";

        foreach (char letter in message)
        {
            gameOverLabel.text += letter;

            yield return new WaitForSecondsRealtime(typingSpeed);
        }
    }
}