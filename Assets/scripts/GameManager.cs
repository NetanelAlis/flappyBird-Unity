using System;
using System.Collections.Generic;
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
    private bool isRunning;
    private int lastIdx;
    private bool createFirstPipe = true;
    private BestObjectPool<Pipe> pool;

    private void Awake()
    {
        pool = new BestObjectPool<Pipe>(pipeTemplate, kPoolSize, kPoolSize);
        
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space))
            isRunning = true;

        if (!isRunning)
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
        var allPipes = FindObjectsByType<Pipe>(FindObjectsSortMode.None);
        foreach (var pipe in allPipes)
        {
            if (pipe.gameObject.activeInHierarchy) // pipe is in game 
            {
               pipe.makeActive(false, pipeSpeed);
            }
        }
    }
}
