using Kesco.Lib.Win.DocumentImageEditor.Models;
using Kesco.Lib.Win.DocumentImageEditor.Tools;
using System.Drawing;
using System.Threading.Tasks;
using System.Windows.Forms;
using Point = System.Drawing.Point;

namespace Kesco.Lib.Win.DocumentImageEditor.Dialogs
{
	/// <summary>
	/// Диалог извлечения текста страницы
	/// </summary>
	public class ExtractPageTextDialog : DocumentImageEditorControlDialogBase
	{
		private readonly static string noTextName = resources.GetString("noTextName");
		private readonly static string textIsExtractingName = resources.GetString("textIsExtractingName");

		private readonly Label labelNoText = new Label() 
		{
			Text = noTextName,
			Visible = false,
			TextAlign = ContentAlignment.MiddleCenter,
			Width = 180,
			Height = 50,
		};

		private readonly Label labelExtracting = new Label() 
		{
			Text = textIsExtractingName,
			TextAlign = ContentAlignment.MiddleCenter,
			Width = 180,
			Height = 50,
		};

		private readonly Timer timer = new Timer() { Interval = 500 };
		private Task<string> task;

		public ExtractPageTextDialog(DocumentImageEditorControl editor, Point location, PageModel pm) : base(editor, location)
		{
			mainPanel.FlowDirection = FlowDirection.TopDown;
			mainPanel.Controls.Add(labelExtracting);
			mainPanel.Controls.Add(labelNoText);
			mainPanel.Controls.Add(buttonCancel);

			var m = (labelExtracting.Width - buttonCancel.Width) / 2;
			buttonCancel.Margin = new Padding(m, 5, m, 5);
			buttonCancel.Click += (o, e) => Close();

			timer.Tick += (o, e) => 
				labelExtracting.Text = labelExtracting.Text is null ? textIsExtractingName : null;

			this.AutoSize = true;
			this.AutoSizeMode = AutoSizeMode.GrowAndShrink;
			AdjustLocation();

			this.Load += (o, e) =>
			{
				timer.Start();

				task = new Task<string>(pm.ExtractPageText);
				task.Start();

				task.ContinueWith(t =>
				{
					timer.Stop();

					this.SafeThreadInvoke(() =>
					{
						labelExtracting.Visible = false;

						if (string.IsNullOrEmpty(t.Result))
						{
							labelNoText.Visible = true;
						}
						else
						{
							Clipboard.SetText(t.Result);
							Close();
						}
					});
				});
			};
		}
	}
}