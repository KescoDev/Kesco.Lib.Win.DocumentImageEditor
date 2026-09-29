using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Text;
using System.Windows.Forms;
using Kesco.Lib.Win.DocumentImageEditor.Models;

namespace Kesco.Lib.Win.DocumentImageEditor.Dialogs
{
	/// <summary>
	/// диалог изменения названия документа
	/// </summary>
	public class DocumentNameDialog : DocumentImageEditorControlDialogBase
	{
		private readonly static string documentNameName = resources.GetString("documentNameName");
		private readonly static string returnDocumentNameName = resources.GetString("returnToOriginDocumentNameName");
		private readonly static HashSet<char> invalidChars;//недопустимые для имени файла названия

		private readonly ImageModel imageModel;
		private readonly Timer fileNameEditTimer = new Timer() { Interval = 1000 };

		private readonly TextBox textBoxCustomFileName = new TextBox()
		{
			Height = 50,
			BorderStyle = BorderStyle.None,
			Margin = new Padding(5),
			Multiline = true,
		};

		private readonly Button buttonReturnToOriginFileName = new Button()
		{
			Height = 20,
			Margin = new Padding(5),
			Text = returnDocumentNameName,
			FlatStyle = FlatStyle.Popup,
		};

		static DocumentNameDialog() =>
			invalidChars = [.. Path.GetInvalidFileNameChars()];

		/// <summary>
		/// диалог изменения названия документа
		/// </summary>
		/// <param name="editor">контрол, из которого открывается диалог</param>
		/// <param name="imageModel">модель файла</param>
		public DocumentNameDialog(DocumentImageEditorControl editor, Point location, ImageModel imageModel) : base(editor, location)
		{
			this.imageModel = imageModel;
			textBoxCustomFileName.Text = imageModel.DocumentNameChosen;
			var returnDocumentNameWidth = TextRenderer.MeasureText(returnDocumentNameName, buttonReturnToOriginFileName.Font).Width + 20;
			buttonReturnToOriginFileName.Width = returnDocumentNameWidth;
			textBoxCustomFileName.Width = returnDocumentNameWidth;

			textBoxCustomFileName.TextChanged += (o, e) => 
			{
				fileNameEditTimer.Stop();
				fileNameEditTimer.Start();
			};

			flowLayoutPanelButtons.Controls.Add(buttonCancel);
			flowLayoutPanelButtons.Controls.Add(buttonOK);

			mainPanel.Controls.Add(textBoxCustomFileName);
			mainPanel.Controls.Add(buttonReturnToOriginFileName);
			mainPanel.Controls.Add(flowLayoutPanelButtons);
			mainPanel.Width = textBoxCustomFileName.Width + 10;

			this.Controls.Add(mainPanel);

			fileNameEditTimer.Tick += (o, e) =>
			{
				fileNameEditTimer.Stop();
				EditCustomFileName();
			};

			buttonReturnToOriginFileName.Enabled = imageModel.DocumentNameChosen != imageModel.DocumentNameOrigin;

			buttonReturnToOriginFileName.Click += (o, e) => 
			{
				var newFileName = imageModel.DocumentNameOrigin;
				var pos = textBoxCustomFileName.SelectionStart;
				textBoxCustomFileName.Text = newFileName;
				textBoxCustomFileName.SelectionStart = pos;
				imageModel.DocumentNameChosen = newFileName;
			};

			buttonOK.Click += (o, e) =>
			{
				fileNameEditTimer.Stop();
				EditCustomFileName();
				this.DialogResult = DialogResult.OK;
				this.Close();
			};

			buttonCancel.Click += (o, e) =>
			{
				fileNameEditTimer.Stop();
				this.Close();
			};

			this.Text = documentNameName;
			this.Width = textBoxCustomFileName.Width + 10;
			this.ClientSize = new Size(textBoxCustomFileName.Width + 10, flowLayoutPanelButtons.Bottom + 5);

			AdjustLocation();
		}

		private void EditCustomFileName()
		{
			var newFileName = RepairStringForFileName(textBoxCustomFileName.Text);
			var pos = textBoxCustomFileName.SelectionStart;
			textBoxCustomFileName.Text = newFileName;
			textBoxCustomFileName.SelectionStart = pos;
			imageModel.DocumentNameChosen = newFileName;
			buttonReturnToOriginFileName.Enabled = imageModel.DocumentNameChosen != imageModel.DocumentNameOrigin;
		}

		private static string RepairStringForFileName(string text)
		{
			var res = new StringBuilder();

			foreach (var ch in text)
			{
				res.Append(invalidChars.Contains(ch) ? '_' : ch);
			}

			return res.ToString();
		}
	}
}