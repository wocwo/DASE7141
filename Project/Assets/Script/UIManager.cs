using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using System.Collections;
public class UIManager : MonoBehaviour
{
    public event System.Action OnTimerEnd;
    [Header("文本")]
    public TextMeshProUGUI textTimer;
    public TextMeshProUGUI textScore;
    public TextMeshProUGUI textHits;
    [Header("计时器最大时间")]
    public int TimerCount = 60;

    public GameObject endUI;
    public TextMeshProUGUI textResult;
    public Button btnAgain;
    public Button btnQuit;

    public int Score => score;

    private int score = 0;
    private int hits = 0;
    private int timer = 0;
    private WaitForSeconds waitForSeconds = new WaitForSeconds(1);
    private void Awake()
    {
        ResetUI();
        btnQuit.onClick.AddListener(() =>
        {
            Application.Quit();
        });
        btnAgain.onClick.AddListener(() =>
        {
            SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        });
    }
    public void StartCountDown()
    {
        StartCoroutine(IECountDown());
    }
    public void AddScore()
    {
        score++;
        textScore.text = "Score:" + score;
    }
    public void UpdateHits(int hit)
    {
        hits = hit;
        textHits.text = "Hits:" + hits;
    }

    public void ResetUI()
    {
        int score = 0;
        int hits = 0;
        int timer = 60;
        textTimer.text = "Time:" + timer;
        textScore.text = "Score:" + score;
        textHits.text = "Hits:" + hits;
    }
    public void ShowResult(string result)
    {
        textResult.text = result;
        endUI.gameObject.SetActive(true);
    }

    private IEnumerator IECountDown()
    {
        timer = TimerCount;
        while (timer > 0)
        {
            textTimer.text = "Time:" + timer;
            yield return waitForSeconds;
            timer--;
        }

        OnTimerEnd?.Invoke();
    }
}
