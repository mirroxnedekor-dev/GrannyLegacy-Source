// ============================================================================
// Restored from IL2CPP & fixed by mirroxnedekor (TikTok: @mirroxnedekor)
// Telegram: https://t.me/Kahium
// Ready to compile & build in Unity 2022.3 LTS
// ============================================================================

using System;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class ChatController : MonoBehaviour
{
    public TMP_InputField ChatInputField;
    public TMP_Text ChatDisplayOutput;
    public Scrollbar ChatScrollbar;

    private void AddToChatOutput(string newText)
    {
        ChatInputField.text = string.Empty;

        DateTime timeNow = DateTime.Now;
        string formattedInput = "[<#FFFF80>" + timeNow.Hour.ToString("d2") + ":" + timeNow.Minute.ToString("d2") + ":" + timeNow.Second.ToString("d2") + "</color>]" + newText;

        if (ChatDisplayOutput != null)
        {
            if (ChatDisplayOutput.text == string.Empty)
            {
                ChatDisplayOutput.text = formattedInput;
            }
            else
            {
                ChatDisplayOutput.text = ChatDisplayOutput.text + "\n" + formattedInput;
            }
        }

        ChatInputField.ActivateInputField();
        ChatScrollbar.value = 0f;
    }

    private void OnDisable()
    {
        ChatInputField.onSubmit.RemoveListener(AddToChatOutput);
    }

    private void OnEnable()
    {
        ChatInputField.onSubmit.AddListener(AddToChatOutput);
    }
}