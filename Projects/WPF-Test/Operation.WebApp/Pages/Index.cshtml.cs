using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Operation.Addition;
using Operation.Base.Interfaces;
using Operation.Division;
using Operation.Multiplication;
using Operation.Subtraction;

namespace Operation.WebApp.Pages
{
    public class IndexModel : PageModel
    {
        private readonly ILogger<IndexModel> _logger;

        [BindProperty]
        public string selectedOperation { get; set; }
        public SelectList OperationList { get; set; }
        public SelectList OperationList2 { get; set; }

        public double X { get; set; }
        public double Y { get; set; }
        public double Result { get; set; }

        private readonly IOperator opAdditor;
        private readonly IOperator opSubtraction;
        private readonly IOperator opDivsion;
        private readonly IOperator opMultiplication;



        public IndexModel(ILogger<IndexModel> logger)
        {
            _logger = logger;

            opAdditor = new Additor();
            opSubtraction = new Subtractor();
            opDivsion = new Dividor();
            opMultiplication = new Multiplier();
        }

        public void OnPost()
        {
            selectedOperation = Request.Form["selectedOperation"];
            X = Convert.ToDouble(Request.Form["X"]);
            Y = Convert.ToDouble(Request.Form["Y"]);

            IOperator op = selectedOperation switch
            {
                "+" => opAdditor,
                "-" => opSubtraction,
                "*" => opMultiplication,
                "/" => opDivsion,
                _ => null
            };

            Result = op?.Operate(X, Y) ?? 0;
        }
    }
}