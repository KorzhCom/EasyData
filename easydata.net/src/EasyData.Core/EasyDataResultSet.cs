using System;
using System.Collections.Generic;
using System.Text;

using Newtonsoft.Json;

namespace EasyData
{

    /// <summary>The horizontal alignment of a column's values.</summary>
    public enum ColumnAlignment
    {
        /// <summary>No alignment is set: the default for the data type is used.</summary>
        None,
        /// <summary>Aligned to the left.</summary>
        Left,
        /// <summary>Centered.</summary>
        Center,
        /// <summary>Aligned to the right.</summary>
        Right
    }

    /// <summary>The display style of a result set column.</summary>
    public class EasyDataColStyle
    {
        /// <summary>Gets or sets the alignment of the column's values.</summary>
        public ColumnAlignment Alignment { get; set; } = ColumnAlignment.None;

        /// <summary>
        /// Gets or sets a value indicating whether the target application (for example, Excel) may format the column's values itself.
        /// When <c>false</c> and <see cref="EasyData.Export.IDataExportSettings.PreserveFormatting"/> is on, the Excel exporter writes text values as they are.
        /// </summary>
        public bool AllowAutoFormatting { get; set; } = false;
    }


    /// <summary>The description used to create an <see cref="EasyDataCol"/>.</summary>
    public class EasyDataColDesc
    {
        /// <summary>
        /// Represents the internal column ID.
        /// </summary>
        public string Id { get; set; }

        /// <summary>
        /// Represents the order number of this column among all columns in the result set.
        /// </summary>
        public int Index { get; set; }

        /// <summary>
        /// Indicates whether this column is an aggregate one.
        /// </summary>
        public bool IsAggr { get; set; }

        /// <summary>
        /// The label that is used for this column in UI.
        /// </summary>
        public string Label { get; set; }

        /// <summary>
        /// The detailed column description.
        /// </summary>
        public string Description { get; set; }

        /// <summary>
        /// The type of data represented by the property.
        /// </summary>
        public DataType DataType { get; set; }

        /// <summary>
        /// Represents internal property ID.
        /// </summary>
        public string AttrId { get; set; }

        /// <summary>
        /// The display format for the property.
        /// </summary>
        public string DisplayFormat { get; set; }

        /// <summary>
        /// The template for this column's value in group footer and total rows. <c>{{GroupValue}}</c> is replaced with the value,
        /// other <c>{{name}}</c> variables with the extra data of the row.
        /// </summary>
        public string GroupFooterColumnTemplate { get; set; }

        /// <summary>
        /// The style of the property to display in UI.
        /// </summary>
        public EasyDataColStyle Style { get; set; }
    }

    /// <summary>Represents a column of a <see cref="EasyDataResultSet"/>.</summary>
    public class EasyDataCol
    {
        /// <summary>
        /// Represents the internal column ID.
        /// </summary>
        [JsonProperty("id")]
        public string Id { get; }

        /// <summary>
        /// Represents the order number of this column among all columns in the result set.
        /// </summary>
        [JsonIgnore]
        public int Index { get; }

        /// <summary>
        /// Indicates whether this column is an aggregate one.
        /// </summary>
        [JsonProperty("isAggr")]
        public bool IsAggr { get; }

        /// <summary>
        /// The label that is used for this column in UI.
        /// </summary>
        [JsonProperty("label")]
        public string Label { get; set; }

        /// <summary>
        /// The detailed column description.
        /// </summary>
        [JsonProperty("description")]
        public string Description { get; set; }

        /// <summary>
        /// The type of data represented by the property.
        /// </summary>
        [Obsolete("Use DataType instead")]
        [JsonIgnore]
        public DataType Type => DataType;

        /// <summary>
        /// The type of data represented by the property.
        /// </summary>
        [JsonProperty("type")]
        public DataType DataType { get; }

        /// <summary>
        /// Represents the ID of the metadata attribute this column is based on.
        /// </summary>
        [JsonProperty("originAttrId")]
        public string OrginAttrId { get; }

        /// <summary>
        /// The display format for the property.
        /// </summary>
        [JsonProperty("dfmt")]
        public string DisplayFormat { get; set; }

        /// <summary>
        /// The template for this column's value in group footer and total rows. <c>{{GroupValue}}</c> is replaced with the value,
        /// other <c>{{name}}</c> variables with the extra data of the row.
        /// </summary>
        [JsonProperty("gfct")]
        public string GroupFooterColumnTemplate { get; set; }

        /// <summary>
        /// The style of the property to display in UI.
        /// </summary>
        [JsonProperty("style")]
        public EasyDataColStyle Style { get; }

        /// <summary>Initializes a new instance of the <see cref="EasyDataCol"/> class from a column description.</summary>
        /// <param name="desc">The column description.</param>
        public EasyDataCol(EasyDataColDesc desc)
        {
            Id = desc.Id;
            Style = desc.Style ?? new EasyDataColStyle();
            Index = desc.Index;
            IsAggr = desc.IsAggr;
            OrginAttrId = desc.AttrId;
            Label = desc.Label;
            Description = desc.Description;
            DataType = desc.DataType;
            DisplayFormat = desc.DisplayFormat;
            GroupFooterColumnTemplate = desc.GroupFooterColumnTemplate;
        }
    }

    /// <summary>Represents a row of a <see cref="EasyDataResultSet"/>: the list of its values, one per column.</summary>
    public class EasyDataRow : List<object>
    {
        /// <summary>Initializes a new empty instance of the <see cref="EasyDataRow"/> class.</summary>
        public EasyDataRow() : base()
        { }

        /// <summary>Initializes a new instance of the <see cref="EasyDataRow"/> class with the specified values.</summary>
        /// <param name="collection">The values of the row.</param>
        public EasyDataRow(IEnumerable<object> collection) : base(collection)
        {
        }
    }

    /// <summary>Represents tabular data: a list of columns and the rows.</summary>
    public interface IEasyDataResultSet
    {
        /// <summary>
        /// Gets columns
        /// </summary>
        IReadOnlyList<EasyDataCol> Cols { get; }

        /// <summary>
        /// Gets rows.
        /// </summary>
        IEnumerable<EasyDataRow> Rows { get; }
    }


    /// <summary>The default implementation of <see cref="IEasyDataResultSet"/>, serialized to JSON for the client side.</summary>
    public class EasyDataResultSet : IEasyDataResultSet
    {
        /// <summary>Gets the columns.</summary>
        [JsonProperty("cols")]
        public List<EasyDataCol> Cols { get; } = new List<EasyDataCol>();
        /// <summary>Gets the rows.</summary>
        [JsonProperty("rows")]
        public List<EasyDataRow> Rows { get; } = new List<EasyDataRow>();

        IReadOnlyList<EasyDataCol> IEasyDataResultSet.Cols => Cols;

        IEnumerable<EasyDataRow> IEasyDataResultSet.Rows => Rows;
    }
}