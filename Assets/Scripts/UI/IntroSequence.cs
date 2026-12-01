using System.Collections;
using UnityEngine;
using UnityEngine.UI;

namespace Raranes
{
    /// <summary>Introduccion narrativa con dialogo, avance y omision.</summary>
    public class IntroSequence : MonoBehaviour
    {
        [System.Serializable]
        public class Line
        {
            public string speaker;
            [TextArea] public string text;
            public Sprite portrait;
        }

        public Line[] lines;
        public Text speakerText;
        public Text dialogueText;
        public Image portraitImage;
        public Button nextButton;
        public Button skipButton;
        public float typeSpeed = 40f;

        int _index;
        bool _typing;
        Coroutine _typeRoutine;
        string _fullText;

        void Start()
        {
            if (nextButton != null) nextButton.onClick.AddListener(Advance);
            if (skipButton != null) skipButton.onClick.AddListener(Skip);

            if (lines == null || lines.Length == 0) { Skip(); return; }
            ShowLine(0);
        }

        void Update()
        {
            if (Input.GetKeyDown(KeyCode.Space) || Input.GetKeyDown(KeyCode.Return) || Input.GetKeyDown(KeyCode.KeypadEnter))
                Advance();
        }

        void ShowLine(int i)
        {
            _index = i;
            if (i >= lines.Length) { Skip(); return; }

            Line line = lines[i];
            if (speakerText != null) speakerText.text = line.speaker;

            if (portraitImage != null)
            {
                portraitImage.enabled = line.portrait != null;
                portraitImage.sprite = line.portrait;
            }

            _fullText = line.text;
            if (_typeRoutine != null) StopCoroutine(_typeRoutine);
            _typeRoutine = StartCoroutine(TypeRoutine());
        }

        IEnumerator TypeRoutine()
        {
            _typing = true;
            if (dialogueText != null) dialogueText.text = "";

            float t = 0f;
            int shown = 0;

            while (shown < _fullText.Length)
            {
                t += Time.unscaledDeltaTime * typeSpeed;
                int target = Mathf.Min(_fullText.Length, Mathf.FloorToInt(t));
                if (target != shown)
                {
                    shown = target;
                    if (dialogueText != null) dialogueText.text = _fullText.Substring(0, shown);
                }
                yield return null;
            }

            if (dialogueText != null) dialogueText.text = _fullText;
            _typing = false;
            _typeRoutine = null;
        }

        void Advance()
        {
            AudioManager.Instance?.PlayClick();

            if (_typing)
            {
                if (_typeRoutine != null) StopCoroutine(_typeRoutine);
                _typeRoutine = null;
                _typing = false;
                if (dialogueText != null) dialogueText.text = _fullText;
                return;
            }

            if (_index + 1 >= lines.Length) { Skip(); return; }
            ShowLine(_index + 1);
        }

        void Skip()
        {
            AudioManager.Instance?.PlayClick();
            if (GameManager.Instance != null)
                GameManager.Instance.GoToInstructions();
            else
                UnityEngine.SceneManagement.SceneManager.LoadScene("Instructions");
        }
    }
}
