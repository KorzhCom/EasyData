using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;

namespace EasyData.Export
{
    /// <summary>Helper methods used by the data exporters.</summary>
    public static class ExportHelpers
    {
        private static Regex _varEntry = new Regex("{{(.+?)}}");

        /// <summary>
        /// Fills a group footer template: <c>{{GroupValue}}</c> is replaced with the value, other <c>{{name}}</c> variables
        /// with the values from <paramref name="extraData"/> (or an empty string).
        /// </summary>
        /// <param name="template">The template.</param>
        /// <param name="val">The value of the cell.</param>
        /// <param name="extraData">The extra data of the row, can be <c>null</c>.</param>
        /// <returns>The resulting text.</returns>
        public static string ApplyGroupFooterColumnTemplate(string template, string val, Dictionary<string, object> extraData)
        {
            return _varEntry.Replace(template, match =>
            {
                var varName = match.Groups[1].Value.Trim();
                if (varName == "GroupValue") {
                    return val;
                }

                if (extraData != null && extraData.TryGetValue(varName, out var extraVal)) {
                    return extraVal.ToString();
                }

                return "";
            });
        }


        /// <summary>Creates a <see cref="SequenceFormatter"/> for each column whose display format is a sequence format (<c>{0:S...}</c>).</summary>
        /// <param name="cols">The columns.</param>
        /// <param name="settings">The export settings (the culture is taken from them).</param>
        /// <returns>The formatters, by display format.</returns>
        public static Dictionary<string, IFormatProvider> GetPredefinedFormatters(IReadOnlyList<EasyDataCol> cols, IDataExportSettings settings)
        {
            var result = new Dictionary<string, IFormatProvider>();
            for (int i = 0; i < cols.Count; i++) {
                var dfmt = cols[i].DisplayFormat;
                if (!string.IsNullOrEmpty(dfmt) && !result.ContainsKey(dfmt)) {
                    var format = DataFormatUtils.ExtractFormatString(dfmt);
                    if (format.StartsWith("S", StringComparison.InvariantCultureIgnoreCase)) {
                        result.Add(dfmt, new SequenceFormatter(format, settings.Culture));
                    }
                }

            }
            return result;
        }
    }
}
