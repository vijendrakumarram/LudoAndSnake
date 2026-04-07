using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Text.RegularExpressions;
using System.Collections.Generic;

namespace Edverse
{
    public class RoomChatUI : MonoBehaviour
    {
        public static RoomChatUI instance = null;

        [Header("Message UI")]
        public Transform msgContainer;
        public GameObject myMsgPrefab;
        public GameObject myEmojiMsgPrefab;
        public GameObject otherMsgPrefab;
        public GameObject otherEmojiMsgPrefab;

        [Header("Input")]
        public Button SendMsgButton;
        public TMP_InputField inputField;

        [Header("Chat Toggle")]
        public ScrollRect chatScroll;

        public List<ChatMessagePopup> chatMessagePopups;
        
        private void Awake()
        {
            // Singleton
            if (instance == null)
            {
                instance = this;
            }
            else if (instance != this)
            {
                Destroy(gameObject);
            }
        }

        private void OnEnable()
        {
            inputField.Select();
            inputField.ActivateInputField();
        }

        private void Start()
        {
            // Clean unwanted tags
            inputField.onValueChanged.AddListener((text) =>
            {
                string cleaned = Regex.Replace(text, "<size=\\d+></size>", "");

                if (cleaned != text)
                {
                    inputField.text = cleaned;
                    inputField.caretPosition = cleaned.Length;
                }
            });

            SendMsgButton.onClick.AddListener(SendMessage);
        }

        private void SendMessage()
        {
            if (string.IsNullOrWhiteSpace(inputField.text)) return;

            ChatManager.Instance.SendChatMessage(inputField.text);

            inputField.text = "";
        }        
        
        public void SendMessage(string message)
        {
            if (string.IsNullOrWhiteSpace(message)) return;
            inputField.text = "";
            ChatManager.Instance.SendChatMessage(message);
        }

        // My Message
        public void MakeMyMsg(ChatMessage chatMsg)
        {
            GameObject go = null;

            if (Regex.IsMatch(chatMsg.message, "<sprite=.*?>"))
            {
                go = Instantiate(myEmojiMsgPrefab, msgContainer);
            }
            else
            {
                go = Instantiate(myMsgPrefab, msgContainer);
            }

            go.transform.GetChild(0).GetChild(0).GetComponent<TextMeshProUGUI>().text = chatMsg.message;
            go.transform.GetChild(1).GetComponent<TextMeshProUGUI>().text = "@you";

            ScrollToBottom();
        }

        // Other Message
        public void MakeOtherMsg(ChatMessage chatMsg)
        {
            if (msgContainer.gameObject.activeInHierarchy)
            {
                CreateChatMessage(chatMsg);
                ScrollToBottom();
                return;
            }

            int index = GetUIIndex(chatMsg.actorNumber);
            if (index == -1) return;

            if (index >= 0 && index < chatMessagePopups.Count)
            {
                ShowPopup(chatMsg, index);
                CreateChatMessage(chatMsg); // still store in chat
            }
            else
            {
                Debug.LogError("Invalid UI index: " + index);
            }
        }

        private void CreateChatMessage(ChatMessage chatMsg)
        {
            GameObject prefab = Regex.IsMatch(chatMsg.message, "<sprite=.*?>")
                ? otherEmojiMsgPrefab
                : otherMsgPrefab;

            GameObject go = Instantiate(prefab, msgContainer);

            go.transform.GetChild(0).GetChild(0)
                .GetComponent<TextMeshProUGUI>().text = chatMsg.message;

            go.transform.GetChild(1)
                .GetComponent<TextMeshProUGUI>().text = "@" + chatMsg.senderName;
        }

        private int GetUIIndex(int actorNumber)
        {
            var manager = GameManager.Instance.playfabManager;
            var mapping = manager.actorToUIIndex;

            if (!mapping.TryGetValue(actorNumber, out int index))
            {
                Debug.LogWarning("Actor not found → Rebuilding mapping");

                manager.SetupPlayerMapping();

                mapping = manager.actorToUIIndex;

                if (!mapping.TryGetValue(actorNumber, out index))
                {
                    Debug.LogError("Still not found after remapping: " + actorNumber);
                    return -1;
                }
            }

            return index;
        }

        private void ShowPopup(ChatMessage chatMsg, int index)
        {
            ChatMessagePopup popup = chatMessagePopups[index];
            popup.gameObject.SetActive(true);
            popup.SetText(chatMsg.message);
        }

        private void ScrollToBottom()
        {
            Canvas.ForceUpdateCanvases();
            chatScroll.verticalNormalizedPosition = 0f;
        }     
    }
}