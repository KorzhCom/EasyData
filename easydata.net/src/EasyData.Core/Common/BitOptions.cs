using System;
using System.Collections.Generic;
using System.Text;

namespace EasyData
{
    /// <summary>
    /// A set of bit flags used as options, for example the read/write options in <see cref="MetaDataReadWriteOptions"/>.
    /// </summary>
    public class BitOptions 
    {
        private ulong _signature = 0;

        /// <summary>Initializes a new instance of the <see cref="BitOptions"/> class with no flags set.</summary>
        public BitOptions() { }

        internal BitOptions(ulong signature)
        {
            _signature = signature;
        }

        /// <summary>Converts the options to their numeric value.</summary>
        public static explicit operator ulong(BitOptions op) => op._signature;

        /// <summary>Converts a numeric value to options.</summary>
        public static implicit operator BitOptions(ulong signature) => new BitOptions(signature);

        /// <summary>Returns the inverted options.</summary>
        public static BitOptions operator ~(BitOptions op) => ~op._signature;

        /// <summary>Combines two sets of options.</summary>
        public static BitOptions operator |(BitOptions lhs, BitOptions rhs) => lhs._signature | rhs._signature;

        /// <summary>Returns the flags set in both options.</summary>
        public static BitOptions operator &(BitOptions lhs, BitOptions rhs) => lhs._signature & rhs._signature;

        /// <summary>Adds the flags of the specified options to this object.</summary>
        /// <param name="op">The flags to add.</param>
        /// <returns>This object.</returns>
        public BitOptions With(BitOptions op)
        {
            _signature |= op._signature;
            return this;
        }

        /// <summary>Removes the flags of the specified options from this object.</summary>
        /// <param name="op">The flags to remove.</param>
        /// <returns>This object.</returns>
        public BitOptions Without(BitOptions op)
        {
            _signature &= ~op._signature;
            return this;
        }

        /// <summary>Checks whether any of the specified flags is set.</summary>
        /// <param name="op">The flags to check.</param>
        /// <returns><c>true</c> if at least one of the flags is set; otherwise, <c>false</c>.</returns>
        public bool Contains(BitOptions op)
        {
            return (ulong)(this & op) > 0;
        }
    }
}
