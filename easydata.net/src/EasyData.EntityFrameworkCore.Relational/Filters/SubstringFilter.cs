using System.Linq;
using System.Reflection;
using System.Threading;
using System.Threading.Tasks;

using Newtonsoft.Json;

namespace EasyData.Services
{
    /// <summary>A filter that keeps the records where some property contains the given text (full-text search over the entity's attributes). Its JSON is <c>{"class":"__substring","value":"text"}</c>.</summary>
    public sealed class SubstringFilter : EasyFilter
    {
        /// <summary>The filter class name used in JSON and in <c>RegisterFilter</c>: <c>__substring</c>.</summary>
        public static string Class = "__substring";

        private string _filterText;

        /// <summary>Initializes a new instance of the <see cref="SubstringFilter"/> class.</summary>
        /// <param name="model">The metadata.</param>
        public SubstringFilter(MetaData model): base(model) {}

        /// <summary>Applies the filter to an <c>IQueryable</c> of the entity's records. With empty text the data is returned unchanged.</summary>
        /// <param name="entity">The entity.</param>
        /// <param name="isLookup">Whether the data is requested for a lookup; then only the attributes shown in lookups and the primary keys are searched.</param>
        /// <param name="data">The query.</param>
        /// <returns>The filtered query.</returns>
        public override object Apply(MetaEntity entity, bool isLookup, object data)
        {
            if (string.IsNullOrWhiteSpace(_filterText))
                return data;

            return GetType().GetMethods(BindingFlags.Instance | BindingFlags.NonPublic)
                   .Single(m => m.Name == "Apply"
                       && m.IsGenericMethodDefinition)
                   .MakeGenericMethod(entity.ClrType)
                   .Invoke(this, new object[] { entity, isLookup, data });
        }

        // Is callable by public Apply
        private IQueryable<T> Apply<T>(MetaEntity entity, bool isLookup, object data) where T: class
        {
            var query = (IQueryable<T>)data;
            return query.FullTextSearchQuery(_filterText, GetFilterOptions(entity, isLookup));
        }

        /// <summary>Reads the filter's text from the <c>value</c> property of a JSON object.</summary>
        /// <param name="reader">The JSON reader.</param>
        /// <param name="ct">The cancellation token.</param>
        public override async Task ReadFromJsonAsync(JsonReader reader, CancellationToken ct = default)
        {
            if (!await reader.ReadAsync(ct).ConfigureAwait(false)
               || reader.TokenType != JsonToken.StartObject)
            {
                throw new BadJsonFormatException(reader.Path);
            }

            while (await reader.ReadAsync(ct).ConfigureAwait(false)) {
                if (reader.TokenType == JsonToken.PropertyName) {
                    var propName = reader.Value.ToString();
                    switch (propName) {
                        case "value":
                            _filterText = await reader.ReadAsStringAsync(ct).ConfigureAwait(false);
                            break;
                        default:
                            await reader.SkipAsync(ct).ConfigureAwait(false);
                            break;
                    }
                }
                else if (reader.TokenType == JsonToken.EndObject) {
                    break;
                }
            }
        }

        private FullTextSearchOptions GetFilterOptions(MetaEntity entity, bool isLookup)
        {
            return new FullTextSearchOptions
            {
                Filter = (prop) => {
                    var attr = entity?.FindAttribute(a => a.PropInfo == prop);
                    if (attr == null)
                        return false;

#pragma warning disable CS0618 // Type or member is obsolete
                    if (!attr.IsVisible || !attr.ShowOnView)
#pragma warning restore CS0618 // Type or member is obsolete
                        return false;

                    if (isLookup && !attr.ShowInLookup && !attr.IsPrimaryKey)
                        return false;

                    return true;
                },
                Depth = 0
            };
        }
    }
}
