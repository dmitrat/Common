using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace OutWit.Common.MVVM.Collections
{
    /// <summary>
    /// Takes two values for the same only when they are one object, whatever their own idea of equality.
    /// </summary>
    /// <typeparam name="TValue">The type of the values.</typeparam>
    internal sealed class EqualityComparerReference<TValue> : IEqualityComparer<TValue>
        where TValue : class
    {
        #region Static

        public static readonly EqualityComparerReference<TValue> Instance = new EqualityComparerReference<TValue>();

        #endregion

        #region IEqualityComparer

        public bool Equals(TValue? x, TValue? y)
        {
            return ReferenceEquals(x, y);
        }

        public int GetHashCode(TValue obj)
        {
            return RuntimeHelpers.GetHashCode(obj);
        }

        #endregion
    }
}
