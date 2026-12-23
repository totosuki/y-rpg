using Fungus;
using UnityEngine;

/// <summary>
/// Unity adapter that turns an interaction into a request to a Fungus Flowchart.
/// </summary>
public class MessageTrigger : InteractionTrigger
{
    [SerializeField] private bool isEnemy;
    [SerializeField] private bool dontChangeCanMove;

    // Fungus block key
    [ConditionalDisableInInspector(nameof(isEnemy), false, conditionalInvisible: true)]
    public string message;

    [HideInInspector]
    public bool isTalking;

    [ConditionalDisableInInspector(nameof(isEnemy), true, conditionalInvisible: true)]
    public string onBattleEndMessage;

    private FungusConversationSession conversationSession;

    private void Awake()
    {
        GameObject player = GameObject.Find("Player");
        PlayerController playerController = player.GetComponent<PlayerController>();

        string flowchartName = isEnemy ? "BattleFlowchart" : "Flowchart";
        GameObject flowchartObject = GameObject.Find(flowchartName);
        Flowchart flowchart = flowchartObject.GetComponent<Flowchart>();

        if (isEnemy)
            message = "encounter";

        conversationSession = new FungusConversationSession(
            this,
            flowchart,
            playerController,
            !dontChangeCanMove);
    }

    private void Start()
    {
        onInteract.AddListener(InvokeBlock);
    }

    public void InvokeBlock()
    {
        if (string.IsNullOrEmpty(message))
            return;

        isTalking = true;
        conversationSession.Start(message, isEnemy ? onBattleEndMessage : null, () =>
        {
            interacted = false;
            isTalking = false;
        });

        // The session may decline to start when another conversation is already running.
        isTalking = conversationSession.IsRunning;
    }

    public void DontStopTalkOnce()
    {
        conversationSession.ContinueIntoNextBlockOnce();
    }

    public void SetFireOnCollision(bool flag)
    {
        fireOnCollision = flag;
    }

    public void SetDontChangeCanMove(bool flag)
    {
        dontChangeCanMove = flag;
        conversationSession.SetManagePlayerMovement(!flag);
    }
}
