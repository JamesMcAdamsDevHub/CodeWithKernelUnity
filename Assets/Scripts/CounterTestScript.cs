using TMPro;
using UnityEngine;
using UnityEngine.UI;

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
        exitButton.onClick.AddListener(OnExitPressed);

    }

    public void SetCount(int value)
    {
        count = value;
        UpdateCountText();
    }

    void OnIncreasePressed()
    {
        count++;
        UpdateCountText();
    }

    void OnDecreasePressed()
    {
        count--;
        UpdateCountText();
    }

    void OnExitPressed()
    {

    }

    void UpdateCountText()
    {
        countText.text = count.ToString();
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
