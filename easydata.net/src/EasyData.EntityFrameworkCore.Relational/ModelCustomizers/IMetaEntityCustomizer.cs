using System;
using System.Linq.Expressions;

namespace EasyData.EntityFrameworkCore
{
    /// <summary>Changes the metadata of an entity. Each method returns the customizer, so calls can be chained.</summary>
    /// <typeparam name="TEntity">The entity class.</typeparam>
    public interface IMetaEntityCustomizer<TEntity> where TEntity : class
    {
        /// <summary>Sets the description.</summary>
        /// <param name="description">The description.</param>
        /// <returns>This customizer.</returns>
        IMetaEntityCustomizer<TEntity> SetDescription(string description);
        /// <summary>Sets the display name.</summary>
        /// <param name="displayName">The display name.</param>
        /// <returns>This customizer.</returns>
        IMetaEntityCustomizer<TEntity> SetDisplayName(string displayName);
        /// <summary>Sets the plural display name.</summary>
        /// <param name="displayNamePlural">The plural display name.</param>
        /// <returns>This customizer.</returns>
        IMetaEntityCustomizer<TEntity> SetDisplayNamePlural(string displayNamePlural);
        /// <summary>Sets whether the entity's records can be edited.</summary>
        /// <param name="editable"><c>true</c> if they can be edited.</param>
        /// <returns>This customizer.</returns>
        IMetaEntityCustomizer<TEntity> SetEditable(bool editable);
        /// <summary>Gets the customizer of an attribute, selected by its property.</summary>
        /// <param name="propertySelector">Selects the property, e.g. <c>c =&gt; c.Name</c>.</param>
        /// <returns>The attribute customizer.</returns>
        IMetaEntityAttrCustomizer Attribute(Expression<Func<TEntity, object>> propertySelector);
    }
}