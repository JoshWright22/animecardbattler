using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Networking;

public class API : MonoBehaviour
{
    private string ApiLink = "https://animebattleapi.azurewebsites.net/api/";

    // Start is called before the first frame update
    void Start()
    {
        StartCoroutine(GetTeamRequest(ApiLink));
        StartCoroutine(PostTeamRequest(ApiLink));
    }

    public void GetNewEnemyTeam()
    {
        
    }

    IEnumerator PostTeamRequest(string uri)
    {
        WWWForm form = new WWWForm();
        string json = Team.GetJson(CardData.currentEnemyTeam);
        Debug.Log(json);
        using (UnityWebRequest webRequest = UnityWebRequest.Post(uri + "PostTeam", json, "application/json"))
        {
            yield return webRequest.SendWebRequest();
            switch (webRequest.result)
            {
                    case UnityWebRequest.Result.Success:
                    Debug.Log("Upload Succeeded");
                    break;  
                default:
                    Debug.Log("Conncetion failed");
                    Debug.LogError(webRequest.error);
                    break; 
            }
        }
         
    }

    IEnumerator GetTeamRequest(string uri)
    {
        using (UnityWebRequest webRequest = UnityWebRequest.Get(uri + "GetTeam"))
        {
            yield return webRequest.SendWebRequest();
            switch (webRequest.result)
            {
                case UnityWebRequest.Result.Success:
                    Debug.Log("Connection Succeded " + webRequest.downloadHandler.text);
                    break;  
                default:
                    Debug.Log("Conncetion failed");
                    Debug.LogError(webRequest.error);
                    break; 
            }
        }
    }
}
