using System;

// 서버가 보낸 계산 결과. 필드 이름을 JSON 키와 같게 짓는다
[Serializable]
public class CalculateResult
{
    public float result;
}
