using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MunicipalServicesApp.Models;
using System.ComponentModel;
using DocumentFormat.OpenXml.Bibliography;
using Issue = MunicipalServicesApp.Models.Issue;


namespace MunicipalServicesApp
{
    public static class AppState
    {
        // In‑memory store for reported issues
        public static readonly List<Issue> Issues = new List<Issue>();


        // Predefined categories for consistency across forms
        public static readonly string[] IssueCategories = new[]
        {
"Sanitation",
"Roads",
"Utilities",
"Parks & Recreation",
"Public Safety",
"Other"
};
    }
}
