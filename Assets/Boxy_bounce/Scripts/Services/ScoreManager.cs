using UnityEngine;
using System;
using System.Collections;

namespace OnefallGames
{
    public class ScoreManager : MonoBehaviour
    {
        public static ScoreManager Instance { get; private set; }

        public int Score { get; private set; }

        public int BestScore { get; private set; }

        public bool HasNewBestScore { get; private set; }

        public static event Action<int> ScoreUpdated = delegate {};
        public static event Action<int> BestScoreUpdated = delegate {};
        public int prevLvl;
        public int forNextLevel;
        public int lvl = 1;
        public Congrats congrats;
        private const string BESTSCORE = "BESTSCORE";
        private const string SCORE = "SCORE";
        // key name to store high score in PlayerPrefs

        void Awake()
        {
            if (Instance)
            {
                DestroyImmediate(gameObject);
            }
            else
            {
                Instance = this;
                DontDestroyOnLoad(gameObject);
            }
            Score = 0;
            lvl = 1;
        }

        void Start()
        {
            Reset();
        }

        public void Reset() {
            congrats = FindObjectOfType<Congrats>();
            Score = 0;
            forNextLevel = 0;
            // Initialize highscore
            BestScore = PlayerPrefs.GetInt(BESTSCORE, 0);
            HasNewBestScore = false;
        }

        public void AddScore(int amount)
        {
            if (amount < 0) {
                if (Score + amount < 0) {
                    congrats.DecreaseScore(-Score);
                    Score = 0;
                    forNextLevel = 0;
                } else {
                    congrats.DecreaseScore(amount);
                    Score += amount;
                    forNextLevel += amount;
                }
            } else {
                Score += amount;
                forNextLevel += amount;
            }

            if (forNextLevel > 75 + lvl) {
                forNextLevel = 0;
                lvl += 1;
            }
            
            if (amount > 2) {
                congrats.OnSubLevel();
            }

            // Fire event
            ScoreUpdated(Score);

            if (Score > BestScore)
            {
                UpdateHighScore(Score);
                HasNewBestScore = true;
            }
            else
            {
                HasNewBestScore = false;
            }
        }

        public void UpdateHighScore(int newHighScore)
        {
            // Update highscore if player has made a new one
            if (newHighScore > BestScore)
            {
                BestScore = newHighScore;
                PlayerPrefs.SetInt(BESTSCORE, BestScore);
                BestScoreUpdated(BestScore);
            }
        }
    }
}
