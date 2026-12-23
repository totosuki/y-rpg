using System;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Unity adapter that updates a MessageTrigger from the current game turn.
/// Turn-to-key lookup lives in TurnMessageMap.
/// </summary>
public class MessageUpdater : MonoBehaviour
{
    [SerializeField] private MessageTrigger messageTrigger;

    // Existing Inspector format: reception[2:5], reception[2,6,8], reception[2].
    public List<string> messageList;

    private TurnMessageMap messageMap;
    private GameManager gameManager;

    private void Start()
    {
        GameObject gameManagerObject = GameObject.Find("GameManager");
        gameManager = gameManagerObject.GetComponent<GameManager>();

        try
        {
            messageMap = TurnMessageMap.Parse(messageList ?? new List<string>());
        }
        catch (FormatException exception)
        {
            Debug.LogError("Invalid turn message configuration: " + exception.Message, this);
            messageMap = TurnMessageMap.Parse(new List<string>());
        }

        gameManager.onTurnUpdate.AddListener(UpdateMessage);
    }

    public void UpdateMessage()
    {
        int turn = gameManager.GetCurrentTurn();
        messageTrigger.message = GetMessageByTurn(turn) ?? string.Empty;
    }

    public string GetMessageByTurn(int turn)
    {
        return messageMap == null ? null : messageMap.GetMessageKey(turn);
    }
}
