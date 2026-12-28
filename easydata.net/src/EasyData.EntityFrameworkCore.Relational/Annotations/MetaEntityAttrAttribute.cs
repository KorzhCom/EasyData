using System;

namespace EasyData.EntityFrameworkCore
{
    /// <summary>Sets how a property of an entity class is represented in the EasyData metadata.</summary>
    [AttributeUsage(AttributeTargets.Property)]
    public class MetaEntityAttrAttribute : Attribute
    {
        /// <summary>Initializes a new instance of the <see cref="MetaEntityAttrAttribute"/> class.</summary>
        /// <param name="enabled"><c>false</c> to leave the property out of the metadata.</param>
        public MetaEntityAttrAttribute(bool enabled = true)
        {
            Enabled = enabled;
        }

        /// <summary>Gets or sets a value indicating whether the property is included in the metadata. Default: <c>true</c>.</summary>
        public bool Enabled { get; set; } = true;

        /// <summary>Gets or sets the data type. <see cref="DataType.Unknown"/> (default) keeps the type taken from the property.</summary>
        public DataType DataType { get; set; } = DataType.Unknown;

        /// <summary>Gets or sets the caption of the attribute.</summary>
        public string DisplayName { get; set; }

        /// <summary>Gets or sets the display format of the values.</summary>
        public string DisplayFormat { get; set; }

        /// <summary>Gets or sets the description of the attribute.</summary>
        public string Description { get; set; }

        /// <summary>Gets or sets a value indicating whether the attribute can be edited. Default: <c>true</c>.</summary>
        public bool Editable { get; set; } = true;

        /// <summary>Gets or sets the position of the attribute among the entity's attributes. The default, <see cref="int.MaxValue"/>, keeps the position given by the loader.</summary>
        public int Index { get; set; } = int.MaxValue;

        /// <summary>Gets or sets a value indicating whether the attribute is shown in the lookup editor. Default: <c>false</c>.</summary>
        public bool ShowInLookup { get; set; } = false;

        /// <summary>Gets or sets a value indicating whether the attribute is shown when a record is viewed. Default: <c>true</c>.</summary>
        public bool ShowOnView { get; set; } = true;

        /// <summary>Gets or sets a value indicating whether the attribute is shown when a record is edited. Default: <c>true</c>.</summary>
        public bool ShowOnEdit { get; set; } = true;
        
        /// <summary>Gets or sets a value indicating whether the attribute is shown when a record is created. Default: <c>true</c>.</summary>
        public bool ShowOnCreate { get; set; } = true;

        /// <summary>Gets or sets the default sorting by this attribute: 0 (default) - none, a positive number - ascending, a negative one - descending. Attributes with a smaller absolute value are sorted first.</summary>
        public int Sorting { get; set; } = 0;
    }
}
