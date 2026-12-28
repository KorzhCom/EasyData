using System;
using System.Collections.Generic;
using System.Globalization;
using System.Threading;
using System.Threading.Tasks;

using EasyData.Aggregation;

namespace EasyData.Export
{
    /// <summary>The function that writes a row during export.</summary>
    /// <param name="row">The row.</param>
    /// <param name="extraData">The extra data of the row, used in group footer templates.</param>
    /// <param name="ct">The cancellation token.</param>
    public delegate Task WriteRowFunc(EasyDataRow row, Dictionary<string, object> extraData, CancellationToken ct);

    /// <summary>Obsolete. The callback passed to <see cref="IDataExportSettings.BeforeRowAdded"/>.</summary>
    /// <param name="row">The row.</param>
    /// <param name="extraData">The extra data of the row.</param>
    /// <param name="ct">The cancellation token.</param>
    public delegate Task BeforeRowAddedCallback(EasyDataRow row, Dictionary<string, object> extraData, CancellationToken ct);

    /// <summary>
    /// Represents some settings used during exporting operations
    /// </summary>
    public interface IDataExportSettings
    {
        /// <summary>
        /// Gets or sets a value indicating whether column names should be included into export result.
        /// </summary>
        /// <value>
        ///     <see langword="true"/> if column names should be included into result file; otherwise, <see langword="false"/>.
        /// </value>
        bool ShowColumnNames { get; set; }

        /// <summary>
        /// The culture.
        /// </summary>
        CultureInfo Culture { get; set; }

        /// <summary>
        /// Filter columns during export
        /// </summary>
        Func<EasyDataCol, bool> ColumnFilter { get; set; }

        /// <summary>
        /// Filter rows during export
        /// </summary>
        Func<EasyDataRow, bool> RowFilter { get; set; }

        /// <summary>Obsolete. Use <see cref="BeforeRowInsert"/> instead.</summary>
        [Obsolete("Use BeforeRowInsert instead")]
        Func<EasyDataRow, BeforeRowAddedCallback, CancellationToken, Task> BeforeRowAdded { get; set; }

        /// <summary>
        /// Gets or sets the callback functions that is called for each exported row before its insertion.
        /// </summary>
        /// <value>The callback function.</value>
        Func<EasyDataRow, WriteRowFunc, CancellationToken, Task> BeforeRowInsert { get; set; }

        /// <summary>
        /// The title
        /// </summary>
        string Title { get; set; }

        /// <summary>
        /// The description
        /// </summary>
        string Description { get; set; }

        /// <summary>
        /// Gets or sets value indicating whether title and description will be shown 
        /// </summary>
        bool ShowDatasetInfo { get; set; }

        /// <summary>
        /// Gets or sets value indicating whether the exporter should preserve the formatting in the original value
        /// </summary>
        bool PreserveFormatting { get; set; }

        /// <summary>Gets or sets the grouping and aggregation used during export.</summary>
        AggregationSettings Aggregation { get; set; }

        /// <summary>Gets or sets the maximum number of rows to export. 0 means no limit.</summary>
        int RowLimit { get; set; }
    }
}
