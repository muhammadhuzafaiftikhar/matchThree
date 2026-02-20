using UnityEngine;

namespace Match3.Level
{
    public class LevelProgressSaver : MonoBehaviour
    {
        private const string UnlockedLevelKey = "Match3_UnlockedLevel";
        private const string HighScoreKeyPrefix = "Match3_HighScore_";
        private const string StarsKeyPrefix = "Match3_Stars_";

        public int GetUnlockedLevel()
        {
            return PlayerPrefs.GetInt(UnlockedLevelKey, 1);
        }

        public void SaveLevelComplete(int levelNumber, int score, int stars)
        {
            // Unlock next level
            int currentUnlocked = GetUnlockedLevel();
            if (levelNumber >= currentUnlocked)
            {
                PlayerPrefs.SetInt(UnlockedLevelKey, levelNumber + 1);
            }

            // Save high score
            string scoreKey = HighScoreKeyPrefix + levelNumber;
            int existingScore = PlayerPrefs.GetInt(scoreKey, 0);
            if (score > existingScore)
            {
                PlayerPrefs.SetInt(scoreKey, score);
            }

            // Save stars
            string starsKey = StarsKeyPrefix + levelNumber;
            int existingStars = PlayerPrefs.GetInt(starsKey, 0);
            if (stars > existingStars)
            {
                PlayerPrefs.SetInt(starsKey, stars);
            }

            PlayerPrefs.Save();
        }

        public int GetHighScore(int levelNumber)
        {
            return PlayerPrefs.GetInt(HighScoreKeyPrefix + levelNumber, 0);
        }

        public int GetStars(int levelNumber)
        {
            return PlayerPrefs.GetInt(StarsKeyPrefix + levelNumber, 0);
        }

        public void ResetAllProgress()
        {
            PlayerPrefs.DeleteAll();
            PlayerPrefs.Save();
        }
    }
}
