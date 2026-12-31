using MiniKit.Core;
using UnityEngine;

namespace MiniKit.Unity
{
    public sealed class UnityJsonCodec : ISaveCodec
    {
        public string Encode<T>(T value) where T : class => JsonUtility.ToJson(value);

        public T Decode<T>(string text) where T : class => JsonUtility.FromJson<T>(text);
    }
}
