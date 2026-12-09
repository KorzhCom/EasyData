using System;
using System.Collections.Generic;
using System.Text;
using EasyData.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace EasyData.Services
{
    /// <summary>Extension methods for <see cref="EasyDataOptions"/> that use an EF Core <c>DbContext</c>.</summary>
    public static class EasyDataOptionsExtensions
    {
        /// <summary>Makes EasyData work over a <c>DbContext</c>: the metadata are loaded from it and the records are read and changed through it (<see cref="EasyDataManagerEF{TDbContext}"/>). Also registers <see cref="SubstringFilter"/>.</summary>
        /// <typeparam name="TDbContext">The type of the DbContext. It must be registered in the services.</typeparam>
        /// <param name="easyDataOptions">The EasyData options.</param>
        /// <param name="loaderOptionsBuilder">Sets up the options of the metadata loader.</param>
        public static void UseDbContext<TDbContext>(this EasyDataOptions easyDataOptions, Action<DbContextMetaDataLoaderOptions> loaderOptionsBuilder = null) where TDbContext : DbContext
        {
            if (loaderOptionsBuilder != null) {
                easyDataOptions.MetaDataLoaderOptionsBuilder = (options) => loaderOptionsBuilder(options as DbContextMetaDataLoaderOptions);
            }
            easyDataOptions.UseManager<EasyDataManagerEF<TDbContext>>();
            easyDataOptions.RegisterFilter<SubstringFilter>(SubstringFilter.Class);
        }
    }
}
