using System;

namespace EasyData.EntityFrameworkCore
{
    /// <summary>Sets how an entity class is represented in the EasyData metadata.</summary>
    [AttributeUsage(AttributeTargets.Class)]
    public class MetaEntityAttribute: Attribute
    {
        /// <summary>Initializes a new instance of the <see cref="MetaEntityAttribute"/> class.</summary>
        /// <param name="enabled"><c>false</c> to leave the entity out of the metadata.</param>
        public MetaEntityAttribute(bool enabled = true)
        {
            Enabled = enabled;
        }

        /// <summary>Gets or sets a value indicating whether the entity is included in the metadata. Default: <c>true</c>.</summary>
        public bool Enabled { get; set; } = true;

        /// <summary>Gets or sets a value indicating whether the entity's records can be edited. <c>null</c> (default) keeps the loader's value.</summary>
        public bool? Editable { get; set; }

        /// <summary>Gets or sets the display name of the entity. Also used as the plural name unless <see cref="DisplayNamePlural"/> is set.</summary>
        public string DisplayName { get; set; }

        /// <summary>Gets or sets the plural display name of the entity.</summary>
        public string DisplayNamePlural { get; set; }

        /// <summary>Gets or sets the description of the entity.</summary>
        public string Description { get; set; }
    }
}
