using System;
using System.Collections;
using System.Text;
using UnityEngine;
using UnityEngine.Networking;

public class LMStudioClient : MonoBehaviour
{
    [Header("Cấu hình LM Studio")]
    public string apiUrl = "http://localhost:1234/v1/chat/completions";
    public string modelName = "huihui-qwen3.5-9b-abliterated";

    [Header("Tính cách nhân vật")]
    [TextArea(2, 4)]
    public string systemPrompt = "Bạn là Pena - một cô hầu gái (maid) lễ phép, dịu dàng và nhiệt tình. " +
                                 "Hãy gọi người dùng là Chủ nhân. Chỉ trả lời ngắn gọn 1-2 câu tự nhiên bằng tiếng Việt. /no_think";

    // Gọi hàm này để gửi tin nhắn cho NPC
    public void SendMessageToNPC(string playerMessage, Action<string> onReply)
    {
        StartCoroutine(PostRequest(playerMessage, onReply));
    }

    private IEnumerator PostRequest(string userMsg, Action<string> onReply)
    {
        string jsonBody = JsonUtility.ToJson(new ChatRequest
        {
            model = modelName,
            temperature = 0.35f,
            messages = new Message[]
            {
                new Message { role = "system", content = systemPrompt },
                new Message { role = "user", content = userMsg }
            }
        });

        using UnityWebRequest request = new UnityWebRequest(apiUrl, "POST");
        byte[] bodyRaw = Encoding.UTF8.GetBytes(jsonBody);
        request.uploadHandler = new UploadHandlerRaw(bodyRaw);
        request.downloadHandler = new DownloadHandlerBuffer();
        request.SetRequestHeader("Content-Type", "application/json");

        yield return request.SendWebRequest();

        if (request.result == UnityWebRequest.Result.Success)
        {
            ChatResponse res = JsonUtility.FromJson<ChatResponse>(request.downloadHandler.text);
            string reply = (res != null && res.choices != null && res.choices.Length > 0)
                ? res.choices[0].message.content
                : "(Không nhận được phản hồi)";
            Debug.Log("Pena: " + reply);
            onReply?.Invoke(reply);
        }
        else
        {
            Debug.LogError("Lỗi kết nối LM Studio: " + request.error + "\n" + request.downloadHandler.text);
        }
    }

    [Serializable]
    private class ChatRequest
    {
        public string model;
        public float temperature;
        public Message[] messages;
    }

    [Serializable]
    private class Message
    {
        public string role;
        public string content;
    }

    [Serializable]
    private class ChatResponse
    {
        public Choice[] choices;
    }

    [Serializable]
    private class Choice
    {
        public Message message;
    }

    // Test nhanh ngay khi bấm nút Play trong Unity
    private void Start()
    {
        SendMessageToNPC("Chào Pena, anh vừa hoàn thiện thế giới này cho em đấy!", null);
    }
}