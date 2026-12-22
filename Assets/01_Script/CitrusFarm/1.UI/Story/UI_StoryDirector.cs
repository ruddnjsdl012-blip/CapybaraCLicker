using System.Collections.Generic;
using CitrusFarm.Domain;
using UnityEngine;

namespace CitrusFarm
{
    // 새 장이 시작되면 이야기를 보여 주고, 마지막 장이면 엔딩까지 이어 주는 클래스.
    public class UI_StoryDirector : MonoBehaviour
    {
        [SerializeField] private StoryTableSO _storyTable;
        [SerializeField] private UI_StoryPopup _storyPopup;
        [SerializeField] private UI_EndingPopup _endingPopup;

        // 한꺼번에 두 장이 열렸을 때 차례를 기다리는 이야기.
        private readonly Queue<Chapter> _waiting = new Queue<Chapter>();
        private bool _isShowing;

        private void Awake()
        {
            // 첫 장도 놓치지 않게 다른 Start보다 먼저 듣는다.
            StoryManager.Instance.OnChapterStarted += HandleChapterStarted;
            _storyPopup.OnClosed += HandleStoryClosed;
        }

        private void OnDestroy()
        {
            // 매니저가 먼저 사라졌으면 해제할 것이 없다.
            if (StoryManager.Instance != null)
            {
                StoryManager.Instance.OnChapterStarted -= HandleChapterStarted;
            }
        }

        private void HandleChapterStarted(Chapter chapter)
        {
            // 두 번째 농장부터는 엔딩만 다시 보여 준다.
            if (chapter != Chapter.Kingdom && StatisticsManager.Instance.RebirthCount > 0)
            {
                return;
            }

            // 앞의 이야기를 읽고 있으면 끝날 때까지 기다린다.
            _waiting.Enqueue(chapter);
            if (!_isShowing)
            {
                ShowNext();
            }
        }

        private void ShowNext()
        {
            // 장에 어울리는 소리와 함께 이야기를 연다.
            _isShowing = true;
            Chapter chapter = _waiting.Dequeue();
            _storyPopup.Show(_storyTable.Find(chapter));
            if (chapter == Chapter.ColdWave)
            {
                AudioManager.Instance.Play(SoundId.ColdStart);
            }
            else if (chapter == Chapter.Kingdom)
            {
                AudioManager.Instance.Play(SoundId.Kingdom);
            }
        }

        private void HandleStoryClosed()
        {
            // 기다리는 이야기가 있으면 이어서 보여 준다.
            _isShowing = false;
            if (_waiting.Count > 0)
            {
                ShowNext();
                return;
            }

            // 마지막 이야기를 다 봤으면 기록을 보여 준다.
            if (StoryManager.Instance.Current == Chapter.Kingdom)
            {
                _endingPopup.Open();
            }
        }
    }
}
