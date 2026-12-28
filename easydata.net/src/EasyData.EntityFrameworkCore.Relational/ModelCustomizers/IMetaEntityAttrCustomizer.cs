namespace EasyData.EntityFrameworkCore
{
    /// <summary>Changes the metadata of an entity attribute. Each method returns the customizer, so calls can be chained.</summary>
    public interface IMetaEntityAttrCustomizer
    {
        /// <summary>Sets the description.</summary>
        /// <param name="description">The description.</param>
        /// <returns>This customizer.</returns>
        IMetaEntityAttrCustomizer SetDescription(string description);
        /// <summary>Sets the display format of the values.</summary>
        /// <param name="displayFormat">The display format.</param>
        /// <returns>This customizer.</returns>
        IMetaEntityAttrCustomizer SetDisplayFormat(string displayFormat);
        /// <summary>Sets the caption.</summary>
        /// <param name="displayName">The caption.</param>
        /// <returns>This customizer.</returns>
        IMetaEntityAttrCustomizer SetDisplayName(string displayName);
        /// <summary>Sets whether the attribute can be edited.</summary>
        /// <param name="editable"><c>true</c> if it can be edited.</param>
        /// <returns>This customizer.</returns>
        IMetaEntityAttrCustomizer SetEditable(bool editable);
        /// <summary>Sets the position of the attribute among the entity's attributes.</summary>
        /// <param name="index">The position.</param>
        /// <returns>This customizer.</returns>
        IMetaEntityAttrCustomizer SetIndex(int index);
        /// <summary>Sets whether the attribute is shown in the lookup editor.</summary>
        /// <param name="showInLookup"><c>true</c> to show it.</param>
        /// <returns>This customizer.</returns>
        IMetaEntityAttrCustomizer SetShowInLookup(bool showInLookup);
        /// <summary>Sets whether the attribute is shown when a record is created.</summary>
        /// <param name="showOnCreate"><c>true</c> to show it.</param>
        /// <returns>This customizer.</returns>
        IMetaEntityAttrCustomizer SetShowOnCreate(bool showOnCreate);
        /// <summary>Sets whether the attribute is shown when a record is edited.</summary>
        /// <param name="showOnEdit"><c>true</c> to show it.</param>
        /// <returns>This customizer.</returns>
        IMetaEntityAttrCustomizer SetShowOnEdit(bool showOnEdit);
        /// <summary>Sets whether the attribute is shown when a record is viewed.</summary>
        /// <param name="showOnView"><c>true</c> to show it.</param>
        /// <returns>This customizer.</returns>
        IMetaEntityAttrCustomizer SetShowOnView(bool showOnView);
        /// <summary>Sets the default sorting by this attribute: 0 - none, a positive number - ascending, a negative one - descending. Attributes with a smaller absolute value are sorted first.</summary>
        /// <param name="sorting">The sorting.</param>
        /// <returns>This customizer.</returns>
        IMetaEntityAttrCustomizer SetSorting(int sorting);
        /// <summary>Sets the data type.</summary>
        /// <param name="dataType">The data type.</param>
        /// <returns>This customizer.</returns>
        IMetaEntityAttrCustomizer SetDataType(DataType dataType);
        /// <summary>Sets the default value.</summary>
        /// <param name="value">The default value.</param>
        /// <returns>This customizer.</returns>
        IMetaEntityAttrCustomizer SetDefaultValue(object value);
    }
}