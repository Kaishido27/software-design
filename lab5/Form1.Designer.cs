namespace lab5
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
            txtAuthorName = new TextBox();
            txtBookTitle = new TextBox();
            listBoxBooks = new ListBox();
            btnAddBook = new Button();
            btnShowBooks = new Button();
            btnUpdateBook = new Button();
            txtBookID = new TextBox();
            btnDeleteBook = new Button();
            btnSearchAuthor = new Button();
            SuspendLayout();
            // 
            // txtAuthorName
            // 
            txtAuthorName.Location = new Point(12, 95);
            txtAuthorName.Name = "txtAuthorName";
            txtAuthorName.PlaceholderText = "Author Name";
            txtAuthorName.Size = new Size(312, 27);
            txtAuthorName.TabIndex = 0;
            // 
            // txtBookTitle
            // 
            txtBookTitle.Location = new Point(12, 137);
            txtBookTitle.Name = "txtBookTitle";
            txtBookTitle.PlaceholderText = "Book Name";
            txtBookTitle.Size = new Size(312, 27);
            txtBookTitle.TabIndex = 1;
            // 
            // listBoxBooks
            // 
            listBoxBooks.BackColor = Color.Bisque;
            listBoxBooks.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            listBoxBooks.FormattingEnabled = true;
            listBoxBooks.Location = new Point(380, 33);
            listBoxBooks.Name = "listBoxBooks";
            listBoxBooks.Size = new Size(420, 344);
            listBoxBooks.TabIndex = 2;
            // 
            // btnAddBook
            // 
            btnAddBook.BackColor = Color.DarkGoldenrod;
            btnAddBook.FlatStyle = FlatStyle.Popup;
            btnAddBook.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnAddBook.Location = new Point(30, 195);
            btnAddBook.Name = "btnAddBook";
            btnAddBook.Size = new Size(123, 62);
            btnAddBook.TabIndex = 3;
            btnAddBook.Text = "ADD";
            btnAddBook.UseVisualStyleBackColor = false;
            btnAddBook.Click += btnAddBook_Click_1;
            // 
            // btnShowBooks
            // 
            btnShowBooks.BackColor = Color.DarkGoldenrod;
            btnShowBooks.FlatStyle = FlatStyle.Popup;
            btnShowBooks.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnShowBooks.Location = new Point(176, 195);
            btnShowBooks.Name = "btnShowBooks";
            btnShowBooks.Size = new Size(123, 62);
            btnShowBooks.TabIndex = 4;
            btnShowBooks.Text = "SHOW";
            btnShowBooks.UseVisualStyleBackColor = false;
            btnShowBooks.Click += btnShowBooks_Click;
            // 
            // btnUpdateBook
            // 
            btnUpdateBook.BackColor = Color.DarkGoldenrod;
            btnUpdateBook.FlatStyle = FlatStyle.Popup;
            btnUpdateBook.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnUpdateBook.Location = new Point(30, 282);
            btnUpdateBook.Name = "btnUpdateBook";
            btnUpdateBook.Size = new Size(123, 62);
            btnUpdateBook.TabIndex = 5;
            btnUpdateBook.Text = "UPDATE";
            btnUpdateBook.UseVisualStyleBackColor = false;
            btnUpdateBook.Click += btnUpdateBook_Click;
            // 
            // txtBookID
            // 
            txtBookID.Location = new Point(12, 53);
            txtBookID.Name = "txtBookID";
            txtBookID.PlaceholderText = "Book ID";
            txtBookID.Size = new Size(312, 27);
            txtBookID.TabIndex = 6;
            // 
            // btnDeleteBook
            // 
            btnDeleteBook.BackColor = Color.DarkGoldenrod;
            btnDeleteBook.FlatStyle = FlatStyle.Popup;
            btnDeleteBook.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnDeleteBook.Location = new Point(176, 282);
            btnDeleteBook.Name = "btnDeleteBook";
            btnDeleteBook.Size = new Size(123, 62);
            btnDeleteBook.TabIndex = 7;
            btnDeleteBook.Text = "DELETE";
            btnDeleteBook.UseVisualStyleBackColor = false;
            btnDeleteBook.Click += btnDeleteBook_Click;
            // 
            // btnSearchAuthor
            // 
            btnSearchAuthor.BackColor = Color.DarkGoldenrod;
            btnSearchAuthor.FlatStyle = FlatStyle.Popup;
            btnSearchAuthor.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnSearchAuthor.Location = new Point(114, 364);
            btnSearchAuthor.Name = "btnSearchAuthor";
            btnSearchAuthor.Size = new Size(123, 62);
            btnSearchAuthor.TabIndex = 8;
            btnSearchAuthor.Text = "SEARCH BY AUTHOR";
            btnSearchAuthor.UseVisualStyleBackColor = false;
            btnSearchAuthor.Click += btnSearchAuthor_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(860, 611);
            Controls.Add(btnSearchAuthor);
            Controls.Add(btnDeleteBook);
            Controls.Add(txtBookID);
            Controls.Add(btnUpdateBook);
            Controls.Add(btnShowBooks);
            Controls.Add(btnAddBook);
            Controls.Add(listBoxBooks);
            Controls.Add(txtBookTitle);
            Controls.Add(txtAuthorName);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtAuthorName;
        private TextBox txtBookTitle;
        private ListBox listBoxBooks;
        private Button btnAddBook;
        private Button btnShowBooks;
        private Button btnUpdateBook;
        private TextBox txtBookID;
        private Button btnDeleteBook;
        private Button btnSearchAuthor;
    }
}
