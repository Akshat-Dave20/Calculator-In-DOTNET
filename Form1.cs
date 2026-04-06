namespace Calcy;

public partial class Form1 : Form
{
    private double resultValue = 0;
    private string operationPerformed = "";
    private bool isOperationPerformed = false;

    public Form1()
    {
        InitializeComponent();
    }

    private void Button_Click(object sender, EventArgs e)
    {
        if (textBoxResult.Text == "0" || isOperationPerformed)
        {
            textBoxResult.Clear();
        }

        isOperationPerformed = false;
        Button button = (Button)sender;
        
        if (button.Text == ".")
        {
            if (!textBoxResult.Text.Contains("."))
            {
                textBoxResult.Text += button.Text;
            }
        }
        else
        {
            textBoxResult.Text += button.Text;
        }
    }

    private void Operator_Click(object sender, EventArgs e)
    {
        Button button = (Button)sender;

        if (resultValue != 0)
        {
            buttonEq.PerformClick();
            operationPerformed = button.Text;
            labelCurrentOperation.Text = resultValue + " " + operationPerformed;
            isOperationPerformed = true;
        }
        else
        {
            operationPerformed = button.Text;
            resultValue = double.Parse(textBoxResult.Text);
            labelCurrentOperation.Text = resultValue + " " + operationPerformed;
            isOperationPerformed = true;
        }
    }

    private void ButtonClearEntry_Click(object sender, EventArgs e)
    {
        textBoxResult.Text = "0";
    }

    private void ButtonClear_Click(object sender, EventArgs e)
    {
        textBoxResult.Text = "0";
        resultValue = 0;
        operationPerformed = "";
        labelCurrentOperation.Text = "";
    }

    private void ButtonEq_Click(object sender, EventArgs e)
    {
        if (double.TryParse(textBoxResult.Text, out double currentValue))
        {
            switch (operationPerformed)
            {
                case "+":
                    textBoxResult.Text = (resultValue + currentValue).ToString();
                    break;
                case "-":
                    textBoxResult.Text = (resultValue - currentValue).ToString();
                    break;
                case "*":
                    textBoxResult.Text = (resultValue * currentValue).ToString();
                    break;
                case "/":
                    if (currentValue != 0)
                    {
                        textBoxResult.Text = (resultValue / currentValue).ToString();
                    }
                    else
                    {
                        textBoxResult.Text = "Cannot divide by zero";
                    }
                    break;
                default:
                    break;
            }

            resultValue = double.TryParse(textBoxResult.Text, out double res) ? res : 0;
        }
        
        operationPerformed = "";
        labelCurrentOperation.Text = "";
        isOperationPerformed = true;
    }

    private void ButtonDel_Click(object sender, EventArgs e)
    {
        if (textBoxResult.Text.Length > 0 && textBoxResult.Text != "Cannot divide by zero")
        {
            textBoxResult.Text = textBoxResult.Text.Remove(textBoxResult.Text.Length - 1, 1);
        }
        
        if (textBoxResult.Text == "")
        {
            textBoxResult.Text = "0";
        }
    }
}
