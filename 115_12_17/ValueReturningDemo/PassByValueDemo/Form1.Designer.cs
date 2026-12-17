namespace PassByValueDemo
{
    partial class Form1
    {
        private Label labelOriginalValue;
        private TextBox textBoxOriginalValue;
        private Label labelModifiedValue;
        private Label labelModifiedValueOutput;
        private Button buttonStart;
        private Label labelModifyingValue;
        private Label labelModifyingValueContent;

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
            labelOriginalValue = new Label();
            textBoxOriginalValue = new TextBox();
            labelModifiedValue = new Label();
            labelModifiedValueOutput = new Label();
            buttonStart = new Button();
            labelModifyingValue = new Label();
            labelModifyingValueContent = new Label();
            SuspendLayout();
            // 
            // labelOriginalValue
            // 
            labelOriginalValue.AutoSize = true;
            labelOriginalValue.Location = new Point(60, 65);
            labelOriginalValue.Name = "labelOriginalValue";
            labelOriginalValue.Size = new Size(100, 23);
            labelOriginalValue.TabIndex = 0;
            labelOriginalValue.Text = "原本的值：";
            // 
            // textBoxOriginalValue
            // 
            textBoxOriginalValue.Location = new Point(180, 62);
            textBoxOriginalValue.Name = "textBoxOriginalValue";
            textBoxOriginalValue.Size = new Size(300, 30);
            textBoxOriginalValue.TabIndex = 1;
            // 
            // labelModifiedValue
            // 
            labelModifiedValue.AutoSize = true;
            labelModifiedValue.Location = new Point(42, 152);
            labelModifiedValue.Name = "labelModifiedValue";
            labelModifiedValue.Size = new Size(136, 23);
            labelModifiedValue.TabIndex = 2;
            labelModifiedValue.Text = "修改過後的值：";
            // 
            // labelModifiedValueOutput
            // 
            labelModifiedValueOutput.BorderStyle = BorderStyle.FixedSingle;
            labelModifiedValueOutput.Location = new Point(180, 152);
            labelModifiedValueOutput.Name = "labelModifiedValueOutput";
            labelModifiedValueOutput.Size = new Size(300, 27);
            labelModifiedValueOutput.TabIndex = 3;
            // 
            // buttonStart
            // 
            buttonStart.Location = new Point(210, 209);
            buttonStart.Name = "buttonStart";
            buttonStart.Size = new Size(100, 35);
            buttonStart.TabIndex = 4;
            buttonStart.Text = "開始";
            buttonStart.UseVisualStyleBackColor = true;
            buttonStart.Click += buttonStart_Click;
            // 
            // labelModifyingValue
            // 
            labelModifyingValue.AutoSize = true;
            labelModifyingValue.Location = new Point(42, 110);
            labelModifyingValue.Name = "labelModifyingValue";
            labelModifyingValue.Size = new Size(118, 23);
            labelModifyingValue.TabIndex = 5;
            labelModifyingValue.Text = "修改中的值：";
            // 
            // labelModifyingValueContent
            // 
            labelModifyingValueContent.BorderStyle = BorderStyle.FixedSingle;
            labelModifyingValueContent.Location = new Point(180, 109);
            labelModifyingValueContent.Name = "labelModifyingValueContent";
            labelModifyingValueContent.Size = new Size(300, 27);
            labelModifyingValueContent.TabIndex = 6;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(11F, 23F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(560, 281);
            Controls.Add(labelModifyingValueContent);
            Controls.Add(labelModifyingValue);
            Controls.Add(buttonStart);
            Controls.Add(labelModifiedValueOutput);
            Controls.Add(labelModifiedValue);
            Controls.Add(textBoxOriginalValue);
            Controls.Add(labelOriginalValue);
            Name = "Form1";
            Text = "傳值示範";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
    }
}
