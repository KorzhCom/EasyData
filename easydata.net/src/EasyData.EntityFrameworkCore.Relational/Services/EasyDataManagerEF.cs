using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Reflection;
using System.Threading;
using System.Threading.Tasks;

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;
using Newtonsoft.Json.Linq;

using EasyData.EntityFrameworkCore;
namespace EasyData.Services
{
    /// <summary>An <see cref="EasyDataManager"/> that works over an EF Core <c>DbContext</c>: loads the metadata from it, reads records with LINQ and saves changes with <c>SaveChangesAsync</c>.</summary>
    /// <typeparam name="TDbContext">The type of the DbContext.</typeparam>
    public class EasyDataManagerEF<TDbContext> : EasyDataManager where TDbContext : DbContext
    {
        /// <summary>The DbContext, taken from the services.</summary>
        protected readonly TDbContext DbContext;

        /// <summary>Initializes a new instance of the <see cref="EasyDataManagerEF{TDbContext}"/> class.</summary>
        /// <param name="services">The service provider. It must have <typeparamref name="TDbContext"/> registered.</param>
        /// <param name="options">The EasyData options.</param>
        /// <exception cref="ArgumentNullException">The DbContext is not registered in the services.</exception>
        public EasyDataManagerEF(IServiceProvider services, EasyDataOptions options) : base(services, options)
        {
            DbContext = (TDbContext)services.GetService(typeof(TDbContext))
                ?? throw new ArgumentNullException($"DbContext is not registered in services: {typeof(TDbContext)}");
        }

        /// <summary>Loads the metadata from the DbContext, using the loader options set in <see cref="EasyDataOptions"/>, then applies the model tuner.</summary>
        /// <param name="modelId">The model ID.</param>
        /// <param name="ct">The cancellation token.</param>
        public override Task LoadModelAsync(string modelId, CancellationToken ct = default)
        {
            ct.ThrowIfCancellationRequested();

            Model.Id = modelId;
            var loaderOptions = new DbContextMetaDataLoaderOptions();
            Options.MetaDataLoaderOptionsBuilder?.Invoke(loaderOptions);
            Model.LoadFromDbContext(DbContext, loaderOptions);
            return base.LoadModelAsync(modelId, ct);
        }
        /// <summary>Returns the default sorters of an entity, built from the attributes' <c>Sorting</c> values.</summary>
        /// <param name="modelId">The model ID.</param>
        /// <param name="sourceId">The source (entity) ID.</param>
        /// <param name="ct">The cancellation token.</param>
        /// <returns>The sorters.</returns>
        public override async Task<IEnumerable<EasySorter>> GetDefaultSortersAsync(string modelId, string sourceId, CancellationToken ct = default)
        {
            ct.ThrowIfCancellationRequested();

            var model = await GetModelAsync(modelId);
            var entityType = GetCurrentEntityType(DbContext, sourceId);
            var modelEntity = Model.EntityRoot.SubEntities.FirstOrDefault(e => e.ClrType == entityType.ClrType);

            return modelEntity.Attributes
                    .Where(a => a.Sorting != 0)
                    .OrderBy(a => Math.Abs(a.Sorting))
                    .Select(a => new EasySorter
                    {
                        FieldName = a.PropName,
                        Direction = a.Sorting > 0 ? SortDirection.Ascending : SortDirection.Descending
                    });
        }

