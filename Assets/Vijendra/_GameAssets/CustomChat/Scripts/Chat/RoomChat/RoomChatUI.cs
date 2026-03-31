using UnityEditor;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Text.RegularExpressions;

namespace Edverse
{
    [ExecuteInEditMode]
    public class RoomChatUI : MonoBehaviour
    {
        public static RoomChatUI instance = null;

        [Header("Message UI")]
        public Transform msgContainer;
        public GameObject myMsgPrefab;
        public GameObject otherMsgPrefab;

        [Header("Input")]
        public Button SendMsgButton;
        public TMP_InputField inputField;

        [Header("Chat Toggle")]
        public Button chatCloseButton;
        public Button chatOpenButton;
        public GameObject msgIndicator;
        public ScrollRect chatScroll;

        [Header("Emoji")]
        public Sprite[] emojiSprits;
        public GameObject emojicontainer;
        public GameObject buttonPrefab;
        public GameObject emojiMainConatier;
        public GameObject emojiBnt;
        public GameObject hideBtn;

        [Header("Panel")]
        public CanvasGroup panel;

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

#if UNITY_EDITOR
            emojiSprits = Resources.LoadAll<Sprite>("1__lVsnEjZp8qUtbVcePntwA");
            EditorUtility.SetDirty(this);
            AssetDatabase.SaveAssets();
#endif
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

            LoadEmoji();

            SendMsgButton.onClick.AddListener(SendMessage);

            // ✅ Proper button bindings
            chatOpenButton.onClick.AddListener(OpenChat);
            chatCloseButton.onClick.AddListener(CloseChat);

            // Initial state
            TogglePanel(false);
            chatCloseButton.gameObject.SetActive(false);
            chatOpenButton.gameObject.SetActive(true);
        }

        private void SendMessage()
        {
            if (string.IsNullOrWhiteSpace(inputField.text)) return;

            ChatManager.Instance.SendChatMessage(inputField.text);

            inputField.text = "";
            HideEmojoPanel();
        }

        public void HideEmojoPanel()
        {
            emojiMainConatier.SetActive(false);
            emojiBnt.SetActive(true);
            hideBtn.SetActive(false);
        }

        void LoadEmoji()
        {
            for (int i = 0; i < emojiSprits.Length; i++)
            {
                GameObject button = Instantiate(buttonPrefab, emojicontainer.transform);

                Image image = button.GetComponent<Image>();
                image.sprite = emojiSprits[i];
                image.preserveAspect = true;

                button.GetComponent<EmojiUIItem>().spriteindex = i;
            }
        }

        private void OpenChat()
        {
            msgIndicator.SetActive(false);
            TogglePanel(true);

            // Toggle buttons
            chatOpenButton.gameObject.SetActive(false);
            chatCloseButton.gameObject.SetActive(true);

            inputField.Select();
            inputField.ActivateInputField();
        }

        private void CloseChat()
        {
            msgIndicator.SetActive(false);
            TogglePanel(false);

            // Toggle buttons
            chatOpenButton.gameObject.SetActive(true);
            chatCloseButton.gameObject.SetActive(false);
        }

        // My Message
        public void MakeMyMsg(ChatMessage chatMsg)
        {
            var go = Instantiate(myMsgPrefab, msgContainer);
            go.transform.GetChild(0).GetComponent<TMP_InputField>().text = chatMsg.message;
            go.transform.GetChild(1).GetComponent<TextMeshProUGUI>().text = "@you";

            ScrollToBottom();
        }

        // Other Message
        public void MakeOtherMsg(string msg, string nameOfPl)
        {
            var go = Instantiate(otherMsgPrefab, msgContainer);

            go.transform.GetChild(0).GetComponent<TMP_InputField>().text = msg;
            go.transform.GetChild(1).GetComponent<TextMeshProUGUI>().text = "@" + nameOfPl;

            IndicateChat();
            ScrollToBottom();
        }

        private void IndicateChat()
        {
            msgIndicator.SetActive(true);
        }

        private void ScrollToBottom()
        {
            Canvas.ForceUpdateCanvases();
            chatScroll.verticalNormalizedPosition = 0f;
        }

        // ✅ Panel Control
        public void TogglePanel(bool show)
        {
            panel.alpha = show ? 1f : 0f;
            panel.interactable = show;
            panel.blocksRaycasts = show;
        }
    }
}