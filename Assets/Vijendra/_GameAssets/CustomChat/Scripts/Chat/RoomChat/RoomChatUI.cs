using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Text.RegularExpressions;
using System.Collections.Generic;
using System;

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
                GameObject go = null;

                if (Regex.IsMatch(chatMsg.message, "<sprite=.*?>"))
                {
                    go = Instantiate(otherEmojiMsgPrefab, msgContainer);
                }
                else
                {
                    go = Instantiate(otherMsgPrefab, msgContainer);
                }

                go.transform.GetChild(0).GetChild(0).GetComponent<TextMeshProUGUI>().text = chatMsg.message;
                go.transform.GetChild(1).GetComponent<TextMeshProUGUI>().text = "@" + chatMsg.senderName;

                IndicateChat();
                ScrollToBottom();
            }
            else
            {
                //int index = GameManager.Instance.playfabManager.actorToUIIndex[chatMsg.actorNumber];
                //ChatMessagePopup chatMessagePopup = chatMessagePopups[index];
                //chatMessagePopup.gameObject.SetActive(true);
                //chatMessagePopup.SetText(chatMsg.message);   
                

                //🔹 With this(SAFE VERSION):
                var mapping = GameManager.Instance.playfabManager.actorToUIIndex;

                if (!mapping.ContainsKey(chatMsg.actorNumber))
                {
                    Debug.LogWarning("Actor mapping missing for: " + chatMsg.actorNumber);

                    // 🔥 Rebuild mapping (IMPORTANT)
                    GameManager.Instance.playfabManager.SetupPlayerMapping();
                }

                if (mapping.ContainsKey(chatMsg.actorNumber))
                {
                    int index = mapping[chatMsg.actorNumber];

                    if (index >= 0 && index < chatMessagePopups.Count)
                    {
                        ChatMessagePopup chatMessagePopup = chatMessagePopups[index];
                        chatMessagePopup.gameObject.SetActive(true);
                        chatMessagePopup.SetText(chatMsg.message);
                    }
                    else
                    {
                        Debug.LogError("Invalid UI index: " + index);
                    }
                }
            }
        }

        private void IndicateChat()
        {
           // msgIndicator.SetActive(true);
        }

        private void ScrollToBottom()
        {
            Canvas.ForceUpdateCanvases();
            chatScroll.verticalNormalizedPosition = 0f;
        }     
    }
}