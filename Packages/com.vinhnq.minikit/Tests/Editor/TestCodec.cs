namespace MiniKit.Core.Tests
{
    /// <summary>JsonUtility inside Unity, System.Text.Json under dotnet, so the same tests cover both.</summary>
    public sealed class TestCodec : ISaveCodec
    {
#if UNITY_5_3_OR_NEWER
        public string Encode<T>(T value) where T : class => UnityEngine.JsonUtility.ToJson(value);

        public T Decode<T>(string text) where T : class => UnityEngine.JsonUtility.FromJson<T>(text);
#else
        private static readonly System.Text.Json.JsonSerializerOptions Options =
            new System.Text.Json.JsonSerializerOptions { IncludeFields = true };

        public string Encode<T>(T value) where T : class => System.Text.Json.JsonSerializer.Serialize(value, Options);

        public T Decode<T>(string text) where T : class => System.Text.Json.JsonSerializer.Deserialize<T>(text, Options);
#endif
    }
}
