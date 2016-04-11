using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Linq.Expressions;
using System.Web;
using Otlobli.Model;

namespace Otlobli.Infrastructure
{
    public static class PagingHelper
    {
        //public static T[] ApplyPaging<T>(IQueryable<T> result, SearchCriteria searchCriteria, Expression<Func<T, object>> defaultOrderBy)
        //{
        //    try
        //    {


        //        if (searchCriteria == null || !searchCriteria.DisplayLength.HasValue || !searchCriteria.DisplayStart.HasValue)
        //            return result.ToArray();

        //        IQueryable<T> resultOrdered;
        //        if (string.IsNullOrEmpty(searchCriteria.SortFieldName))
        //        {
        //            if (!string.IsNullOrEmpty(searchCriteria.SortType))
        //                resultOrdered = result.ObjectSort(defaultOrderBy, searchCriteria.SortType);
        //            else
        //                resultOrdered = result.ObjectSort(defaultOrderBy);
        //        }
        //        else
        //            resultOrdered = result.ObjectSort(searchCriteria.SortFieldName,
        //                !string.IsNullOrEmpty(searchCriteria.SortType) && searchCriteria.SortType.ToLower() == "desc" ? SortOrder.Descending : SortOrder.Ascending);

        //        return resultOrdered
        //                .Skip((searchCriteria.DisplayStart.Value - 1) * searchCriteria.DisplayLength.Value)
        //                .Take(searchCriteria.DisplayLength.Value).ToArray();
        //    }
        //    catch (Exception)
        //    {
        //        return result.ToArray();
        //    }
        //}

        //public static T[] ApplyPaging<T>(T[] result, SearchCriteria searchCriteria, Expression<Func<T, object>> defaultOrderBy)
        //{
        //    return ApplyPaging<T>(result.AsQueryable(), searchCriteria, defaultOrderBy);
        //}

        //private static IQueryable<T> ObjectSort<T>(this IQueryable<T> source, string sortFieldName, SortOrder order = SortOrder.Ascending)
        //{
        //    return order == SortOrder.Descending ? source.OrderBy(sortFieldName + " DESC") : source.OrderBy(sortFieldName);
        //}

        //public static IQueryable<T> ObjectSort<T>(this IQueryable<T> entities, Expression<Func<T, object>> expression, string order = "ASC")
        //{
        //    var unaryExpression = expression.Body as UnaryExpression;
        //    if (unaryExpression != null)
        //    {
        //        var propertyExpression = (MemberExpression)unaryExpression.Operand;
        //        return entities.ObjectSort<T>(propertyExpression.Member.Name, order.ToLower() == "desc" ? SortOrder.Descending : SortOrder.Ascending);
        //        throw new NotSupportedException("Object type resolution not implemented for this type");
        //    }
        //    return entities.OrderBy(expression);
        //}
    }
}