using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class DebugController : MonoBehaviour
{
    public InputActionReference toggleConsoleAction;
    public InputActionReference submitInputAction; // optional - if empty, Enter is handled in OnGUI

    const float HelpPanelHeight = 300;

    bool showConsole;
    bool showHelp;
    string input = "";
    string feedbackMessage = "";
    Vector2 scroll;
    Coroutine clearFeedbackCoroutine;

    readonly List<DebugCommandBase> commandList = new List<DebugCommandBase>();

    public bool ShowConsole
    {
        get { return showConsole; } // read-only
    }

    // Commands
    //public static DebugCommand<bool> ROSEBUD;
    public static DebugCommand HELP;
    public static DebugCommand COMPLETEQUEST;
    public static DebugCommand DELETEALLITEMS;

    private void Awake()
    {

        HELP = new DebugCommand("help", "Shows all commands", "help", () =>
        {
            showHelp = true;
        });
        commandList.Add(HELP);

        COMPLETEQUEST = new DebugCommand("completeQuest", "Completes the current quest. Must be run after human stops talking.", "CompleteQuest", () =>
        {
            FindAnyObjectByType<GamePlayLogic>().CompleteQuestCheat();
        });
        commandList.Add(COMPLETEQUEST);

        DELETEALLITEMS = new DebugCommand("deleteItems", "Removes all items from the players inventory", "DeleteItems", () =>
        {
            Items.DeleteAllItemsDebug();
        });
        commandList.Add(DELETEALLITEMS);
    }

    private bool HasToggleAction => toggleConsoleAction != null && toggleConsoleAction.action != null;
    private bool HasSubmitAction => submitInputAction != null && submitInputAction.action != null;

    private void OnEnable()
    {
        if (HasToggleAction)
        {
            toggleConsoleAction.action.performed += OnToggleConsole;
            toggleConsoleAction.action.Enable();
        }
        else
        {
            Debug.LogError("DebugController: 'Toggle Console Action' is not assigned in the Inspector - the console can't be opened.", this);
        }

        if (HasSubmitAction)
        {
            submitInputAction.action.performed += OnSubmit;
            submitInputAction.action.Enable();
        }
    }

    private void OnDisable()
    {
        if (HasToggleAction) toggleConsoleAction.action.performed -= OnToggleConsole;
        if (HasSubmitAction) submitInputAction.action.performed -= OnSubmit;
    }

    public void OnToggleConsole(InputAction.CallbackContext context)
    {
        showConsole = !showConsole;
        input = "";
        showHelp = false;
        feedbackMessage = "";
    }

    private void OnGUI()
    {
        if (!showConsole) return;

        Event e = Event.current;
        if (!HasSubmitAction && e.type == EventType.KeyDown &&
            (e.keyCode == KeyCode.Return || e.keyCode == KeyCode.KeypadEnter))
        {
            SubmitInput();
            e.Use();
        }

        float y = 0f;

        if (showHelp)
        {
            GUI.Box(new Rect(0, y, Screen.width, HelpPanelHeight), "");
            Rect viewport = new Rect(0, 0, Screen.width - 30, 20 * commandList.Count);
            scroll = GUI.BeginScrollView(new Rect(0, y + 5f, Screen.width, HelpPanelHeight - 10f), scroll, viewport);
            for (int i = 0; i < commandList.Count; i++)
            {
                DebugCommandBase command = commandList[i];
                string label = $"{command.CommandFormat} - {command.CommandDescription}";
                Rect labelRect = new Rect(5, 20 * i, viewport.width - 10, 20);
                GUI.Label(labelRect, label);
            }
            GUI.EndScrollView();
            y += HelpPanelHeight;
        }

        GUI.Box(new Rect(0, y, Screen.width, 30), "");
        GUI.backgroundColor = new Color(0, 0, 0, 0);
        GUI.SetNextControlName("console");
        input = GUI.TextField(new Rect(10f, y + 5f, Screen.width - 20f, 20f), input);
        GUI.FocusControl("console");
        GUI.Label(new Rect(10f, y + 30f, Screen.width - 20f, 20f), feedbackMessage);
    }

    public void OnSubmit(InputAction.CallbackContext context)
    {
        SubmitInput();
    }

    private void SubmitInput()
    {
        if (!showConsole) return;
        HandleInput();
        input = "";
    }

    private void HandleInput()
    {
        string[] properties = (input ?? "").Trim().Split(new[] { ' ' }, System.StringSplitOptions.RemoveEmptyEntries);

        if (properties.Length == 0) return;

        string inputCommand = properties[0];

        foreach (DebugCommandBase commandBase in commandList)
        {
            if (!string.Equals(commandBase.CommandID, inputCommand, System.StringComparison.OrdinalIgnoreCase))
                continue;

            if (commandBase is DebugCommand cmdNoArg)
            {
                cmdNoArg.Invoke();
                CommandCorrectAnswer();
            }
            else if (commandBase is DebugCommand<string> cmdString)
            {
                if (properties.Length > 1)
                {
                    cmdString.Invoke(properties[1]);
                    CommandCorrectAnswer();
                }
                else ShowFeedback($"Command '{inputCommand}' requires an argument.");
            }
            else if (commandBase is DebugCommand<bool> cmdBool)
            {
                if (properties.Length > 1)
                {
                    if (bool.TryParse(properties[1], out bool boolArg))
                    {
                        cmdBool.Invoke(boolArg);
                        CommandCorrectAnswer();
                    }
                    else ShowFeedback($"Invalid argument for '{inputCommand}': expected true/false.");
                }
                else ShowFeedback($"Command '{inputCommand}' requires an argument.");
            }
            return;
        }

        ShowFeedback($"Unknown command: {inputCommand}");
    }

    public void CommandCorrectAnswer()
    {
        ShowFeedback("Command Done");
    }

    private void ShowFeedback(string message)
    {
        if (clearFeedbackCoroutine != null)
            StopCoroutine(clearFeedbackCoroutine);

        feedbackMessage = message;
        clearFeedbackCoroutine = StartCoroutine(ClearFeedbackMessageAfterDelay());
    }

    private IEnumerator ClearFeedbackMessageAfterDelay()
    {
        yield return new WaitForSeconds(2f);
        feedbackMessage = "";
        clearFeedbackCoroutine = null;
    }
}