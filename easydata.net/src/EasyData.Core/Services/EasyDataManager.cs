using System;
using System.Collections.Generic;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

using Newtonsoft.Json.Linq;

namespace EasyData.Services
{
    /// <summary>
    /// The base class of the managers that serve the EasyData API: they load the model, fetch the data and create, update and delete records.
    /// </summary>
    public abstract class EasyDataManager : IDisposable
    {
        /// <summary>The service provider.</summary>
        protected readonly IServiceProvider Services;

        /// <summary>The EasyData options.</summary>
        protected readonly EasyDataOptions Options;

        /// <summary>Gets the model the manager works with.</summary>
        protected MetaData Model { get; private set; } = new MetaData();


        /// <summary>Initializes a new instance of the <see cref="EasyDataManager"/> class.</summary>
        /// <param name="services">The service provider.</param>
        /// <param name="options">The EasyData options.</param>
        public EasyDataManager(IServiceProvider services, EasyDataOptions options)
        {
            Services = services;
            Options = options;
        }

        /// <summary>Returns the model with the specified ID, loading it if the current model has a different ID.</summary>
        /// <param name="modelId">The model ID.</param>
        /// <param name="ct">The cancellation token.</param>
        /// <returns>The model.</returns>
        public async Task<MetaData> GetModelAsync(string modelId, CancellationToken ct = default)
        {
            if (Model.Id != modelId) {
                //TODO: Try to load model from cache

                await LoadModelAsync(modelId, ct);
            }

            return Model;
        }


        /// <summary>Loads the model. The base method only applies the model tuner (<see cref="EasyDataOptions.ModelTuner"/>).</summary>
        /// <param name="modelId">The model ID.</param>
        /// <param name="ct">The cancellation token.</param>
        public virtual Task LoadModelAsync(string modelId, CancellationToken ct = default)
        {
            Options.ModelTuner?.Invoke(Model);
            return Task.CompletedTask;
        }

        /// <summary>Fetches the records of a source (entity).</summary>
        /// <param name="modelId">The model ID.</param>
        /// <param name="sourceId">The source (entity) ID.</param>
        /// <param name="filters">The filters to apply.</param>
        /// <param name="sorters">The sort order.</param>
        /// <param name="isLookup">Whether the data is requested for a lookup.</param>
        /// <param name="offset">The number of records to skip.</param>
        /// <param name="fetch">The number of records to return.</param>
        /// <param name="ct">The cancellation token.</param>
        /// <returns>The records as a result set.</returns>
        public abstract Task<EasyDataResultSet> FetchDatasetAsync(
                                                    string modelId, string sourceId,
                                                    IEnumerable<EasyFilter> filters = null,
                                                    IEnumerable<EasySorter> sorters = null,
                                                    bool isLookup = false,
                                                    int? offset = null, int? fetch = null,
                                                    CancellationToken ct = default);

        /// <summary>Returns the number of records in a source (entity) that pass the filters.</summary>
        /// <param name="modelId">The model ID.</param>
        /// <param name="sourceId">The source (entity) ID.</param>
        /// <param name="filters">The filters to apply.</param>
        /// <param name="isLookup">Whether the data is requested for a lookup.</param>
        /// <param name="ct">The cancellation token.</param>
        public abstract Task<long> GetTotalRecordsAsync(string modelId, string sourceId, IEnumerable<EasyFilter> filters = null, bool isLookup = false, CancellationToken ct = default);

        /// <summary>Fetches one record by its key values.</summary>
        /// <param name="modelId">The model ID.</param>
        /// <param name="sourceId">The source (entity) ID.</param>
        /// <param name="keys">The key values, by property name.</param>
        /// <param name="ct">The cancellation token.</param>
        /// <returns>The record.</returns>
        public abstract Task<object> FetchRecordAsync(string modelId, string sourceId, Dictionary<string, string> keys, CancellationToken ct = default);

        /// <summary>Creates a record.</summary>
        /// <param name="modelId">The model ID.</param>
        /// <param name="sourceId">The source (entity) ID.</param>
        /// <param name="props">The property values of the new record.</param>
        /// <param name="ct">The cancellation token.</param>
        /// <returns>The created record.</returns>
        public abstract Task<object> CreateRecordAsync(string modelId, string sourceId, JObject props, CancellationToken ct = default);

        /// <summary>Updates a record.</summary>
        /// <param name="modelId">The model ID.</param>
        /// <param name="sourceId">The source (entity) ID.</param>
        /// <param name="props">The property values of the record, its key included.</param>
        /// <param name="ct">The cancellation token.</param>
        /// <returns>The updated record.</returns>
        public abstract Task<object> UpdateRecordAsync(string modelId, string sourceId, JObject props, CancellationToken ct = default);

        /// <summary>Deletes a record.</summary>
        /// <param name="modelId">The model ID.</param>
        /// <param name="sourceId">The source (entity) ID.</param>
        /// <param name="props">The key values of the record.</param>
        /// <param name="ct">The cancellation token.</param>
        public abstract Task DeleteRecordAsync(string modelId, string sourceId, JObject props, CancellationToken ct = default);

        /// <summary>Returns the default sort order of a source (entity).</summary>
        /// <param name="modelId">The model ID.</param>
        /// <param name="sourceId">The source (entity) ID.</param>
        /// <param name="ct">The cancellation token.</param>
        public abstract Task<IEnumerable<EasySorter>> GetDefaultSortersAsync(string modelId, string sourceId, CancellationToken ct = default);

        /// <summary>
        /// Releases unmanaged and - optionally - managed resources.
        /// </summary>
        /// <param name="disposing"><c>true</c> to release both managed and unmanaged resources; <c>false</c> to release only unmanaged resources.</param>
        protected virtual void Dispose(bool disposing)
        {
            //no resources to dispose
            //we just have defined this method for derived classes
        }

        /// <summary>
        /// Performs application-defined tasks associated with freeing, releasing, or resetting unmanaged resources.
        /// </summary>
        public void Dispose()
        {
            Dispose(disposing: true);
            GC.SuppressFinalize(this);
        }
    }
}