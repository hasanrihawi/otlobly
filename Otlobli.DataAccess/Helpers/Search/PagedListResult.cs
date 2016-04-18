using System.Collections.Generic;

namespace Otlobli.DataAccess
{
    //-----------------------------------------------------------------------
    /// <summary>
    /// Used as a return value for methods executing queries.
    /// </summary>
    /// <typeparam name="TReturnEntity"></typeparam>
    public class PagedListResult<TReturnEntity>
    {
        //-----------------------------------------------------------------------
        /// <summary>
        /// Does the returned result contains more rows to be retrieved?
        /// </summary>
        public bool HasNext { get; set; }

        //-----------------------------------------------------------------------
        /// <summary>
        /// Does the returned result contains previous items ?
        /// </summary>
        public bool HasPrevious { get; set; }

        //-----------------------------------------------------------------------
        /// <summary>
        /// Total number of rows that could be possibly be retrieved.
        /// </summary>
        public long Count { get; set; }

        //-----------------------------------------------------------------------
        /// <summary>
        /// Result of the query.
        /// </summary>
        public IEnumerable<TReturnEntity> Entities { get; set; }
    }
}
