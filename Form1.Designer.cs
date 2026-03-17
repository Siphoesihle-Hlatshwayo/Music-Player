namespace Music_Player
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
            listSongs = new System.Windows.Forms.ListBox();
            btnAddSongs = new Button();
            btnPrevious = new Button();
            btnPlay = new Button();
            btnPause = new Button();
            btnNext = new Button();
            btnStop = new Button();
            lblNowPlaying = new Label();
            SuspendLayout();
            // 
            // listSongs
            // 
            listSongs.FormattingEnabled = true;
            listSongs.Location = new Point(146, 138);
            listSongs.Name = "listSongs";
            listSongs.Size = new Size(150, 104);
            listSongs.TabIndex = 0;
            // 
            // btnAddSongs
            // 
            btnAddSongs.Location = new Point(25, 62);
            btnAddSongs.Name = "btnAddSongs";
            btnAddSongs.Size = new Size(94, 29);
            btnAddSongs.TabIndex = 1;
            btnAddSongs.Text = "btnAddSongs";
            btnAddSongs.UseVisualStyleBackColor = true;
            btnAddSongs.Click += btnAddSongs_Click;
            // 
            // btnPrevious
            // 
            btnPrevious.Location = new Point(25, 322);
            btnPrevious.Name = "btnPrevious";
            btnPrevious.Size = new Size(80, 29);
            btnPrevious.TabIndex = 2;
            btnPrevious.Text = "btnPrevious";
            btnPrevious.UseVisualStyleBackColor = true;
            // 
            // btnPlay
            // 
            btnPlay.Location = new Point(111, 322);
            btnPlay.Name = "btnPlay";
            btnPlay.Size = new Size(72, 29);
            btnPlay.TabIndex = 3;
            btnPlay.Text = "btnPlay";
            btnPlay.UseVisualStyleBackColor = true;
            btnPlay.Click += btnPlay_Click;
            // 
            // btnPause
            // 
            btnPause.Location = new Point(189, 322);
            btnPause.Name = "btnPause";
            btnPause.Size = new Size(69, 29);
            btnPause.TabIndex = 4;
            btnPause.Text = "btnPause";
            btnPause.UseVisualStyleBackColor = true;
            btnPause.Click += btnPause_Click;
            // 
            // btnNext
            // 
            btnNext.Location = new Point(264, 322);
            btnNext.Name = "btnNext";
            btnNext.Size = new Size(70, 29);
            btnNext.TabIndex = 5;
            btnNext.Text = "btnNext";
            btnNext.UseVisualStyleBackColor = true;
            // 
            // btnStop
            // 
            btnStop.Location = new Point(340, 322);
            btnStop.Name = "btnStop";
            btnStop.Size = new Size(79, 29);
            btnStop.TabIndex = 6;
            btnStop.Text = "btnStop";
            btnStop.UseVisualStyleBackColor = true;
            btnStop.Click += btnStop_Click;
            // 
            // lblNowPlaying
            // 
            lblNowPlaying.AutoSize = true;
            lblNowPlaying.Location = new Point(189, 274);
            lblNowPlaying.Name = "lblNowPlaying";
            lblNowPlaying.Size = new Size(105, 20);
            lblNowPlaying.TabIndex = 7;
            lblNowPlaying.Text = "lblNowPlaying";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(lblNowPlaying);
            Controls.Add(btnStop);
            Controls.Add(btnNext);
            Controls.Add(btnPause);
            Controls.Add(btnPlay);
            Controls.Add(btnPrevious);
            Controls.Add(btnAddSongs);
            Controls.Add(listSongs);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private System.Windows.Forms.ListBox listSongs;
        private Button btnAddSongs;
        private Button btnPrevious;
        private Button btnPlay;
        private Button btnPause;
        private Button btnNext;
        private Button btnStop;
        private Label lblNowPlaying;
    }
}
