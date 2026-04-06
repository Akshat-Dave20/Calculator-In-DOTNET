namespace Calcy;

partial class Form1
{
    private System.ComponentModel.IContainer components = null;

    private TextBox textBoxResult;
    private Label labelCurrentOperation;
    
    private Button buttonZero;
    private Button buttonOne;
    private Button buttonTwo;
    private Button buttonThree;
    private Button buttonFour;
    private Button buttonFive;
    private Button buttonSix;
    private Button buttonSeven;
    private Button buttonEight;
    private Button buttonNine;
    
    private Button buttonDot;
    private Button buttonAdd;
    private Button buttonSub;
    private Button buttonMul;
    private Button buttonDiv;
    private Button buttonEq;
    private Button buttonClear;
    private Button buttonClearEntry;
    private Button buttonDel;

    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
        {
            components.Dispose();
        }
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        this.textBoxResult = new TextBox();
        this.labelCurrentOperation = new Label();
        
        this.buttonZero = new Button();
        this.buttonOne = new Button();
        this.buttonTwo = new Button();
        this.buttonThree = new Button();
        this.buttonFour = new Button();
        this.buttonFive = new Button();
        this.buttonSix = new Button();
        this.buttonSeven = new Button();
        this.buttonEight = new Button();
        this.buttonNine = new Button();
        
        this.buttonDot = new Button();
        this.buttonAdd = new Button();
        this.buttonSub = new Button();
        this.buttonMul = new Button();
        this.buttonDiv = new Button();
        this.buttonEq = new Button();
        this.buttonClear = new Button();
        this.buttonClearEntry = new Button();
        this.buttonDel = new Button();

        this.SuspendLayout();

        // 
        // textBoxResult
        // 
        this.textBoxResult.Font = new Font("Segoe UI", 24F, FontStyle.Bold);
        this.textBoxResult.Location = new Point(12, 35);
        this.textBoxResult.Multiline = true;
        this.textBoxResult.Name = "textBoxResult";
        this.textBoxResult.ReadOnly = true;
        this.textBoxResult.Size = new Size(296, 50);
        this.textBoxResult.TabIndex = 0;
        this.textBoxResult.Text = "0";
        this.textBoxResult.TextAlign = HorizontalAlignment.Right;

        // 
        // labelCurrentOperation
        // 
        this.labelCurrentOperation.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
        this.labelCurrentOperation.ForeColor = SystemColors.ControlDarkDark;
        this.labelCurrentOperation.Location = new Point(12, 9);
        this.labelCurrentOperation.Name = "labelCurrentOperation";
        this.labelCurrentOperation.Size = new Size(296, 23);
        this.labelCurrentOperation.TabIndex = 1;
        this.labelCurrentOperation.TextAlign = ContentAlignment.MiddleRight;

        Font buttonFont = new Font("Segoe UI", 14F, FontStyle.Bold);
        Size buttonSize = new Size(68, 55);

        // Row 1
        this.buttonClear.Text = "C";
        this.buttonClear.Name = "buttonClear";
        this.buttonClear.Location = new Point(12, 100);
        this.buttonClear.Size = buttonSize;
        this.buttonClear.Font = buttonFont;
        this.buttonClear.Click += new EventHandler(this.ButtonClear_Click);
        this.Controls.Add(this.buttonClear);

        this.buttonClearEntry.Text = "CE";
        this.buttonClearEntry.Name = "buttonClearEntry";
        this.buttonClearEntry.Location = new Point(88, 100);
        this.buttonClearEntry.Size = buttonSize;
        this.buttonClearEntry.Font = buttonFont;
        this.buttonClearEntry.Click += new EventHandler(this.ButtonClearEntry_Click);
        this.Controls.Add(this.buttonClearEntry);

        this.buttonDel.Text = "Del";
        this.buttonDel.Name = "buttonDel";
        this.buttonDel.Location = new Point(164, 100);
        this.buttonDel.Size = buttonSize;
        this.buttonDel.Font = buttonFont;
        this.buttonDel.Click += new EventHandler(this.ButtonDel_Click);
        this.Controls.Add(this.buttonDel);

        this.buttonDiv.Text = "/";
        this.buttonDiv.Name = "buttonDiv";
        this.buttonDiv.Location = new Point(240, 100);
        this.buttonDiv.Size = buttonSize;
        this.buttonDiv.Font = buttonFont;
        this.buttonDiv.Click += new EventHandler(this.Operator_Click);
        this.Controls.Add(this.buttonDiv);

        // Row 2
        this.buttonSeven.Text = "7";
        this.buttonSeven.Name = "buttonSeven";
        this.buttonSeven.Location = new Point(12, 163);
        this.buttonSeven.Size = buttonSize;
        this.buttonSeven.Font = buttonFont;
        this.buttonSeven.Click += new EventHandler(this.Button_Click);
        this.Controls.Add(this.buttonSeven);

        this.buttonEight.Text = "8";
        this.buttonEight.Name = "buttonEight";
        this.buttonEight.Location = new Point(88, 163);
        this.buttonEight.Size = buttonSize;
        this.buttonEight.Font = buttonFont;
        this.buttonEight.Click += new EventHandler(this.Button_Click);
        this.Controls.Add(this.buttonEight);