        /// <summary>Fetches the records of an entity from the DbContext, filtered, sorted and paged. Lookup attributes are not included as columns.</summary>
        /// <param name="modelId">The model ID.</param>
        /// <param name="sourceId">The source (entity) ID.</param>
        /// <param name="filters">The filters, or <c>null</c>.</param>
        /// <param name="sorters">The sorters, or <c>null</c>.</param>
        /// <param name="isLookup">Whether the data is requested for a lookup.</param>
        /// <param name="offset">The number of records to skip, or <c>null</c>.</param>
        /// <param name="fetch">The number of records to return, or <c>null</c> for all.</param>
        /// <param name="ct">The cancellation token.</param>
        /// <returns>The result set.</returns>
        public override async Task<EasyDataResultSet> FetchDatasetAsync(string modelId,
                string sourceId,
                IEnumerable<EasyFilter> filters = null,
                IEnumerable<EasySorter> sorters = null,
                bool isLookup = false, int? offset = null, int? fetch = null, CancellationToken ct = default)
        {
            ct.ThrowIfCancellationRequested();

            if (filters == null)
                filters = Enumerable.Empty<EasyFilter>();

            await GetModelAsync(modelId);

            var entityType = GetCurrentEntityType(DbContext, sourceId);
            var records = GetRecordsQuery(DbContext, entityType.ClrType,
                    filters, sorters, isLookup, offset, fetch, ct);

            var result = new EasyDataResultSet();

            var modelEntity = Model.EntityRoot.SubEntities.FirstOrDefault(e => e.ClrType == entityType.ClrType);
            var attrIdProps = entityType.GetProperties()
                .Where(prop => !prop.IsShadowProperty())
                .ToDictionary(
                    prop => DataUtils.ComposeKey(sourceId, prop.Name), 
                    prop => prop);

            var attrs = modelEntity.Attributes.Where(attr => attr.Kind != EntityAttrKind.Lookup);

            foreach (var attr in attrs) {
                var dataType = attr.DataType;
                var dfmt = attr.DisplayFormat;

                if (string.IsNullOrEmpty(dfmt)) {
                    dfmt = Model.DisplayFormats.GetDefault(attr.DataType)?.Format;
                }

                var prop = attrIdProps[attr.Id];
                result.Cols.Add(new EasyDataCol(new EasyDataColDesc {
                    Id = attr.Id,
                    Label = attr.Caption,
                    AttrId = attr?.Id,
                    DisplayFormat = dfmt,
                    DataType = dataType,
                    Description = attr.Description
                }));
            }

            foreach (var record in records) {
                var values = attrs.Select(attr => {
                    var prop = attrIdProps[attr.Id];
                    return (object)(prop.PropertyInfo != null
                        ? prop.PropertyInfo.GetValue(record)
                        : null);
                }).ToList();
                result.Rows.Add(new EasyDataRow(values));
            }

            return result;
        }

        /// <summary>Returns the number of the entity's records that pass the filters.</summary>
        /// <param name="modelId">The model ID.</param>
        /// <param name="sourceId">The source (entity) ID.</param>
        /// <param name="filters">The filters, or <c>null</c>.</param>
        /// <param name="isLookup">Whether the data is requested for a lookup.</param>
        /// <param name="ct">The cancellation token.</param>
        /// <returns>The number of records.</returns>
        public override async Task<long> GetTotalRecordsAsync(string modelId, string sourceId,
            IEnumerable<EasyFilter> filters = null, bool isLookup = false, CancellationToken ct = default)
        {
            ct.ThrowIfCancellationRequested();

            if (filters == null)
                filters = Enumerable.Empty<EasyFilter>();

            await GetModelAsync(modelId);

            var entityType = GetCurrentEntityType(DbContext, sourceId);
            return GetRecordCount(DbContext, entityType.ClrType, filters, isLookup);
        }

        /// <summary>Finds a record by its key values.</summary>
        /// <param name="modelId">The model ID.</param>
        /// <param name="sourceId">The source (entity) ID.</param>
        /// <param name="recordKeys">The key values by property name.</param>
        /// <param name="ct">The cancellation token.</param>
        /// <returns>The record.</returns>
        /// <exception cref="RecordNotFoundException">There is no record with these keys.</exception>
        public override Task<object> FetchRecordAsync(string modelId, string sourceId, 
            Dictionary<string, string> recordKeys, CancellationToken ct = default)
        {
            ct.ThrowIfCancellationRequested();

            var entityType = GetCurrentEntityType(DbContext, sourceId);
            var keys = GetKeys(entityType, recordKeys);
            var record = FindRecord(DbContext, entityType.ClrType, keys.Values);
            if (record == null) {
                throw new RecordNotFoundException(sourceId,
                    $"({string.Join(";", keys.Select(kv => $"{kv.Key.Name}: {kv.Value}"))})");
            }

            return Task.FromResult(record);
        }

