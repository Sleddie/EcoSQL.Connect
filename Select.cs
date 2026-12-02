using EcoSQL.Request;
using System.Data.Common;

namespace EcoSQL.Connect;

/// <summary>Provides static and extension methods for querying data from a database.</summary>
public static class Select
{
    extension(DbProviderFactory dbProviderFactory)
    {
        /// <summary>Selects a data table from the database.</summary>
        /// <param name="queryInfo">Query information which includes connection details.</param>
        /// <param name="resultTableInfoUnit">Query execution information unit.</param>
        /// <param name="queryAdditionalInfo">Additional query information.</param>
        /// <returns>True if the data table was obtained successfully.</returns>
        public bool SelectDataTable(
            DbQueryInfo queryInfo,
            ResultTableUnit resultTableInfoUnit,
            string? queryAdditionalInfo = null)
        {
            if (!queryInfo.IsValid(resultTableInfoUnit))
                return false;

            return dbProviderFactory.SelectDataTable(
                queryInfo.ConnectionInfo!.ConnectionString,
                queryInfo,
                resultTableInfoUnit,
                queryAdditionalInfo);
        }

        /// <summary>Asynchronously selects a data table from the database.</summary>
        /// <param name="queryInfo">Query information which includes connection details.</param>
        /// <param name="resultTableInfoUnit">Query execution information unit.</param>
        /// <param name="queryAdditionalInfo">Additional query information.</param>
        /// <returns>True if the data table was obtained successfully.</returns>
        public async Task<bool> SelectDataTableAsync(
            DbQueryInfo queryInfo,
            ResultTableUnit resultTableInfoUnit,
            string? queryAdditionalInfo = null)
        {
            if (!queryInfo.IsValid(resultTableInfoUnit))
                return false;

            return await dbProviderFactory.SelectDataTableAsync(
                queryInfo.ConnectionInfo!.ConnectionString,
                queryInfo,
                resultTableInfoUnit,
                queryAdditionalInfo);
        }
    }
}
