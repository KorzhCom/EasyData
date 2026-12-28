using System;
using System.Linq;
using System.Collections.Generic;

using Newtonsoft.Json;

namespace EasyData.Aggregation
{
    /// <summary>
    /// Describes how the rows of a result set are grouped and which aggregate values (totals, record counts) are calculated for them during export.
    /// </summary>
    public class AggregationSettings
    {
        /// <summary>Gets or sets a value indicating whether the grand totals row is added after all the data.</summary>
        [JsonProperty("ugt")]
        public bool UseGrandTotals { get; set; }

        /// <summary>Gets or sets a value indicating whether the number of records is calculated for each group (and for the grand totals).</summary>
        [JsonProperty("urc")]
        public bool UseRecordCount { get; set; }

        /// <summary>Gets or sets a value indicating whether group values are compared case-sensitively. <c>false</c> by default.</summary>
        [JsonProperty("csg")]
        public bool CaseSensitiveGroups { get; set; } = false;

        /// <summary>Gets or sets the list of groups. Each group adds its columns to the columns of the groups defined before it.</summary>
        public List<DataGroup> Groups { get; set; } = new List<DataGroup>();

        /// <summary>Gets or sets the list of aggregates: the columns to aggregate and the aggregate functions to use.</summary>
        public List<DataAggregate> Aggregates { get; set; } = new List<DataAggregate>();

        /// <summary>Gets a value indicating whether at least one aggregate is defined.</summary>
        public bool HasAggregates => Aggregates.Count > 0;

        /// <summary>Gets a value indicating whether there is anything to calculate: an aggregate or the record count.</summary>
        public bool HasAggregationData => HasAggregates || UseRecordCount;

        /// <summary>Gets a value indicating whether at least one group is defined.</summary>
        public bool HasGroups => Groups.Count > 0;

        /// <summary>Gets a value indicating whether the grand totals are used. The same as <see cref="UseGrandTotals"/>.</summary>
        public bool HasGrandTotals => UseGrandTotals;

        /// <summary>Gets a value indicating whether the record count is calculated. The same as <see cref="UseRecordCount"/>.</summary>
        public bool HasRecordCount => UseRecordCount;

        /// <summary>
        /// Returns the groups with their columns accumulated: each group in the result contains its own columns
        /// plus the columns of all the groups before it.
        /// </summary>
        /// <returns>A new list of <see cref="DataGroup"/> objects.</returns>
        public List<DataGroup> GetGroups()
        {
            var cols = new List<string>();

            var mappedGroups = Groups.Select(g => {
                cols.AddRange(g.Columns);
                return new DataGroup
                {
                    Columns = new List<string>(cols),
                    Name = g.Name
                };
            })
            .ToList();

            return mappedGroups;
        }

        /// <summary>Adds a group with the specified name and columns.</summary>
        /// <param name="name">The name of the group.</param>
        /// <param name="columns">The IDs of the columns to group by.</param>
        /// <returns>This settings object, so calls can be chained.</returns>
        public AggregationSettings AddGroup(string name, params string[] columns)
        {
            var group = new DataGroup
            {
                Name = name,
                Columns = columns.ToList()
            };
            Groups.Add(group);

            return this;
        }

        /// <summary>Adds an aggregate for the specified column.</summary>
        /// <param name="columnId">The ID of the column to aggregate.</param>
        /// <param name="funcId">The ID of the aggregate function, <c>SUM</c> by default.</param>
        /// <returns>This settings object, so calls can be chained.</returns>
        public AggregationSettings AddAggregate(string columnId, string funcId = "SUM")
        {
            var aggregate = new DataAggregate
            {
                ColId = columnId,
                FuncId = funcId
            };
            Aggregates.Add(aggregate);

            return this;
        }

        /// <summary>Removes all groups and aggregates.</summary>
        public void Clear()
        { 
            Groups.Clear();
            Aggregates.Clear();
        }
    }

    /// <summary>Represents one group in <see cref="AggregationSettings"/>.</summary>
    public class DataGroup
    {
        /// <summary>Gets or sets the name of the group.</summary>
        public string Name { get; set; }

        /// <summary>Gets or sets the IDs of the columns the rows are grouped by.</summary>
        public List<string> Columns { get; set; } = new List<string>();
    }

    /// <summary>Represents one aggregate in <see cref="AggregationSettings"/>: a column and the function applied to it.</summary>
    public class DataAggregate
    {
        /// <summary>Gets or sets the ID of the aggregated column.</summary>
        public string ColId { get; set; }

        /// <summary>Gets or sets the ID of the aggregate function (for example, <c>SUM</c>).</summary>
        public string FuncId { get; set; }
    }
}
