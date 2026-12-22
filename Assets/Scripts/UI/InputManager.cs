using UnityEngine;
using TMPro;
using Fungus;
using System.Collections;
using System;

/// <summary>
/// InputField・GetInputコマンドなどの補助を行う
/// </summary>
public class InputManager : MonoBehaviour {
    // fungus
    [SerializeField]
    private Flowchart flowchart;

    private GameObject input;
    private TMP_InputField _inputField;
    private TMP_Text placeholder;

    private string variableKey;

    private bool isInputFinished;

    void Start() {
        input = gameObject;
        _inputField = input.GetComponent<TMP_InputField>();
        placeholder = _inputField.GetComponentInChildren<TMP_Text>();
        
        InitInput();
        input.SetActive(false);
    }

    void InitInput() {
        _inputField.text = "";
        isInputFinished = false;
    }

    public IEnumerator StartInput(Action callback) {
        // 入力を開始
        InitInput();
        input.SetActive(true);

        // 入力が終わったらコールバック
        yield return new WaitUntil(() => isInputFinished);
        callback();
    }

    public void EndInput() {
        if (flowchart == null || string.IsNullOrWhiteSpace(variableKey)) {
            Debug.LogError("InputManager needs a Flowchart and a target string variable.", this);
            return;
        }

        var flowchartVariable = flowchart.GetVariable<StringVariable>(variableKey);
        if (flowchartVariable == null) {
            Debug.LogError($"Flowchart string variable '{variableKey}' was not found.", this);
            return;
        }

        var playerObject = GameObject.FindGameObjectWithTag("Player");
        var profileContext = playerObject != null
            ? playerObject.GetComponent<PlayerProfileContext>()
            : null;
        if (profileContext == null) {
            Debug.LogError("The Player object must have a PlayerProfileContext component.", this);
            return;
        }

        PlayerName playerName;
        try {
            playerName = new PlayerName(_inputField.text);
        }
        catch (ArgumentException exception) {
            Debug.LogWarning($"Could not accept player name: {exception.Message}", this);
            _inputField.ActivateInputField();
            return;
        }

        profileContext.ChangeName(playerName);
        flowchartVariable.Value = playerName.Value;

        // Inputを非表示
        input.SetActive(false);
        isInputFinished = true;
    }

    public void SetPlaceholder(string text) {
        placeholder.text = text;
    }

    public void SetVariableKey(string key) {
        variableKey = key;
    }
}
