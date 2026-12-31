using TMPro;
using UnityEngine;
using UnityEngine.UI;
using System.Collections;
using UnityEngine.Networking;

public class CounterTestScript : MonoBehaviour
{
    [SerializeField] Button increaseButton;
    [SerializeField] Button decreaseButton;
    [SerializeField] Button exitButton;
    [SerializeField] TextMeshProUGUI countText;

    private int count;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        increaseButton.onClick.AddListener(OnIncreasePressed);
        decreaseButton.onClick.AddListener(OnDecreasePressed);
        exitButton.onClick.AddListener(WebsiteBridge.ExitActivity);

        StartCoroutine(LoadCount());
    }

    [System.Serializable]
    private class CounterResponse
    {
        public int count;
    }

    private IEnumerator LoadCount(int delta = 0)
    {
        const string counterPath = "/api/counter_test";
        string endpoint = "http://localhost:3000" + counterPath;

        if (System.Uri.TryCreate(Application.absoluteURL, System.UriKind.Absolute, out var url) && (url.Scheme == "http" || url.Scheme == "https"))
        {
            endpoint = new System.Uri(url, counterPath).AbsoluteUri;
        }

        using var request = delta == 0
            ? UnityWebRequest.Get(endpoint)
            : UnityWebRequest.Post(endpoint, $"{{\"delta\":{delta}}}", "application/json");

        increaseButton.interactable = false;
        decreaseButton.interactable = false;
        exitButton.interactable = false;

        try
        {
            request.timeout = 15;
            yield return request.SendWebRequest();
        }
        finally
        {
            increaseButton.interactable = true;
            decreaseButton.interactable = true;
            exitButton.interactable = true;
        }

        if (request.result != UnityWebRequest.Result.Success)
        {
            Debug.LogError($"Could not load count from {endpoint}: {request.error}");
            yield break;
        }

        var response = JsonUtility.FromJson<CounterResponse>(request.downloadHandler.text);
        SetCount(response.count);
        Debug.Log($"Loaded count {response.count} from {endpoint}");
    }

    public void SetCount(int value)
    {
        count = value;
        UpdateCountText();
    }

    void OnIncreasePressed()
    {
        StartCoroutine(LoadCount(1));
    }

    void OnDecreasePressed()
    {
        StartCoroutine(LoadCount(-1));
    }

    void UpdateCountText()
    {
        countText.text = count.ToString();
    }
}
