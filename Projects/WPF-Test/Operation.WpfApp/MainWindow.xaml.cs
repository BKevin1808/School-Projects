using Operation.Addition;
using Operation.Base.Interfaces;
using Operation.Division;
using Operation.Multiplication;
using Operation.Subtraction;
using System.Windows;
using System.Windows.Controls;


namespace Operation.WpfApp
{
    public partial class MainWindow : Window
    {
        private readonly IOperator opAdditor;
        private readonly IOperator opSubtration;
        private readonly IOperator opDivsion;
        private readonly IOperator opMultiplication;

        private double x;
        private double y;

        public MainWindow()
        {
            opAdditor = new Additor();
            opSubtration = new Subtractor();
            opDivsion = new Dividor();
            opMultiplication = new Multiplier();

            InitializeComponent();
        }

        public void UpdateResult()
        {
            if (!double.TryParse(TextBox_x.Text, out x) || !double.TryParse(TextBox_y.Text, out y))
            {
                TextBox_E.Text = "Ungültig";
                return;
            }

            var operation = CB_Operations.SelectedValue?.ToString();
            switch (operation)
            {
                case "+":
                    TextBox_E.Text = opAdditor.Operate(x, y).ToString();
                    break;
                case "-":
                    TextBox_E.Text = opSubtration.Operate(x, y).ToString();
                    break;
                case "*":
                    TextBox_E.Text = opMultiplication.Operate(x, y).ToString();
                    break;
                case "/":
                    if (y == 0)
                        TextBox_E.Text = "Div durch 0!";
                    else
                        TextBox_E.Text = opDivsion.Operate(x, y).ToString();
                    break;
                default:
                    TextBox_E.Text = "Ungültig";
                    break;
            }
        }

        private void TextBox_y_TextChanged(object sender, TextChangedEventArgs e)
        {
            UpdateResult();
        }

        private void TextBox_x_TextChanged(object sender, TextChangedEventArgs e)
        {
            UpdateResult();
        }

        private void CB_Operations_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            UpdateResult();
        }
    }
}