        /// <summary>Creates a record from the property values, adds it to the DbContext and saves the changes.</summary>
        /// <param name="modelId">The model ID.</param>
        /// <param name="sourceId">The source (entity) ID.</param>
        /// <param name="props">The property values.</param>
        /// <param name="ct">The cancellation token.</param>
        /// <returns>The new record.</returns>
        public override async Task<object> CreateRecordAsync(string modelId, string sourceId, JObject props, 
            CancellationToken ct = default)
        {
            ct.ThrowIfCancellationRequested();

            var entityType = GetCurrentEntityType(DbContext, sourceId);

            var record = Activator.CreateInstance(entityType.ClrType);

            MapProperties(record, props);

            await DbContext.AddAsync(record, ct);
            await DbContext.SaveChangesAsync(ct);

            return record;
        }

        /// <summary>Finds a record by the key values in <paramref name="props"/>, sets the property values and saves the changes.</summary>
        /// <param name="modelId">The model ID.</param>
        /// <param name="sourceId">The source (entity) ID.</param>
        /// <param name="props">The key and property values.</param>
        /// <param name="ct">The cancellation token.</param>
        /// <returns>The updated record.</returns>
        /// <exception cref="RecordNotFoundException">There is no record with these keys.</exception>
        public override async Task<object> UpdateRecordAsync(string modelId, string sourceId, JObject props, CancellationToken ct = default)
        {
            ct.ThrowIfCancellationRequested();

            var entityType = GetCurrentEntityType(DbContext, sourceId);

            var keys = GetKeys(entityType, props);
            var record = FindRecord(DbContext, entityType.ClrType, keys.Values);
            if (record == null) {
                throw new RecordNotFoundException(sourceId,
                    $"({string.Join(";", keys.Select(kv => $"{kv.Key.Name}: {kv.Value}"))})");
            }

            MapProperties(record, props);

            DbContext.Update(record);
            await DbContext.SaveChangesAsync(ct);

            return record;
        }

        /// <summary>Finds a record by the key values in <paramref name="props"/>, removes it and saves the changes.</summary>
        /// <param name="modelId">The model ID.</param>
        /// <param name="sourceId">The source (entity) ID.</param>
        /// <param name="props">The key values.</param>
        /// <param name="ct">The cancellation token.</param>
        /// <exception cref="RecordNotFoundException">There is no record with these keys.</exception>
        public override async Task DeleteRecordAsync(string modelId, string sourceId, JObject props, CancellationToken ct = default)
        {
            ct.ThrowIfCancellationRequested();

            var entityType = GetCurrentEntityType(DbContext, sourceId);

            var keys = GetKeys(entityType, props);
            var record = FindRecord(DbContext, entityType.ClrType, keys.Values);
            if (record == null) {
                throw new RecordNotFoundException(sourceId,
                    $"({string.Join(";", keys.Select(kv => $"{kv.Key.Name}: {kv.Value}"))})");
            }

            DbContext.Remove(record);
            await DbContext.SaveChangesAsync(ct);
        }

        private static IEntityType GetCurrentEntityType(DbContext dbContext, string sourceId)
        {
            var entityType = dbContext.Model.GetEntityTypes()
                .FirstOrDefault(entType => Utils.GetEntityName(entType) == sourceId);

            if (entityType == null) {
                throw new ContainerNotFoundException(sourceId);
            }

            return entityType;
        }

        private static void MapProperties(object entity, JObject props)
        {
            foreach (var entProp in props) {
                var prop = entity.GetType().GetProperty(entProp.Key);
                if (prop != null) {
                    prop.SetValue(entity, entProp.Value.ToObject(prop.PropertyType));
                }
            }
        }

        private static Dictionary<IProperty, object> GetKeys(IEntityType entityType, Dictionary<string, string> keys)
        {
            var keyProps = entityType.GetProperties()
                .Where(prop => prop.IsPrimaryKey())
                .ToList();

            if (keys.Count != keyProps.Count) {
                throw new EasyDataManagerException("Wrong number of key fields");
            }  

            return keyProps.ToDictionary(
                prop => prop, 
                prop => TypeDescriptor.GetConverter(prop.ClrType)
                                   .ConvertFromString(keys[prop.Name]));
        }

