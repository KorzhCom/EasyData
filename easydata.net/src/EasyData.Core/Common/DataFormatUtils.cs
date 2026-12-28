using System;
using System.Globalization;
using System.Text.RegularExpressions;

namespace EasyData
{
    /// <summary>Helper methods for display formats (format strings like <c>{0:d}</c>).</summary>
    public static class DataFormatUtils
    {
        private static Regex _formatRegex = new Regex("{0:(.*?)}", RegexOptions.Singleline);

        /// <summary>Extracts the format string from a display format: <c>d</c> from <c>{0:d}</c>.</summary>
        /// <param name="displayFormat">The display format.</param>
        /// <returns>The format string, or an empty string if the display format has none.</returns>
        public static string ExtractFormatString(string displayFormat)
        {
            if (_formatRegex.IsMatch(displayFormat))
                return _formatRegex.Match(displayFormat).Groups[1].Value;

            return "";
        }

        /// <summary>Checks that the display format has the <c>{0:...}</c> form.</summary>
        /// <param name="dataFormat">The display format to check. An empty value is allowed.</param>
        /// <exception cref="InvalidDataFormatException">The display format is not valid.</exception>
        public static void CheckFormat(string dataFormat)
        {
            if (!string.IsNullOrEmpty(dataFormat) && !_formatRegex.IsMatch(dataFormat))
                throw new InvalidDataFormatException("Invalid display format: " + dataFormat);
        }

        /// <summary>
        /// Returns a date/time format string for the display format. The standard formats <c>d</c>, <c>D</c>, <c>f</c> and <c>F</c>
        /// are expanded to the culture's patterns; without a display format, the culture's short pattern for the data type is used.
        /// </summary>
        /// <param name="dataType">The data type: date, time or date/time.</param>
        /// <param name="culture">The culture to take the patterns from.</param>
        /// <param name="displayFormat">The display format, can be empty.</param>
        /// <returns>The format string.</returns>
        public static string GetDateFormat(DataType dataType, CultureInfo culture, string displayFormat)
        {
            if (!string.IsNullOrEmpty(displayFormat)) {
                var dfmt = _formatRegex.Match(displayFormat).Groups[1].Value;
                if (dfmt == "d") {
                    return BuildShortDateTimeFormat(culture, DataType.Date);
                }
                else if (dfmt == "D") {
                    return BuildLongDateTimeFormat(culture, DataType.Date);
                }
                else if (dfmt == "f") {
                    return BuildShortDateTimeFormat(culture, DataType.DateTime);
                }
                else if (dfmt == "F") {
                    return BuildLongDateTimeFormat(culture, DataType.DateTime);
                }
                return dfmt;
            }

            return BuildShortDateTimeFormat(culture, dataType);
        }

        /// <summary>Formats a value for display using the display format, or the culture's defaults if no format is given.</summary>
        /// <param name="val">The value to format.</param>
        /// <param name="dataType">The data type of the value.</param>
        /// <param name="culture">The culture used for formatting.</param>
        /// <param name="displayFormat">The display format, can be empty.</param>
        /// <returns>The formatted value, or an empty string for <c>null</c>.</returns>
        public static string GetFormattedValue(object val, DataType dataType, CultureInfo culture, string displayFormat)
        {
            if (val == null) {
                return "";
            }

            if (val is DateTime dt) {
                if (!string.IsNullOrEmpty(displayFormat)) {
                    return string.Format(culture, displayFormat, val);
                }

                var format = BuildShortDateTimeFormat(culture, dataType);
                return dt.ToString(format, CultureInfo.InvariantCulture);
            }
            else if (val is DateTimeOffset dto) {
                if (!string.IsNullOrEmpty(displayFormat)) {
                    return string.Format(culture, displayFormat, val);
                }

                var format = BuildShortDateTimeFormat(culture, dataType);
                return dto.ToString(format, CultureInfo.InvariantCulture);
            }
            else if (val is TimeSpan ts) {
                if (!string.IsNullOrEmpty(displayFormat)) {
                    return string.Format(culture, displayFormat, val);
                }

                return ts.ToString("c", CultureInfo.InvariantCulture);
            }
#if NET6_0_OR_GREATER
            else if (val is DateOnly @do) {
                if (!string.IsNullOrEmpty(displayFormat)) {
                    return string.Format(culture, displayFormat, val);
                }

                return @do.ToString(culture.DateTimeFormat.ShortDatePattern, CultureInfo.InvariantCulture);
            }
            else if (val is TimeOnly to) {
                if (!string.IsNullOrEmpty(displayFormat)) {
                    return string.Format(culture, displayFormat, val);
                }

                return to.ToString(culture.DateTimeFormat.ShortTimePattern, CultureInfo.InvariantCulture);
            }
#endif
            else if (val is float || val is double || val is int || val is decimal) {
                if (!string.IsNullOrEmpty(displayFormat))
                    return string.Format(culture, displayFormat, val);

                return string.Format(culture, "{0}", val);
            }

            return val.ToString();
        }

        private static string BuildShortDateTimeFormat(CultureInfo culture, DataType type)
        {
            if (type == DataType.Date) {
                return culture.DateTimeFormat.ShortDatePattern;
            }
            else if (type == DataType.Time) {
                return culture.DateTimeFormat.ShortTimePattern;
            }

            return culture.DateTimeFormat.ShortDatePattern + " "
                    + culture.DateTimeFormat.ShortTimePattern;
        }

        private static string BuildLongDateTimeFormat(CultureInfo culture, DataType type)
        {
            if (type == DataType.Date) {
                return culture.DateTimeFormat.LongDatePattern;
            }
            else if (type == DataType.Time) {
                return culture.DateTimeFormat.LongTimePattern;
            }

            return culture.DateTimeFormat.LongDatePattern + " "
                    + culture.DateTimeFormat.LongTimePattern;
        }
    }

    /// <summary>The exception thrown when a display format is not valid.</summary>
    public class InvalidDataFormatException : Exception
    {
        /// <summary>Initializes a new instance of the <see cref="InvalidDataFormatException"/> class.</summary>
        public InvalidDataFormatException()
        {
        }

        /// <summary>Initializes a new instance of the <see cref="InvalidDataFormatException"/> class with an error message.</summary>
        /// <param name="message">The error message.</param>
        public InvalidDataFormatException(string message) : base(message)
        {
        }
    }
}
