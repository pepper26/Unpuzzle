using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class LevelManager : MonoBehaviour
{
    public static LevelManager Instance;

    public List<Brick> allBricks = new List<Brick>();
    public LevelData[] allLevels;
    private GameObject currentLevel;
    private int currentIndex = -1;

    private int target;
    public int remaining = 0;
    public Text scoreMove;
    public Text level;
    public bool isEnd;

    public GameObject playUI;
    public GameObject finishUI;


    void Awake()
    {
        Instance = this;
        isEnd = false;
        LoadLevel(0);
        finishUI.SetActive(false);
    }
    void Start()
    {
        CheckRemainingBricks();
    }

    private void Update()
    {
        scoreMove.text = " MOVE: " + target.ToString();
        level.text = "LEVEL " + (currentIndex + 1).ToString();
        if (remaining == 0 && target >= 0) 
        {
            LoadNextLevel();
        }
        else if (target <= 0 && remaining > 0 )
        {
            isEnd = true;
            finishUI.SetActive(true);
        }
    }

    public void CheckBricks()
    {
        foreach (var brick in allBricks)
        {
            if (brick.isLocked)
            {
                brick.ReduceLock();
            }
        }
    }

    public void CheckRemainingBricks()
    {
        GameObject[] brickObjects = GameObject.FindGameObjectsWithTag("Brick");
        allBricks.Clear();

        foreach (GameObject obj in brickObjects)
        {
            Brick brick = obj.GetComponent<Brick>();
            if (brick != null)
            {
                allBricks.Add(brick);
            }
        }

        remaining = 0;
        foreach (var brick in allBricks)
        {
            if (brick.gameObject.activeInHierarchy)
            {
                remaining++;
            }
        }
    }

    public void TargetWin()
    {
        target--;
    }


    public void LoadLevel(int index)
    {
        if (index < 0 || index >= allLevels.Length)
        {
            return;
        }


        if (currentLevel != null)
            Destroy(currentLevel);

        LevelData data = allLevels[index]; 

        currentLevel = Instantiate(data.levelPrefab);
        currentIndex = index;

        target = data.pressLimit; 
    }

    public void LoadNextLevel()
    {
        LoadLevel(currentIndex + 1);
        CheckRemainingBricks();
    }

    public void RetryLevel()
    {
        if (currentLevel != null)
            Destroy(currentLevel);

        LoadLevel(currentIndex);

        isEnd = false;
        finishUI.SetActive(false);
    }

}

