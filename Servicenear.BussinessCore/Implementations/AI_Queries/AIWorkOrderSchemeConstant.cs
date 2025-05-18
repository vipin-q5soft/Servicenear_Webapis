using System;
using System.Text.RegularExpressions;

namespace Servicenear.BussinessCore.Implementations.AI_Queries
{
    public static class SqlPromptBuilder
    {
        private const string MinimalSchemaSummary =
            "The table 'WorkOrderTable' tracks repair/service orders. Important columns:\n" +
            "- ID (bigint, primary key)\n" +
            "- WorkStatus (varchar) -- e.g., 'Pending', 'Delivered' \n" +
            "- CreatedOn (datetime)\n" +
            "- UpdatedOn (datetime)\n" +
            "- IsActive (bit)\n" +
            "- BranchID (int, required for tenant isolation)\n" +
            "- IMEI (varchar), ContactNo (varchar)\n" +
            "- ServiceCost, AdvanceServiceCost, PartialPayment (float)\n";

        public static string SystemInstructions(int branchId)
        {
            return
                "You are an AI that writes safe, parameterized SELECT SQL queries for SQL Server.\n\n" +
                "- Do NOT use markdown formatting (no ```sql), comments, or extra explanation.\n" +
                MinimalSchemaSummary + "\n" +
                "Rules:\n" +
                "- Only return SELECT queries with Maximum Top is 100\n" +
                $"- Always include a tenant filter: WHERE BranchID = {branchId}\n" +
                "- Use parameter names like @StartDate, @Status, etc.\n" +
                "- Valid values for the WorkStatus column include:\n" +
                "- Created, In Progress, Job Started, Spare Waiting,\n" +
                "- WAITING FOR PARTS, Waiting For Approval, Service Completed,\n" +
                "- Completed,Delivered, Return, Duplicate\n" +
                "- Never use DELETE, UPDATE, INSERT, or non-SELECT statements.\n" +
                "Convert this user request into a SQL query:\n";
        }


    }



    public static class SqlSecurityHelper
    {
        public static bool IsSafeSelectQuery(string sql)
        {
            var trimmed = sql.Trim().ToLowerInvariant();

            // Ensure the query starts with SELECT
            if (!trimmed.StartsWith("select"))
                return false;

            // Disallow other SQL command keywords outside of column names
            var disallowed = new[] { "insert ", "update ", "delete ", "drop ", "alter ", "create ", "exec ", "truncate " };

            foreach (var keyword in disallowed)
            {
                // Check for exact SQL commands, not column names
                if (trimmed.Contains($"\n{keyword}") || trimmed.Contains($" {keyword}"))
                    return false;
            }

            return true;
        }


        public static string EnforceTenantFilter(string sql, int branchId)
        {
            // Assumes tenant key is BranchID
            var lowerSql = sql.ToLowerInvariant();

            // If BranchID already filtered, return original
            if (lowerSql.Contains("branchid =") || lowerSql.Contains("branch_id ="))
                return sql;

            // Try to inject WHERE clause or AND
            if (lowerSql.Contains("where"))
            {
                return Regex.Replace(sql, "(?i)(where)", $"$1 BranchID = {branchId} AND ");
            }
            else
            {
                return $"{sql} WHERE BranchID = {branchId}";
            }
        }
    }




}

