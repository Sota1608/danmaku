
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameOver_Manager : MonoBehaviour
{
    public GameObject gameOverPanel;

    // タイトル画面のシーン名
    public string titleSceneName = "Title";

    void Start()
    {
        // 最初はゲームオーバー画面を非表示にする
        gameOverPanel.SetActive(false);
    }

    // ゲームオーバー画面を表示する
    public void ShowGameOver()
    {
        gameOverPanel.SetActive(true);

        // ゲームを一時停止する
        Time.timeScale = 0;
    }

    // 現在のステージを最初からやり直す
    public void Retry()
    {
        Time.timeScale = 1;

        SceneManager.LoadScene(
            SceneManager.GetActiveScene().buildIndex
        );
    }

    // タイトル画面に戻る
    public void ReturnToTitle()
    {
        Time.timeScale = 1;

        SceneManager.LoadScene(titleSceneName);
    }
}

