namespace WinFormsApp3
{
    partial class Form1
    {
    
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            textBoxNumber = new TextBox();
            buttonCalculate = new Button();
            progressBar1 = new ProgressBar();
            textBoxResult = new TextBox();
            SuspendLayout();
            // 
            // textBoxNumber
            // 
            textBoxNumber.Location = new Point(96, 27);
            textBoxNumber.Name = "textBoxNumber";
            textBoxNumber.Size = new Size(558, 23);
            textBoxNumber.TabIndex = 0;
            textBoxNumber.TextChanged += textBoxNumber_TextChanged;
            // 
            // buttonCalculate
            // 
            buttonCalculate.Location = new Point(96, 79);
            buttonCalculate.Name = "buttonCalculate";
            buttonCalculate.Size = new Size(85, 23);
            buttonCalculate.TabIndex = 1;
            buttonCalculate.Text = "Вычислить";
            buttonCalculate.UseVisualStyleBackColor = true;
            buttonCalculate.Click += buttonCalculate_Click;
            // 
            // progressBar1
            // 
            progressBar1.Location = new Point(96, 131);
            progressBar1.Name = "progressBar1";
            progressBar1.Size = new Size(558, 23);
            progressBar1.TabIndex = 2;
            // 
            // textBoxResult
            // 
            textBoxResult.Location = new Point(96, 186);
            textBoxResult.Name = "textBoxResult";
            textBoxResult.ReadOnly = true;
            textBoxResult.Size = new Size(558, 23);
            textBoxResult.TabIndex = 3;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(textBoxResult);
            Controls.Add(progressBar1);
            Controls.Add(buttonCalculate);
            Controls.Add(textBoxNumber);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox textBoxNumber;
        private Button buttonCalculate;
        private ProgressBar progressBar1;
        private TextBox textBoxResult;



    }
}
