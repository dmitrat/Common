using MessagePack;
using MessagePack.Formatters;
using OutWit.Common.Enums;

namespace OutWit.Common.MessagePack.Formatters
{
    /// <summary>
    /// The formatter of a type that inherits a StringEnum through another class, as <c>Shade : Colour</c> does where
    /// <c>Colour : StringEnum&lt;Colour&gt;</c>. Written as a plain string, and read among the values of the enumeration.
    /// </summary>
    /// <typeparam name="T">The type itself.</typeparam>
    /// <typeparam name="TEnum">The enumeration it belongs to.</typeparam>
    public class StringEnumFormatterDerived<T, TEnum> : IMessagePackFormatter<T>
        where T : StringEnum<TEnum>
        where TEnum : StringEnum<TEnum>
    {
        #region IMessagePackFormatter

        /// <inheritdoc />
        public void Serialize(ref MessagePackWriter writer, T value, MessagePackSerializerOptions options)
        {
            if (value is null)
            {
                writer.WriteNil();
                return;
            }

            writer.Write(value.Value);
        }

        /// <inheritdoc />
        /// <exception cref="MessagePackSerializationException">The enumeration has the value, and it is not of this type.</exception>
        public T Deserialize(ref MessagePackReader reader, MessagePackSerializerOptions options)
        {
            var text = reader.ReadString();
            if (text == null)
                return null!;

            return StringEnum<TEnum>.Parse(text) as T
                   ?? throw new MessagePackSerializationException($"Value '{text}' of {typeof(TEnum).Name} is not a {typeof(T).Name}.");
        }

        #endregion
    }
}
