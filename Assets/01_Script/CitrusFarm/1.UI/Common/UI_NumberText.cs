using CitrusFarm.Domain;
using TMPro;
using UnityEngine;

namespace CitrusFarm
{
    // 자주 바뀌는 숫자를 문자열을 만들지 않고 적는 클래스. 보이는 글자가 그대로면 다시 그리지 않는다.
    [RequireComponent(typeof(TMP_Text))]
    public class UI_NumberText : MonoBehaviour
    {
        [SerializeField] private string _prefix = string.Empty;
        [SerializeField] private string _suffix = string.Empty;
        [SerializeField] private bool _showFraction;

        private TMP_Text _text;
        private char[] _buffer;
        private char[] _shownBuffer;
        private int _shownLength = -1;

        public void Show(double value)
        {
            // 꺼진 오브젝트에서도 쓸 수 있게 처음 쓸 때 준비한다.
            if (_text == null)
            {
                _text = GetComponent<TMP_Text>();
                _buffer = new char[NumberFormatter.BufferSize + _prefix.Length + _suffix.Length];
                _shownBuffer = new char[_buffer.Length];
                _prefix.CopyTo(0, _buffer, 0, _prefix.Length);
            }

            // 앞글자 뒤에 숫자를, 그 뒤에 뒷글자를 적는다.
            int length = NumberFormatter.Write(value, _buffer, _showFraction, _prefix.Length);
            _suffix.CopyTo(0, _buffer, length, _suffix.Length);
            length += _suffix.Length;
            if (IsSameAsShown(length))
            {
                return;
            }

            // 바뀌었을 때만 화면을 고치고 기억한다.
            System.Array.Copy(_buffer, _shownBuffer, length);
            _shownLength = length;
            _text.SetCharArray(_buffer, 0, length);
        }

        private bool IsSameAsShown(int length)
        {
            // 길이가 다르면 비교할 것도 없다.
            if (length != _shownLength)
            {
                return false;
            }

            // 자주 바뀌는 뒤쪽부터 비교한다.
            for (int i = length - 1; i >= 0; i--)
            {
                if (_buffer[i] != _shownBuffer[i])
                {
                    return false;
                }
            }

            return true;
        }
    }
}
