using System.Threading;
using System.Threading.Tasks;

using Newtonsoft.Json;

namespace EasyData.Services
{
    /// <summary>The base class of the filters applied to the data fetched by an <see cref="EasyDataManager"/>. Register them with <see cref="EasyDataOptions.RegisterFilter(string, System.Type)"/>.</summary>
    public abstract class EasyFilter
    {
        /// <summary>The model.</summary>
        protected readonly MetaData Model;

        /// <summary>Initializes a new instance of the <see cref="EasyFilter"/> class.</summary>
        /// <param name="model">The model.</param>
        public EasyFilter(MetaData model)
        {
            Model = model;
        }

        /// <summary>Reads the filter's settings from JSON (asynchronous way).</summary>
        /// <param name="reader">The JSON reader.</param>
        /// <param name="ct">The cancellation token.</param>
        public abstract Task ReadFromJsonAsync(JsonReader reader, CancellationToken ct = default);
        
        /// <summary>Applies the filter to the data.</summary>
        /// <param name="entity">The entity whose data is filtered.</param>
        /// <param name="isLookup">Whether the data is requested for a lookup.</param>
        /// <param name="data">The data to filter (for example, an <c>IQueryable</c>).</param>
        /// <returns>The filtered data.</returns>
        public abstract object Apply(MetaEntity entity, bool isLookup, object data);
    }
}
