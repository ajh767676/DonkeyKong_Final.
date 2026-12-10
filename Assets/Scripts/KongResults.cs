using System.Collections;
using System.Collections.Generic;
using System.Text;
using System.Text.RegularExpressions;
using TMPro;
using UnityEngine;
using UnityEngine.Networking;
using UnityEngine.UI;

public class KongResults : MonoBehaviour
{
    public TMP_Text resultsText;
    public TMP_Text leaderboardText;
    public Button playAgainButton;
    public Button exitButton;

    public bool scoreComesFirst = false;

    private const string BaseUrl =
        "https://104-129-130-168.us-tx-cloud-xip.com/";

    private class Entry
    {
        public string name;
        public int level;
        public int score;
    }

    private IEnumerator Start()
    {
        resultsText.richText = false;
        leaderboardText.richText = false;

        playAgainButton.interactable = false;
        exitButton.interactable = false;

        resultsText.text =
            "Player: " + KongSettings.PlayerName +
            "\nLevel: " + KongSettings.FinalLevel +
            "    Score: " + KongSettings.FinalScore;

        leaderboardText.text = "Saving and loading results...";

        if (KongSettings.PendingUpload)
        {
            string url = BaseUrl +
                "updateDonkeyKong.php?name=" +
                UnityWebRequest.EscapeURL(KongSettings.PlayerName) +
                "&level=" + KongSettings.FinalLevel +
                "&score=" + KongSettings.FinalScore +
                "&points=" + KongSettings.FinalScore +
                "&time=0";

            Debug.Log("Save URL: " + url);

            using (UnityWebRequest request = UnityWebRequest.Get(url))
            {
                request.timeout = 15;
                yield return request.SendWebRequest();

                string body = request.downloadHandler.text;

                if (request.result != UnityWebRequest.Result.Success ||
                    body.Contains("Fatal error") ||
                    body.Contains("Warning:"))
                {
                    resultsText.text += "\nSave failed—check Console.";

                    Debug.LogError(
                        "Save failed: " + request.error +
                        "\nServer response: " + body);
                }
                else
                {
                    KongSettings.PendingUpload = false;
                }
            }
        }

        using (UnityWebRequest request = UnityWebRequest.Get(
            BaseUrl + "getDonkeyKong.php"))
        {
            request.timeout = 15;
            yield return request.SendWebRequest();

            if (request.result != UnityWebRequest.Result.Success)
            {
                leaderboardText.text =
                    "Could not load leaderboard: " + request.error;
            }
            else
            {
                Debug.Log("Database rows:\n" +
                          request.downloadHandler.text);

                ShowLeaderboard(request.downloadHandler.text);
            }
        }

        playAgainButton.interactable = true;
        exitButton.interactable = true;
    }

    private void ShowLeaderboard(string data)
    {
        List<Entry> entries = new List<Entry>();

        foreach (string line in data.Split('\n'))
        {
            Match match = Regex.Match(
                line.Trim(),
                @"^(.+?)\s+(\d+)\s+(\d+)(?:\s+[0-9.]+)?$");

            if (!match.Success)
            {
                continue;
            }

            int first;
            int second;

            if (!int.TryParse(match.Groups[2].Value, out first) ||
                !int.TryParse(match.Groups[3].Value, out second))
            {
                continue;
            }

            entries.Add(new Entry
            {
                name = match.Groups[1].Value.Trim(),
                level = scoreComesFirst ? second : first,
                score = scoreComesFirst ? first : second
            });
        }

        entries.Sort((a, b) =>
        {
            int comparison = b.score.CompareTo(a.score);
            return comparison != 0
                ? comparison : b.level.CompareTo(a.level);
        });

        StringBuilder text = new StringBuilder("TOP 10\n");

        for (int i = 0; i < Mathf.Min(10, entries.Count); i++)
        {
            Entry entry = entries[i];

            text.AppendLine(
                (i + 1) + ". " + entry.name +
                "    Level: " + entry.level +
                "    Score: " + entry.score);
        }

        if (entries.Count == 0)
        {
            text.AppendLine("No readable records found.");
        }

        leaderboardText.text = text.ToString();

        // Show the last game's record fetched from the database.
        Entry current = entries.Find(entry =>
            entry.name == KongSettings.PlayerName &&
            entry.level == KongSettings.FinalLevel &&
            entry.score == KongSettings.FinalScore);

        if (current != null)
        {
            resultsText.text =
                "Player: " + current.name +
                "\nLevel: " + current.level +
                "    Score: " + current.score;
        }
    }
}