        this.buttonNine.Text = "9";
        this.buttonNine.Name = "buttonNine";
        this.buttonNine.Location = new Point(164, 163);
        this.buttonNine.Size = buttonSize;
        this.buttonNine.Font = buttonFont;
        this.buttonNine.Click += new EventHandler(this.Button_Click);
        this.Controls.Add(this.buttonNine);

        this.buttonMul.Text = "*";
        this.buttonMul.Name = "buttonMul";
        this.buttonMul.Location = new Point(240, 163);
        this.buttonMul.Size = buttonSize;
        this.buttonMul.Font = buttonFont;
        this.buttonMul.Click += new EventHandler(this.Operator_Click);
        this.Controls.Add(this.buttonMul);

        // Row 3
        this.buttonFour.Text = "4";
        this.buttonFour.Name = "buttonFour";
        this.buttonFour.Location = new Point(12, 226);
        this.buttonFour.Size = buttonSize;
        this.buttonFour.Font = buttonFont;
        this.buttonFour.Click += new EventHandler(this.Button_Click);
        this.Controls.Add(this.buttonFour);

        this.buttonFive.Text = "5";
        this.buttonFive.Name = "buttonFive";
        this.buttonFive.Location = new Point(88, 226);
        this.buttonFive.Size = buttonSize;
        this.buttonFive.Font = buttonFont;
        this.buttonFive.Click += new EventHandler(this.Button_Click);
        this.Controls.Add(this.buttonFive);

        this.buttonSix.Text = "6";
        this.buttonSix.Name = "buttonSix";
        this.buttonSix.Location = new Point(164, 226);
        this.buttonSix.Size = buttonSize;
        this.buttonSix.Font = buttonFont;
        this.buttonSix.Click += new EventHandler(this.Button_Click);
        this.Controls.Add(this.buttonSix);

        this.buttonSub.Text = "-";
        this.buttonSub.Name = "buttonSub";
        this.buttonSub.Location = new Point(240, 226);
        this.buttonSub.Size = buttonSize;
        this.buttonSub.Font = buttonFont;
        this.buttonSub.Click += new EventHandler(this.Operator_Click);
        this.Controls.Add(this.buttonSub);

        // Row 4
        this.buttonOne.Text = "1";
        this.buttonOne.Name = "buttonOne";
        this.buttonOne.Location = new Point(12, 289);
        this.buttonOne.Size = buttonSize;
        this.buttonOne.Font = buttonFont;
        this.buttonOne.Click += new EventHandler(this.Button_Click);
        this.Controls.Add(this.buttonOne);

        this.buttonTwo.Text = "2";
        this.buttonTwo.Name = "buttonTwo";
        this.buttonTwo.Location = new Point(88, 289);
        this.buttonTwo.Size = buttonSize;
        this.buttonTwo.Font = buttonFont;
        this.buttonTwo.Click += new EventHandler(this.Button_Click);
        this.Controls.Add(this.buttonTwo);

        this.buttonThree.Text = "3";
        this.buttonThree.Name = "buttonThree";
        this.buttonThree.Location = new Point(164, 289);
        this.buttonThree.Size = buttonSize;
        this.buttonThree.Font = buttonFont;
        this.buttonThree.Click += new EventHandler(this.Button_Click);
        this.Controls.Add(this.buttonThree);

        this.buttonAdd.Text = "+";
        this.buttonAdd.Name = "buttonAdd";
        this.buttonAdd.Location = new Point(240, 289);
        this.buttonAdd.Size = buttonSize;
        this.buttonAdd.Font = buttonFont;
        this.buttonAdd.Click += new EventHandler(this.Operator_Click);
        this.Controls.Add(this.buttonAdd);

        // Row 5
        this.buttonZero.Text = "0";
        this.buttonZero.Name = "buttonZero";
        this.buttonZero.Location = new Point(12, 352);
        this.buttonZero.Size = new Size(144, 55);
        this.buttonZero.Font = buttonFont;
        this.buttonZero.Click += new EventHandler(this.Button_Click);
        this.Controls.Add(this.buttonZero);

        this.buttonDot.Text = ".";
        this.buttonDot.Name = "buttonDot";
        this.buttonDot.Location = new Point(164, 352);
        this.buttonDot.Size = buttonSize;
        this.buttonDot.Font = buttonFont;
        this.buttonDot.Click += new EventHandler(this.Button_Click);
        this.Controls.Add(this.buttonDot);

        this.buttonEq.Text = "=";
        this.buttonEq.Name = "buttonEq";
        this.buttonEq.Location = new Point(240, 352);
        this.buttonEq.Size = buttonSize;
        this.buttonEq.Font = buttonFont;
        this.buttonEq.Click += new EventHandler(this.ButtonEq_Click);
        this.Controls.Add(this.buttonEq);

        // 
        // Form1
        // 
        this.AutoScaleDimensions = new SizeF(7F, 15F);
        this.AutoScaleMode = AutoScaleMode.Font;
        this.ClientSize = new Size(320, 420);
        this.Controls.Add(this.labelCurrentOperation);
        this.Controls.Add(this.textBoxResult);
        this.FormBorderStyle = FormBorderStyle.FixedSingle;
        this.MaximizeBox = false;
        this.Name = "Form1";
        this.StartPosition = FormStartPosition.CenterScreen;
        this.Text = "Calculator";
        
        this.ResumeLayout(false);
        this.PerformLayout();
    }
}
