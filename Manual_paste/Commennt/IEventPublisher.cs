// IEventPublisher.cs
using System;

namespace Manual_paste
{
    internal interface IEventPublisher
    {
        event Action<int, string> DataToSend;
    }
}