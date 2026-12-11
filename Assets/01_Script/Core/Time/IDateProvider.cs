using System;

// 오늘 날짜를 읽는 약속.
public interface IDateProvider
{
    DateTime Today { get; }
}
