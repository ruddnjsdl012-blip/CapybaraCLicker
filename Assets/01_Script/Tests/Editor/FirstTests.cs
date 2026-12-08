using NUnit.Framework;

// 테스트의 모양을 익히는 가장 작은 테스트.
public class FirstTests
{
    [Test]
    public void 덧셈_1_더하기_1은_2다()
    {
        // 준비: 더할 두 수를 정한다.
        int a = 1;
        int b = 1;

        // 실행: 두 수를 더한다.
        int result = a + b;

        // 확인: 결과가 기대값과 같은지 본다.
        Assert.That(result, Is.EqualTo(2));
    }
}
