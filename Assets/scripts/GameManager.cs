using System;
using System.Collections.Generic;
using DefaultNamespace;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using Random = UnityEngine.Random;

public class GameManager : DefaultNamespace.Singleton<GameManager>
{
    [SerializeField] private Pipe pipeTemplate;
    [SerializeField] private float pipeSpeed = 2;
    private readonly int kPoolSize = 1;
    private readonly float kSpawnTriggerX = -3.5f;
    private readonly float kRightEdgeX = 3.5f;
    private int score = 0;
    private int lastIdx;
    private bool createFirstPipe = true;
    private BestObjectPool<Pipe> pool;
    public GameState m_GameState { get; set; } = GameState.NotStarted;
    [SerializeField] private TextMeshProUGUI m_ScoreText;
    private List<int> m_LeaderBoardScores;


    private void Awake()
    {
        m_LeaderBoardScores = new List<int>(5);
        initLeaderBoard();
        pool = new BestObjectPool<Pipe>(pipeTemplate, kPoolSize, kPoolSize);
        
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space))
            m_GameState = GameState.InProgress;

        if (m_GameState != GameState.InProgress)
            return;

        if (createFirstPipe)
        {
            SpawnOne();
            createFirstPipe = false;
        }
        
    }

    public void RemovePipesFromScreen(Pipe pipe)
    {
            pipe.makeActive(false, pipeSpeed);
            pool.ReleaseObject(pipe);
    }
    

    public void SpawnOne()
    {
        var pipe = pool.GetObject();
        pipe.transform.position = new Vector3(kRightEdgeX, Random.Range(-1f, 3f), 0f);
        pipe.makeActive(true, pipeSpeed);
    }

    public void IncreaseScore()
    {
        this.score++;
        Debug.Log("Score: " + this.score);
    }

    public void GameOver()
    {
        m_GameState = GameState.GameOver;
        var allPipes = FindObjectsByType<Pipe>(FindObjectsSortMode.None);
        
        foreach (var pipe in allPipes)
        {
            if (pipe.gameObject.activeInHierarchy) // pipe is in game 
            {
               pipe.makeActive(false, pipeSpeed);
            }
        }
        
        PlayerController.Instance.MakeInactive();
        this.setLeaderBoard();
        CanvasManager.Instance.ShowMenu(score, m_LeaderBoardScores);
        
    }

    public void OnStart()
    {
        score = 0;
        m_GameState = GameState.InProgress;
        removeAllPipesFromScreen();
        createFirstPipe = true;
    }

    private void setLeaderBoard()
    { 
        var leaderBoardToSet = new List<int>(5);
        
            for (int i = 0; i < m_LeaderBoardScores.Capacity; i++)
            {
                leaderBoardToSet.Add(m_LeaderBoardScores[i]);
            }
        
        leaderBoardToSet.Add(score);
        leaderBoardToSet.Sort((a, b) => b.CompareTo(a));

        for (int i = 0; i < m_LeaderBoardScores.Capacity; i++)
        {
            m_LeaderBoardScores[i] = leaderBoardToSet[i];
        }

    }

    private void initLeaderBoard()
    {
        for (int i = 0; i < m_LeaderBoardScores.Capacity; i++)
        {
            m_LeaderBoardScores.Add(0);
        }
    }

    private void removeAllPipesFromScreen()
    {
        var allPipes = FindObjectsByType<Pipe>(FindObjectsSortMode.None);
        
        foreach (var pipe in allPipes)
        {
            if (pipe.gameObject.activeInHierarchy) // pipe is in game 
            {
                pool.ReleaseObject(pipe);
            }
        }
    }
}
