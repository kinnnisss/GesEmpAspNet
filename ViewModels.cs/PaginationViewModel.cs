using System.Collections.Generic;

namespace GesEmpAspNet.ViewModels
{
    public class PaginationViewModel
    {
        public int NbrePage { get; set; }
        public int PageEncours { get; set; }

        
        public string ActionName { get; set; } = string.Empty;

        
        public string? ControllerName { get; set; }

        public IDictionary<string, string?> QueryParams { get; set; }
            = new Dictionary<string, string?>();
    }
}
