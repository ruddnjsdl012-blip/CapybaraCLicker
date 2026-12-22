using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace CitrusFarm
{
    // 이야기 한 장을 그림과 함께 한 줄씩 들려주는 팝업.
    public class UI_StoryPopup : UI_Popup
    {
        private const float CharactersPerSecond = 28f;

        [Header("이야기")]
        [SerializeField] private Image _illustration;
        [SerializeField] private TMP_Text _titleText;
        [SerializeField] private TMP_Text _lineText;
        [SerializeField] private Button _nextButton;
        [SerializeField] private TMP_Text _nextText;

        private StoryPage _page;
        private int _lineIndex;
        private float _visibleCharacters;

        // 이야기는 끝까지 넘기거나 건너뛰기로만 닫는다.
        protected override bool CanCloseByUser => false;

        protected override void OnAwake()
        {
            // 화면 전체가 다음 버튼이다.
            _nextButton.onClick.AddListener(Next);
        }

        public void Show(StoryPage page)
        {
            // 첫 줄부터 시작한다.
            _page = page;
            _illustration.sprite = page.Illustration;
            _titleText.text = page.Title;
            ShowLine(0);
            Open();

            // 그림이 천천히 다가오는 느낌을 준다.
            _illustration.transform.DOKill();
            _illustration.transform.localScale = Vector3.one;
            _illustration.transform.DOScale(1.06f, 14f).SetEase(Ease.OutSine).SetUpdate(true);
        }

        protected override void OnUpdate()
        {
            // 한 글자씩 나타나게 한다.
            _visibleCharacters += CharactersPerSecond * Time.unscaledDeltaTime;
            _lineText.maxVisibleCharacters = (int)_visibleCharacters;
        }

        protected override void OnDestroyed()
        {
            // 남은 Tween을 끊는다.
            _illustration.transform.DOKill();
        }

        private void Next()
        {
            // 글자가 나오는 중이면 한 번에 다 보여 준다.
            if (_visibleCharacters < _page.Lines[_lineIndex].Length)
            {
                _visibleCharacters = _page.Lines[_lineIndex].Length;
                return;
            }

            // 남은 줄이 있으면 넘기고 없으면 닫는다.
            if (_lineIndex + 1 < _page.Lines.Length)
            {
                ShowLine(_lineIndex + 1);
            }
            else
            {
                Close();
            }
        }

        private void ShowLine(int index)
        {
            // 새 줄을 처음부터 적는다.
            _lineIndex = index;
            _visibleCharacters = 0f;
            _lineText.text = _page.Lines[index];
            _lineText.maxVisibleCharacters = 0;
            _nextText.text = index + 1 < _page.Lines.Length ? "눌러서 계속" : "농장으로 돌아가기";
        }
    }
}
