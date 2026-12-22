using System;
using CitrusFarm.Domain;
using UnityEngine;

namespace CitrusFarm
{
    // 이야기 한 장의 그림과 글.
    [Serializable]
    public class StoryPage
    {
        [SerializeField] private Chapter _chapter;
        [SerializeField] private string _title;
        [SerializeField, TextArea] private string[] _lines;
        [SerializeField] private string _hint;
        [SerializeField] private Sprite _illustration;

        public Chapter Chapter => _chapter;

        public string Title => _title;

        public string[] Lines => _lines;

        public string Hint => _hint;

        public Sprite Illustration => _illustration;
    }
}