        private static Dictionary<IProperty, object> GetKeys(IEntityType entityType, JObject props)
        {
            var keyProps = entityType.GetProperties()
                .Where(prop => prop.IsPrimaryKey())
                .ToList();

            return keyProps.ToDictionary(
                p => p,
                p => props.TryGetValue(p.Name, out var token) 
                    ? token.ToObject(p.ClrType) 
                    : throw new EasyDataManagerException($"Key value is not found: {p.Name}"));
        }

        private static readonly MethodInfo _findRecordGeneric;
        private static readonly MethodInfo _queryRecordsGeneric;
        private static readonly MethodInfo _countRecordsGeneric;

        static EasyDataManagerEF()
        {
            var methods = typeof(EasyDataManagerEF<TDbContext>).GetMethods(BindingFlags.Instance | BindingFlags.NonPublic)
                .Where(m => m.IsGenericMethodDefinition).ToList();

            _findRecordGeneric = methods.Single(m => m.Name == nameof(FetchRecord));
            _queryRecordsGeneric = methods.Single(m => m.Name == nameof(QueryRecords));
            _countRecordsGeneric = methods.Single(m => m.Name == nameof(CountRecords));
        }

        
        private object FindRecord(DbContext dbContext, Type entityType, IEnumerable<object> keys)
        {
            var targetMethod = _findRecordGeneric.MakeGenericMethod(entityType);
            return targetMethod.Invoke(this, new object[] { dbContext, keys });
        }


        private IQueryable GetRecordsQuery(DbContext dbContext, Type entityType,
            IEnumerable<EasyFilter> filters,
            IEnumerable<EasySorter> sorters,
            bool isLookup, int? offset,
            int? fetch, CancellationToken ct)
        {
            ct.ThrowIfCancellationRequested();

            var targetMethod = _queryRecordsGeneric.MakeGenericMethod(entityType);
            var result = (IQueryable)targetMethod
                       .Invoke(this, new object[] { dbContext, filters, sorters, isLookup, offset, fetch, ct });

            return result;
        }

        private long GetRecordCount(DbContext dbContext, Type entityType, IEnumerable<EasyFilter> filters, bool isLookup)
        {
            var targetMethod = _countRecordsGeneric.MakeGenericMethod(entityType);
            return (long)targetMethod.Invoke(this, new object[] { dbContext, filters, isLookup });
        }

        private T FetchRecord<T>(DbContext dbContext, IEnumerable<object> keys) where T : class
        {
            return dbContext.Set<T>().Find(keys.ToArray());
        }

        private IQueryable QueryRecords<T>(DbContext dbContext,
            IEnumerable<EasyFilter> filters,
            IEnumerable<EasySorter> sorters,
            bool isLookup,
            int? offset, int? fetch, CancellationToken ct) where T : class
        {
            ct.ThrowIfCancellationRequested();

            var query = dbContext.Set<T>().AsQueryable();
            var entity = Model.EntityRoot.SubEntities.FirstOrDefault(ent => ent.ClrType == typeof(T));
            if (filters != null) {
                foreach (var filter in filters) {
                    query = (IQueryable<T>)filter.Apply(entity, isLookup, query);
                }
            }

            if (sorters != null) {
                using (var e = sorters.GetEnumerator()) {
                    if (e.MoveNext()) {
                        var sorter = e.Current;
                        var isDescending = sorter.Direction == SortDirection.Descending;
                        var orderedQuery = query.OrderBy(sorter.FieldName, isDescending);
                        while (e.MoveNext()) {
                            sorter = e.Current;
                            isDescending = sorter.Direction == SortDirection.Descending;
                            orderedQuery = orderedQuery.ThenBy(sorter.FieldName, isDescending);
                        }
                        query = orderedQuery.AsQueryable();
                    }
                }
            }

            if (offset.HasValue) {
                query = query.Skip(offset.Value);
            }

            if (fetch.HasValue) {
                query = query.Take(fetch.Value);
            }

            return query;
        }

        private long CountRecords<T>(DbContext dbContext, IEnumerable<EasyFilter> filters, bool isLookup) where T : class
        {
            var query = dbContext.Set<T>().AsQueryable();
            var entity = Model.EntityRoot.SubEntities.FirstOrDefault(ent => ent.ClrType == typeof(T));
            foreach (var filter in filters) {
                query = (IQueryable<T>)filter.Apply(entity, isLookup, query);
            }
            return query.LongCount();
        }
    }
}