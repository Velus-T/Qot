using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class ChatUIController : MonoBehaviour
{
    [Header("Tham chiếu nhân vật")]
    public LMStudioClient lmStudio;
    public MaidProceduralAnim maidAnim;

    [Header("Tham chiếu giao diện UI")]
    public InputField inputField;
    public Button sendButton;
    public Text replyText;

    private Coroutine talkRoutine;

    void Start()
    {
        if (sendButton != null)
            sendButton.onClick.AddListener(OnSendClicked);

        if (inputField != null)
            inputField.onSubmit.AddListener(_ => OnSendClicked());

        if (replyText != null)
            replyText.text = "Pena: Chào Chủ nhân ạ! Em có thể giúp gì cho Chủ nhân hôm nay?";
    }

    public void OnSendClicked()
    {
        if (inputField == null || lmStudio == null) return;

        string msg = inputField.text.Trim();
        if (string.IsNullOrEmpty(msg)) return;

        inputField.text = "";
        inputField.interactable = false;
        if (sendButton != null) sendButton.interactable = false;

        if (replyText != null)
            replyText.text = "Pena đang suy nghĩ...";

        lmStudio.SendMessageToNPC(msg, OnPenaReply);
    }

    private void OnPenaReply(string reply)
    {
        if (replyText != null)
            replyText.text = "Pena: " + reply;

        if (inputField != null)
        {
            inputField.interactable = true;
            inputField.ActivateInputField();
        }
        if (sendButton != null) sendButton.interactable = true;

        // Cho Pena mấp máy môi + gật đầu theo độ dài câu trả lời
        if (maidAnim != null)
        {
            if (talkRoutine != null) StopCoroutine(talkRoutine);
            float talkDuration = Mathf.Clamp(reply.Length * 0.06f, 1.5f, 6.0f);
            talkRoutine = StartCoroutine(TalkForSeconds(talkDuration));
        }
    }

    private IEnumerator TalkForSeconds(float seconds)
    {
        maidAnim.isTalking = true;
        yield return new WaitForSeconds(seconds);
        maidAnim.isTalking = false;
    }
}