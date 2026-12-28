using System.Threading;
using System.Threading.Tasks;

using Newtonsoft.Json;

namespace EasyData.Services
{
    /// <summary>Describes the sort order on one field.</summary>
    public class EasySorter
    {
       
        /// <summary>Gets or sets the sort direction. Ascending by default.</summary>
        public SortDirection Direction { get; set; } = SortDirection.Ascending;

        /// <summary>Gets or sets the name of the field to sort by.</summary>
        public string FieldName { get; set; }
    }
}
