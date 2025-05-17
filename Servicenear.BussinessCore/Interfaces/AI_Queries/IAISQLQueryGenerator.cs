using System;
using System.Threading.Tasks;

namespace Servicenear.BussinessCore.Interfaces.AI_Queries
{
    public interface IAISQLQueryGenerator
    {
        Task<string> GenerateSqlAsync(string userInput,int branchId);
        //Task<string> GenerateSqlAsync(string userInput, string systemInstruction); // Optional: for custom system instructions
        //Task<string> GenerateSqlAsync(string userInput, string systemInstruction, string model); // Optional: for custom model
        //Task<string> GenerateSqlAsync(string userInput, string systemInstruction, string model, object generationConfig); // Optional: for custom generation config
    }
}
