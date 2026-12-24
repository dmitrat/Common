using OutWit.Common.Enums;

namespace OutWit.Common.MessagePack.Tests.Utils
{
    /// <summary>
    /// An enumeration some of whose values are of a type of their own.
    /// </summary>
    public class PaintEnum : StringEnum<PaintEnum>
    {
        #region Constants

        public static readonly PaintEnum Plain = new("PLAIN");

        public static readonly PaintEnum Glossy = new PaintEnumGlossy("GLOSSY");

        #endregion

        #region Constructors

        protected PaintEnum(string value)
            : base(value)
        {
        }

        #endregion
    }
}
