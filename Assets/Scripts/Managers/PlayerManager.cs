using UnityEngine;
using LootLocker.Requests;
using System.Collections;

public class PlayerManager : MonoBehaviour
{
    public Leaderboard leaderboard;

    void Start()
    {
        StartCoroutine(SetupRoutine());
    }

    IEnumerator SetupRoutine()
    {
        yield return LoginRoutine();

        // Set the player name from PlayerPrefs
        if (PlayerPrefs.HasKey("PlayerName"))
        {
            yield return StartCoroutine(SetPlayerNameRoutine(PlayerPrefs.GetString("PlayerName")));
        }
        else
        {
            // Fallback - should not happen but just in case
            Debug.LogWarning("No player name found, using default");
            yield return StartCoroutine(SetPlayerNameRoutine("Survivor" + Random.Range(1000, 9999)));
        }

        yield return leaderboard.FetchTopHighscoresRoutine();
    }

    IEnumerator LoginRoutine()
    {
        bool done = false;

        LootLockerSDKManager.StartGuestSession((response) =>
        {
            if (response.success)
            {
                Debug.Log("Player was logged in");
                PlayerPrefs.SetString("PlayerID", response.player_id.ToString());
                done = true;
            }
            else
            {
                Debug.Log("Could not start session");
                done = true;
            }
        });

        yield return new WaitWhile(() => done == false);
    }

    // Method to set player name in LootLocker
    IEnumerator SetPlayerNameRoutine(string name)
    {
        bool done = false;

        LootLockerSDKManager.SetPlayerName(name, (response) =>
        {
            if (response.success)
            {
                Debug.Log("Successfully set player name: " + name);
                done = true;
            }
            else
            {
                Debug.Log("Failed to set player name: " + response.errorData.message);
                done = true;
            }
        });

        yield return new WaitWhile(() => done == false);
    }
}