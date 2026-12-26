using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MemoryPack;
using OutWit.Common.Abstract;
using OutWit.Common.Aspects;
using OutWit.Common.Values;

namespace OutWit.Common.MemoryPack.Values
{
    [MemoryPackable]
    public partial class MemoryPackValueInSet<TValue> : ModelBase
        where TValue : struct, IComparable<TValue>
    {

        #region Constructors

        private MemoryPackValueInSet()
        {
        }

        public MemoryPackValueInSet(TValue value, params TValue[] valuesSet) : 
            this(value, valuesSet.ToList().AsReadOnly())
        {

        }

        [MemoryPackConstructor]
        public MemoryPackValueInSet(TValue value, IReadOnlyList<TValue> valuesSet)
        {
            Value = value;
            ValuesSet = valuesSet;
        }

        #endregion

        #region Functions

        public bool Reset(TValue value)
        {
            if (!ValuesSet.Contains(value))
                return false;

            Value = value;

            return true;
        }

        public override string ToString()
        {
            return $"{Value} [{string.Join(",", ValuesSet)}]";
        }

        #endregion

        #region Model Base

        public override bool Is(ModelBase modelBase, double tolerance = DEFAULT_TOLERANCE)
        {
            if (!(modelBase is MemoryPackValueInSet<TValue> valueInSet))
                return false;

            if (!IsSame(Value, valueInSet.Value, tolerance))
                return false;

            if (valueInSet.ValuesSet.Count != ValuesSet.Count)
                return false;

            for (int i = 0; i < ValuesSet.Count; i++)
            {
                if (!IsSame(ValuesSet[i], valueInSet[i], tolerance))
                    return false;
            }

            return true;
        }

        private static bool IsSame(TValue first, TValue second, double tolerance)
        {
            return first.CompareTo(second) == 0 || first.Check(second, tolerance);
        }

        public override ModelBase Clone()
        {
            return new MemoryPackValueInSet<TValue>(Value, ValuesSet.ToList().AsReadOnly());
        }

        #endregion

        #region Properties

        [MemoryPackIgnore]
        public TValue this[int index] => ValuesSet[index];

        [MemoryPackIgnore]
        public int Count => ValuesSet.Count;

        [Notify]
        public TValue Value { get; set; }

        [Notify]
        public IReadOnlyList<TValue> ValuesSet { get;  }

        #endregion
    }
}
