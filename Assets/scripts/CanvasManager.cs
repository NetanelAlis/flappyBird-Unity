using System.Collections.Generic;
using DefaultNamespace;
using TMPro;
using UnityEditor;
using UnityEngine;

public class CanvasManager : Singleton<CanvasManager>
{
    [SerializeField] private GameObject m_Logo;
    [SerializeField] private GameObject m_StartScreen;
    [SerializeField] private GameObject m_MenuScreen;
    [SerializeField] private List<TextMeshProUGUI> m_leaderBoard;
    [SerializeField] private TextMeshProUGUI m_Score;
    [SerializeField] private TextMeshProUGUI m_CurrentGameScore;
    
    
    private void Start()
    {
        m_Logo.SetActive(true);
        m_StartScreen.SetActive(true);
        m_MenuScreen.SetActive(false);
        m_CurrentGameScore.gameObject.SetActive(false);
    }
    
    public void OnStartButtonClickedHandler()
    {
        GameManager.Instance.OnStart();
        PlayerController.Instance.MakeActive();
        m_Logo.SetActive(false);
        m_StartScreen.SetActive(false);
        m_MenuScreen.SetActive(false);
        m_CurrentGameScore.gameObject.SetActive(true);
        m_CurrentGameScore.text = "0";

    }
    
    public void OnReStartButtonClickedHandler()
    {
        GameManager.Instance.OnStart();
        PlayerController.Instance.MakeActive();
        m_Logo.SetActive(false);
        m_StartScreen.SetActive(false);
        m_MenuScreen.SetActive(false);
        m_CurrentGameScore.gameObject.SetActive(true);
        m_CurrentGameScore.text = "0";

    }

    public void ShowMenu(int score, List<int> leaderBoard)
    {
        m_Logo.SetActive(false);
        m_MenuScreen.SetActive(true);
        m_Score.text = "Score: " + score;
        m_CurrentGameScore.gameObject.SetActive(false);
        for (int i = 0; i < leaderBoard.Count; i++)
        {
            m_leaderBoard[i].text = (i+1) +  ". " + leaderBoard[i];
        
        }

    }
    
    public void OnQuitButtonClickedHandler()
    {
#if UNITY_EDITOR
        EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }

    public void UpdateGameScore(int score)
    {
        m_CurrentGameScore.text = score + "";
    }

}