using System.Collections;
using System.Collections.Generic;
using System.Linq;
using MemoryPack;
using OutWit.Common.Abstract;
using OutWit.Common.Values;

namespace OutWit.Common.MemoryPack.Collections
{
    [MemoryPackable]
    public partial class MemoryPackSet<TValue> : ModelBase, IReadOnlyCollection<TValue>
    {
        #region Fields

        private readonly List<TValue> m_inner;

        #endregion

        #region Constructors

        protected MemoryPackSet()
        {
            m_inner = new List<TValue>();
        }

        public MemoryPackSet(params TValue[] values)
        {
            m_inner = new List<TValue>(values);
        }

        [MemoryPackConstructor]
        public MemoryPackSet(IEnumerable<TValue> inner)
        {
            m_inner = new List<TValue>(inner);
        }

        #endregion

        #region Functions

        protected void Append(IEnumerable<TValue> values)
        {
            m_inner.AddRange(values);
        }

        public override string ToString()
        {
            if (Inner == null || Count == 0)
                return "Empty";

            return Inner.ToString();
        }

        public TValue[] ToArray()
        {
            return Inner.ToArray();
        }

        #endregion

        #region IEnumerable

        public IEnumerator<TValue> GetEnumerator()
        {
            return Inner.GetEnumerator();
        }

        IEnumerator IEnumerable.GetEnumerator()
        {
            return GetEnumerator();
        }

        #endregion

        #region Model Base

        public override bool Is(ModelBase modelBase, double tolerance = DEFAULT_TOLERANCE)
        {
            if (!(modelBase is MemoryPackSet<TValue> collection))
                return false;

            if (Inner.Count != collection.Inner.Count)
                return false;

            return Inner.Zip(collection.Inner, (first, second) => IsSame(first, second, tolerance)).All(same => same);
        }

        private static bool IsSame(TValue first, TValue second, double tolerance)
        {
            return Equals(first, second) || first.Check(second, tolerance);
        }

        public override ModelBase Clone()
        {
            return new MemoryPackSet<TValue>(Inner);
        }

        #endregion

        #region Properties
 
        public IReadOnlyCollection<TValue> Inner => m_inner;

        [MemoryPackIgnore]
        public TValue this[int index] => m_inner[index];

        [MemoryPackIgnore]
        public int Count => Inner.Count;

        #endregion

    }
}
