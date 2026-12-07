using UnityEngine;
public class Database : MonoBehaviour
{
    private static string GetKey(int currentDifficulty)
    {
        return $"score_player_{((Difficulty)currentDifficulty).ToString()}";
    }

    public int GetScore(int currentDifficulty)
    {
        return PlayerPrefs.GetInt(GetKey(currentDifficulty), 0);
    }

    public void UpdateScore(int score, int currentDifficulty)
    {
        PlayerPrefs.SetInt(GetKey(currentDifficulty), score);
        PlayerPrefs.Save();
    }
}
