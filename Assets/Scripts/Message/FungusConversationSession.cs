using System;
using System.Collections;
using Fungus;
using UnityEngine;

/// <summary>
/// Runs one Fungus conversation and owns the wait/movement lifecycle around it.
/// Unity components provide the Flowchart and coroutine host.
/// </summary>
public sealed class FungusConversationSession
{
    private readonly MonoBehaviour coroutineHost;
    private readonly Flowchart flowchart;
    private readonly PlayerController playerController;
    private bool managePlayerMovement;
    private bool continueIntoNextBlockOnce;

    public bool IsRunning { get; private set; }

    public FungusConversationSession(
        MonoBehaviour coroutineHost,
        Flowchart flowchart,
        PlayerController playerController,
        bool managePlayerMovement)
    {
        this.coroutineHost = coroutineHost;
        this.flowchart = flowchart;
        this.playerController = playerController;
        this.managePlayerMovement = managePlayerMovement;
    }

    public void Start(string messageKey, string battleEndMessage, Action onFinished)
    {
        if (string.IsNullOrEmpty(messageKey) || IsRunning)
            return;

        if (!string.IsNullOrEmpty(battleEndMessage))
            flowchart.SetStringVariable("on_end_message", battleEndMessage);

        if (managePlayerMovement)
            playerController.DisableCanMove();

        IsRunning = true;
        coroutineHost.StartCoroutine(Run(messageKey, onFinished));
    }

    public void ContinueIntoNextBlockOnce()
    {
        continueIntoNextBlockOnce = true;
    }

    public void SetManagePlayerMovement(bool shouldManageMovement)
    {
        managePlayerMovement = shouldManageMovement;
    }

    private IEnumerator Run(string messageKey, Action onFinished)
    {
        flowchart.SendFungusMessage(messageKey);

        int targetBlockCount = 0;
        yield return new WaitUntil(() =>
        {
            int executingBlockCount = flowchart.GetExecutingBlocks().Count;
            if (executingBlockCount != targetBlockCount)
                return false;

            if (continueIntoNextBlockOnce)
            {
                targetBlockCount = 1;
                continueIntoNextBlockOnce = false;
                return false;
            }

            if (targetBlockCount == 1)
            {
                targetBlockCount = 0;
                return false;
            }

            return true;
        });

        yield return new WaitForSeconds(0.5f);

        if (managePlayerMovement)
            playerController.EnableCanMove();

        IsRunning = false;
        onFinished?.Invoke();
    }
}
