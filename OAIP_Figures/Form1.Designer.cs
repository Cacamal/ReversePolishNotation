namespace OAIP_Figures
{
    partial class Form1
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            pictureBox1 = new PictureBox();
            textBoxCommand = new TextBox();
            History = new ListBox();
            buttonDelete = new Button();
            buttonCreate = new Button();
            buttonMoveTo = new Button();
            bindingSource1 = new BindingSource(components);
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)bindingSource1).BeginInit();
            SuspendLayout();
            // 
            // pictureBox1
            // 
            pictureBox1.Location = new Point(12, 12);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(400, 400);
            pictureBox1.TabIndex = 0;
            pictureBox1.TabStop = false;
            // 
            // textBoxCommand
            // 
            textBoxCommand.Location = new Point(448, 46);
            textBoxCommand.Name = "textBoxCommand";
            textBoxCommand.Size = new Size(253, 27);
            textBoxCommand.TabIndex = 1;
            textBoxCommand.KeyDown += textBoxCommand_KeyDown;
            // 
            // History
            // 
            History.FormattingEnabled = true;
            History.Location = new Point(448, 128);
            History.Name = "History";
            History.Size = new Size(253, 284);
            History.TabIndex = 2;
            // 
            // buttonDelete
            // 
            buttonDelete.Location = new Point(707, 85);
            buttonDelete.Name = "buttonDelete";
            buttonDelete.Size = new Size(113, 29);
            buttonDelete.TabIndex = 3;
            buttonDelete.Text = "удалить";
            buttonDelete.UseVisualStyleBackColor = true;
            buttonDelete.Click += buttonDelete_Click;
            // 
            // buttonCreate
            // 
            buttonCreate.Location = new Point(707, 140);
            buttonCreate.Name = "buttonCreate";
            buttonCreate.Size = new Size(113, 29);
            buttonCreate.TabIndex = 4;
            buttonCreate.Text = "Создать";
            buttonCreate.UseVisualStyleBackColor = true;
            buttonCreate.Click += buttonCreate_Click;
            // 
            // buttonMoveTo
            // 
            buttonMoveTo.Location = new Point(707, 194);
            buttonMoveTo.Name = "buttonMoveTo";
            buttonMoveTo.Size = new Size(113, 29);
            buttonMoveTo.TabIndex = 5;
            buttonMoveTo.Text = "Переместить";
            buttonMoveTo.UseVisualStyleBackColor = true;
            buttonMoveTo.Click += buttonMoveTo_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(822, 424);
            Controls.Add(buttonMoveTo);
            Controls.Add(buttonCreate);
            Controls.Add(buttonDelete);
            Controls.Add(History);
            Controls.Add(textBoxCommand);
            Controls.Add(pictureBox1);
            Name = "Form1";
            Text = "Form1";
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ((System.ComponentModel.ISupportInitialize)bindingSource1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private PictureBox pictureBox1;
        private TextBox textBoxCommand;
        private ListBox History;
        private Button buttonDelete;
        private Button buttonCreate;
        private Button buttonMoveTo;
        private BindingSource bindingSource1;
    }
}