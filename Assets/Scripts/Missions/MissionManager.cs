using UnityEngine;
using TMPro;

public class MissionManager : MonoBehaviour
{
    public TextMeshProUGUI missionTitle;
    public TextMeshProUGUI missionDescription;

    [SerializeField] private MissionDictionary missionDictionary;
    
    private GameManager gameManager;
    private CanvasGroup canvasGroup;

    private float t;
    private bool fadeFlag;

    void Start()
    {
        gameManager = GameObject.Find("GameManager").GetComponent<GameManager>();
        canvasGroup = GetComponent<CanvasGroup>();

        gameManager.onTurnUpdate.AddListener(ListenTurnUpdate);
    }

    void FixedUpdate()
    {
        if (fadeFlag)
        {
            t += 0.05f;
            canvasGroup.alpha = t;
            transform.localPosition += new Vector3(t/25, 0);

            if (t >= 1f)
            {
                fadeFlag = false;
            }
        }
    }

    public void ShowMission(int turn)
    {
        if (missionDictionary != null && missionDictionary.TryGetMission(turn, out Mission mission))
        {
            missionTitle.text = mission.Title;
            missionDescription.text = mission.Description;
        }
        else
        {
            missionTitle.text = "";
            missionDescription.text = "";
        }

        FadeInAnimation();
    }

    // ターン更新に反応する処理
    public void ListenTurnUpdate()
    {
        int turn = gameManager.GetCurrentTurn();
        ShowMission(turn);
    }

    public void FadeInAnimation()
    {
        t = 0f;
        canvasGroup.alpha = t;
        fadeFlag = true;
    }
}
