using System;

// 기기 시계의 현지 날짜를 읽는다.
public sealed class DeviceDateProvider : IDateProvider
{
    public DateTime Today => DateTime.Today;
}
