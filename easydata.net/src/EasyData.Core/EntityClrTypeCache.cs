using System;
using System.Collections.Generic;


namespace EasyData
{
    /// <summary>Finds the model entities that correspond to CLR types (entities with <see cref="MetaEntity.ClrType"/> set).</summary>
    public class EntityClrTypeCache
    {
        private readonly MetaData _metadata;
        private Dictionary<Type, MetaEntity> _cache = new Dictionary<Type, MetaEntity>();

        /// <summary>Initializes a new instance of the <see cref="EntityClrTypeCache"/> class.</summary>
        /// <param name="metadata">The model to look the entities up in.</param>
        public EntityClrTypeCache(MetaData metadata)
        {
            _metadata = metadata;
        }

        /// <summary>Finds the entity for the type <typeparamref name="TEntity"/>. The cache is filled on first use.</summary>
        /// <typeparam name="TEntity">The CLR type of the entity.</typeparam>
        /// <param name="entity">The entity found, or <c>null</c>.</param>
        /// <returns><c>true</c> if the entity is found; otherwise, <c>false</c>.</returns>
        public bool TryGetEntity<TEntity>(out MetaEntity entity) where TEntity : class
        {
            if (_cache.Count == 0) {
                UpdateCache();
            }

            return _cache.TryGetValue(typeof(TEntity), out entity);
        }

        /// <summary>Rebuilds the cache from the entities of the model.</summary>
        protected virtual void UpdateCache()
        {
            _cache.Clear();
            _metadata.EntityRoot.Scan(ent => {
                if (ent.ClrType != null) {
                    _cache.Add(ent.ClrType, ent);
                }
            }, null, false);
        }
    }
}
