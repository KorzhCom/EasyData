using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;

namespace EasyData
{
    /// <summary>
    /// Formats integer and boolean values with a sequence format, <c>S</c> followed by a list of names: <c>{0:SNo|Yes}</c>
    /// maps 0 and 1 to names, <c>{0:SLow=1|High=5}</c> maps the given values.
    /// </summary>
    public class SequenceFormatter : IFormatProvider, ICustomFormatter
    {

        private readonly CultureInfo _culture;
        private readonly string _format;

        private readonly Dictionary<long, string> _values;

        /// <summary>Initializes a new instance of the <see cref="SequenceFormatter"/> class with the invariant culture.</summary>
        /// <param name="format">The sequence format, starting with <c>S</c>.</param>
        public SequenceFormatter(string format) : this(format, CultureInfo.InvariantCulture)
        {            
        }

        /// <summary>Initializes a new instance of the <see cref="SequenceFormatter"/> class.</summary>
        /// <param name="format">The sequence format, starting with <c>S</c>.</param>
        /// <param name="culture">The culture used for values the sequence does not apply to.</param>
        /// <exception cref="System.FormatException">The format does not start with <c>S</c>.</exception>
        public SequenceFormatter(string format, CultureInfo culture)
        {
            if (!format.StartsWith("S"))
                throw new FormatException(string.Format("The format of '{0}' is invalid.", format));

            _format = format;
            _culture = culture;
            _values = new Dictionary<long, string>();

            var keyValues = format.Substring(1)
                .Split('|')
                .Where(v => v != string.Empty)
                .Select(v => v.Split('='))
                .ToArray();

            if (keyValues.Length > 0) {
                var containsKey = keyValues.First().Length == 2;
                if (containsKey) {
                    foreach (var kv in keyValues) {
                        _values[long.Parse(kv[1])] = kv[0];
                    }
                }
                else {
                    for (long i = 0; i < keyValues.Length; i++) {
                        _values[i] = keyValues[i][0];
                    }
                }

            }
           
        }

        /// <summary>Returns this object for <see cref="System.ICustomFormatter"/>, otherwise <c>null</c>.</summary>
        /// <param name="formatType">The requested format type.</param>
        public object GetFormat(Type formatType)
        {
            if (formatType == typeof(ICustomFormatter))
                return this;
            else
                return null;
        }

        private static HashSet<Type> _appliedTypes = new HashSet<Type> 
        {
            typeof(bool),
            typeof(sbyte),
            typeof(byte),
            typeof(int),
            typeof(uint),
            typeof(long),
            typeof(ulong),
        };

        /// <summary>
        /// Formats the value: returns the name the sequence gives it, or the value itself if it has none.
        /// Other formats and non-integer values are formatted in the usual way.
        /// </summary>
        /// <param name="fmt">The format string.</param>
        /// <param name="arg">The value.</param>
        /// <param name="formatProvider">The format provider (not used).</param>
        /// <returns>The formatted value.</returns>
        public string Format(string fmt, object arg, IFormatProvider formatProvider)
        {
            if (arg != null) {
                // Provide default formatting if arg is not an Int64.
                if (!fmt.StartsWith("S") || fmt != _format || !_appliedTypes.Contains(arg.GetType())) {
                    try {
                        return HandleOtherFormats(fmt, arg);
                    }
                    catch (FormatException e) {
                        throw new FormatException(String.Format("The format of '{0}' is invalid.", fmt), e);
                    }
                }

                if (arg is bool boolVal) {
                    if (_values.TryGetValue((boolVal) ? 1 : 0, out var result))
                        return result;
                }
                else {
                    var longVal = (long)Convert.ChangeType(arg, typeof(long));
                    if (_values.TryGetValue(longVal, out var result))
                        return result;
                }

                return arg.ToString();
            }
            else 
                return "";
        }

        private string HandleOtherFormats(string format, object arg)
        {
            if (arg is IFormattable)
                return ((IFormattable)arg).ToString(format, _culture);
            else if (arg != null)
                return arg.ToString();
            else
                return String.Empty;
        }
    }
}
