using HashVerifier.App.Theming;

namespace HashVerifier.App
{
    partial class MainForm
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
            if (disposing)
            {
                components?.Dispose();
                _cts?.Dispose();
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
            components = new System.ComponentModel.Container();
            label_algorithm = new Label();
            comboBox_algorithm = new ThemedComboBox();
            label_language = new Label();
            comboBox_language = new ThemedComboBox();
            button_theme = new ThemedButton();
            toolTip = new ToolTip(components);
            card_generate = new Card();
            label_fileToHash = new ThemedLabel();
            frame_fileToHash = new InputFrame();
            textBox_fileToHash = new TextBox();
            button_browseHash = new ThemedButton();
            label_generatedHash = new ThemedLabel();
            frame_generatedHash = new InputFrame();
            textBox_generatedHash = new TextBox();
            button_copy = new ThemedButton();
            button_calculate = new ThemedButton();
            card_verify = new Card();
            label_fileToVerify = new ThemedLabel();
            frame_fileToVerify = new InputFrame();
            textBox_fileToVerify = new TextBox();
            button_browseVerify = new ThemedButton();
            label_expectedHash = new ThemedLabel();
            frame_expectedHash = new InputFrame();
            textBox_expectedHash = new TextBox();
            button_paste = new ThemedButton();
            button_verify = new ThemedButton();
            label_result = new ThemedLabel();
            progressBar = new ThemedProgressBar();
            button_cancel = new ThemedButton();
            button_clear = new ThemedButton();
            statusStrip = new ThemedStatusStrip();
            statusLabel = new ToolStripStatusLabel();
            updateLabel = new ThemedStatusLink();
            licensesLabel = new ThemedStatusLink();
            gitHubLabel = new ThemedStatusLink();
            card_generate.SuspendLayout();
            card_verify.SuspendLayout();
            statusStrip.SuspendLayout();
            SuspendLayout();
            //
            // label_algorithm
            //
            label_algorithm.AutoSize = true;
            label_algorithm.Location = new Point(16, 20);
            label_algorithm.Name = "label_algorithm";
            label_algorithm.TabIndex = 0;
            label_algorithm.Text = "Hash algorithm";
            //
            // comboBox_algorithm
            //
            comboBox_algorithm.Location = new Point(130, 14);
            comboBox_algorithm.MaxDropDownItems = 20;
            comboBox_algorithm.Name = "comboBox_algorithm";
            comboBox_algorithm.Size = new Size(150, 28);
            comboBox_algorithm.TabIndex = 1;
            comboBox_algorithm.SelectedIndexChanged += ComboBox_algorithm_SelectedIndexChanged;
            //
            // label_language
            //
            label_language.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            label_language.Location = new Point(438, 20);
            label_language.Name = "label_language";
            label_language.Size = new Size(140, 15);
            label_language.TabIndex = 2;
            label_language.Text = "Language";
            label_language.TextAlign = ContentAlignment.TopRight;
            //
            // comboBox_language
            //
            comboBox_language.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            comboBox_language.Location = new Point(586, 14);
            comboBox_language.Name = "comboBox_language";
            comboBox_language.Size = new Size(120, 28);
            comboBox_language.TabIndex = 3;
            comboBox_language.SelectedIndexChanged += ComboBox_language_SelectedIndexChanged;
            //
            // button_theme
            //
            button_theme.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            button_theme.Kind = ButtonKind.ThemeToggle;
            button_theme.Location = new Point(714, 14);
            button_theme.Name = "button_theme";
            button_theme.Size = new Size(30, 28);
            button_theme.TabIndex = 4;
            button_theme.Click += Button_theme_Click;
            //
            // card_generate
            //
            card_generate.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            card_generate.Controls.Add(label_fileToHash);
            card_generate.Controls.Add(frame_fileToHash);
            card_generate.Controls.Add(button_browseHash);
            card_generate.Controls.Add(label_generatedHash);
            card_generate.Controls.Add(frame_generatedHash);
            card_generate.Controls.Add(button_copy);
            card_generate.Controls.Add(button_calculate);
            card_generate.Location = new Point(16, 56);
            card_generate.Name = "card_generate";
            card_generate.Size = new Size(728, 202);
            card_generate.TabIndex = 5;
            card_generate.Text = "Generate hash";
            //
            // label_fileToHash
            //
            label_fileToHash.AutoSize = true;
            label_fileToHash.Location = new Point(13, 40);
            label_fileToHash.Name = "label_fileToHash";
            label_fileToHash.TabIndex = 0;
            label_fileToHash.Text = "File to hash";
            //
            // frame_fileToHash
            //
            frame_fileToHash.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            frame_fileToHash.Controls.Add(textBox_fileToHash);
            frame_fileToHash.Location = new Point(16, 60);
            frame_fileToHash.Name = "frame_fileToHash";
            frame_fileToHash.Size = new Size(576, 28);
            frame_fileToHash.TabIndex = 1;
            //
            // textBox_fileToHash
            //
            textBox_fileToHash.BorderStyle = BorderStyle.None;
            textBox_fileToHash.Name = "textBox_fileToHash";
            textBox_fileToHash.TabIndex = 0;
            //
            // button_browseHash
            //
            button_browseHash.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            button_browseHash.Location = new Point(602, 60);
            button_browseHash.Name = "button_browseHash";
            button_browseHash.Size = new Size(110, 28);
            button_browseHash.TabIndex = 2;
            button_browseHash.Text = "Browse…";
            button_browseHash.Click += Button_browseHash_Click;
            //
            // label_generatedHash
            //
            label_generatedHash.AutoSize = true;
            label_generatedHash.Location = new Point(13, 98);
            label_generatedHash.Name = "label_generatedHash";
            label_generatedHash.TabIndex = 3;
            label_generatedHash.Text = "Generated hash";
            //
            // frame_generatedHash
            //
            frame_generatedHash.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            frame_generatedHash.Controls.Add(textBox_generatedHash);
            frame_generatedHash.Location = new Point(16, 118);
            frame_generatedHash.Name = "frame_generatedHash";
            frame_generatedHash.Size = new Size(576, 28);
            frame_generatedHash.TabIndex = 4;
            //
            // textBox_generatedHash
            //
            textBox_generatedHash.BorderStyle = BorderStyle.None;
            textBox_generatedHash.Multiline = true;
            textBox_generatedHash.Name = "textBox_generatedHash";
            textBox_generatedHash.ReadOnly = true;
            textBox_generatedHash.TabIndex = 0;
            textBox_generatedHash.TextChanged += TextBox_generatedHash_LayoutChanged;
            textBox_generatedHash.Resize += TextBox_generatedHash_LayoutChanged;
            //
            // button_copy
            //
            button_copy.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            button_copy.Location = new Point(602, 118);
            button_copy.Name = "button_copy";
            button_copy.Size = new Size(110, 28);
            button_copy.TabIndex = 5;
            button_copy.Text = "Copy";
            button_copy.Click += Button_copy_Click;
            //
            // button_calculate
            //
            button_calculate.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            button_calculate.Location = new Point(602, 158);
            button_calculate.Kind = ButtonKind.Primary;
            button_calculate.Name = "button_calculate";
            button_calculate.Size = new Size(110, 30);
            button_calculate.TabIndex = 6;
            button_calculate.Text = "Calculate";
            button_calculate.Click += Button_calculate_Click;
            //
            // card_verify
            //
            card_verify.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            card_verify.Controls.Add(label_fileToVerify);
            card_verify.Controls.Add(frame_fileToVerify);
            card_verify.Controls.Add(button_browseVerify);
            card_verify.Controls.Add(label_expectedHash);
            card_verify.Controls.Add(frame_expectedHash);
            card_verify.Controls.Add(button_paste);
            card_verify.Controls.Add(button_verify);
            card_verify.Controls.Add(label_result);
            card_verify.Location = new Point(16, 270);
            card_verify.Name = "card_verify";
            card_verify.Size = new Size(728, 202);
            card_verify.TabIndex = 6;
            card_verify.Text = "Verify file";
            //
            // label_fileToVerify
            //
            label_fileToVerify.AutoSize = true;
            label_fileToVerify.Location = new Point(13, 40);
            label_fileToVerify.Name = "label_fileToVerify";
            label_fileToVerify.TabIndex = 0;
            label_fileToVerify.Text = "File to verify";
            //
            // frame_fileToVerify
            //
            frame_fileToVerify.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            frame_fileToVerify.Controls.Add(textBox_fileToVerify);
            frame_fileToVerify.Location = new Point(16, 60);
            frame_fileToVerify.Name = "frame_fileToVerify";
            frame_fileToVerify.Size = new Size(576, 28);
            frame_fileToVerify.TabIndex = 1;
            //
            // textBox_fileToVerify
            //
            textBox_fileToVerify.BorderStyle = BorderStyle.None;
            textBox_fileToVerify.Name = "textBox_fileToVerify";
            textBox_fileToVerify.TabIndex = 0;
            //
            // button_browseVerify
            //
            button_browseVerify.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            button_browseVerify.Location = new Point(602, 60);
            button_browseVerify.Name = "button_browseVerify";
            button_browseVerify.Size = new Size(110, 28);
            button_browseVerify.TabIndex = 2;
            button_browseVerify.Text = "Browse…";
            button_browseVerify.Click += Button_browseVerify_Click;
            //
            // label_expectedHash
            //
            label_expectedHash.AutoSize = true;
            label_expectedHash.Location = new Point(13, 98);
            label_expectedHash.Name = "label_expectedHash";
            label_expectedHash.TabIndex = 3;
            label_expectedHash.Text = "Expected hash";
            //
            // frame_expectedHash
            //
            frame_expectedHash.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            frame_expectedHash.Controls.Add(textBox_expectedHash);
            frame_expectedHash.Location = new Point(16, 118);
            frame_expectedHash.Name = "frame_expectedHash";
            frame_expectedHash.Size = new Size(576, 28);
            frame_expectedHash.TabIndex = 4;
            //
            // textBox_expectedHash
            //
            textBox_expectedHash.BorderStyle = BorderStyle.None;
            textBox_expectedHash.Name = "textBox_expectedHash";
            textBox_expectedHash.TabIndex = 0;
            textBox_expectedHash.TextChanged += TextBox_expectedHash_TextChanged;
            //
            // button_paste
            //
            button_paste.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            button_paste.Location = new Point(602, 118);
            button_paste.Name = "button_paste";
            button_paste.Size = new Size(110, 28);
            button_paste.TabIndex = 5;
            button_paste.Text = "Paste";
            button_paste.Click += Button_paste_Click;
            //
            // button_verify
            //
            button_verify.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            button_verify.Location = new Point(602, 158);
            button_verify.Kind = ButtonKind.Primary;
            button_verify.Name = "button_verify";
            button_verify.Size = new Size(110, 30);
            button_verify.TabIndex = 6;
            button_verify.Text = "Verify";
            button_verify.Click += Button_verify_Click;
            //
            // label_result
            //
            label_result.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            label_result.Font = new Font("Segoe UI Semibold", 11.25F);
            label_result.Location = new Point(16, 158);
            label_result.Name = "label_result";
            label_result.Size = new Size(576, 30);
            label_result.TabIndex = 7;
            label_result.TextAlign = ContentAlignment.MiddleLeft;
            //
            // progressBar
            //
            progressBar.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            progressBar.Location = new Point(16, 484);
            progressBar.Name = "progressBar";
            progressBar.Size = new Size(496, 30);
            progressBar.TabIndex = 7;
            //
            // button_cancel
            //
            button_cancel.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            button_cancel.Enabled = false;
            button_cancel.Location = new Point(524, 484);
            button_cancel.Name = "button_cancel";
            button_cancel.Size = new Size(104, 30);
            button_cancel.TabIndex = 8;
            button_cancel.Text = "Cancel";
            button_cancel.Click += Button_cancel_Click;
            //
            // button_clear
            //
            button_clear.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            button_clear.Location = new Point(640, 484);
            button_clear.Name = "button_clear";
            button_clear.Size = new Size(104, 30);
            button_clear.TabIndex = 9;
            button_clear.Text = "Clear";
            button_clear.Click += Button_clear_Click;
            //
            // statusStrip
            //
            statusStrip.Items.AddRange(new ToolStripItem[] { statusLabel, updateLabel, licensesLabel, gitHubLabel });
            statusStrip.Location = new Point(0, 526);
            statusStrip.Name = "statusStrip";
            statusStrip.ShowItemToolTips = true;
            statusStrip.Size = new Size(760, 22);
            statusStrip.TabIndex = 10;
            //
            // statusLabel
            //
            statusLabel.Name = "statusLabel";
            statusLabel.Spring = true;
            statusLabel.TextAlign = ContentAlignment.MiddleLeft;
            //
            // updateLabel
            //
            updateLabel.Name = "updateLabel";
            updateLabel.Text = "Check for updates";
            updateLabel.Click += UpdateLabel_Click;
            //
            // licensesLabel
            //
            licensesLabel.Name = "licensesLabel";
            licensesLabel.Text = "Licenses";
            licensesLabel.Click += LicensesLabel_Click;
            //
            // gitHubLabel
            //
            gitHubLabel.Name = "gitHubLabel";
            gitHubLabel.Text = "GitHub";
            gitHubLabel.Click += GitHubLabel_Click;
            //
            // MainForm
            //
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(760, 548);
            Controls.Add(label_algorithm);
            Controls.Add(comboBox_algorithm);
            Controls.Add(label_language);
            Controls.Add(comboBox_language);
            Controls.Add(button_theme);
            Controls.Add(card_generate);
            Controls.Add(card_verify);
            Controls.Add(progressBar);
            Controls.Add(button_cancel);
            Controls.Add(button_clear);
            Controls.Add(statusStrip);
            MinimumSize = new Size(620, 587);
            Name = "MainForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "HashVerifier";
            FormClosing += MainForm_FormClosing;
            Shown += MainForm_Shown;
            card_generate.ResumeLayout(false);
            card_generate.PerformLayout();
            card_verify.ResumeLayout(false);
            card_verify.PerformLayout();
            statusStrip.ResumeLayout(false);
            statusStrip.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label_algorithm;
        private ThemedComboBox comboBox_algorithm;
        private Label label_language;
        private ThemedComboBox comboBox_language;
        private ThemedButton button_theme;
        private ToolTip toolTip;
        private Card card_generate;
        private ThemedLabel label_fileToHash;
        private InputFrame frame_fileToHash;
        private TextBox textBox_fileToHash;
        private ThemedButton button_browseHash;
        private ThemedLabel label_generatedHash;
        private InputFrame frame_generatedHash;
        private TextBox textBox_generatedHash;
        private ThemedButton button_copy;
        private ThemedButton button_calculate;
        private Card card_verify;
        private ThemedLabel label_fileToVerify;
        private InputFrame frame_fileToVerify;
        private TextBox textBox_fileToVerify;
        private ThemedButton button_browseVerify;
        private ThemedLabel label_expectedHash;
        private InputFrame frame_expectedHash;
        private TextBox textBox_expectedHash;
        private ThemedButton button_paste;
        private ThemedButton button_verify;
        private ThemedLabel label_result;
        private ThemedProgressBar progressBar;
        private ThemedButton button_cancel;
        private ThemedButton button_clear;
        private ThemedStatusStrip statusStrip;
        private ToolStripStatusLabel statusLabel;
        private ThemedStatusLink updateLabel;
        private ThemedStatusLink licensesLabel;
        private ThemedStatusLink gitHubLabel;
    }
}
