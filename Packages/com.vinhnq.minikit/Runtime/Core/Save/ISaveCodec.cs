namespace MiniKit.Core
{
    /// <summary>
    /// Turns data into JSON text and back. Data classes need [Serializable], public fields and only what
    /// Unity's JsonUtility understands: numbers, strings, enums, arrays, List and nested classes. No dictionaries.
    /// </summary>
    public interface ISaveCodec
    {
        string Encode<T>(T value) where T : class;

        /// <summary>May throw, or return null, when the text is not valid.</summary>
        T Decode<T>(string text) where T : class;
    }
}
