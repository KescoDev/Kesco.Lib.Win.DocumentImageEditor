using System;
using System.Drawing;
using System.Windows.Forms;
using Kesco.Lib.Win.DocumentImageEditor.Tools;

namespace Kesco.Lib.Win.DocumentImageEditor.Dialogs
{
	/// <summary>
	/// диалог создания аннотации-маркера FilledRectangle
	/// </summary>
	public class TiffAnnotationMarkerDialog : DocumentImageEditorControlDialogBase
	{
		private readonly static string chooseColorName = resources.GetString("chooseColorName");
		private readonly static string colorName = resources.GetString("colorName");

		private readonly Button buttonColor = new Button()
		{
			Width = 200,
			Height = 40,
			FlatStyle = FlatStyle.Popup,
			Margin = new Padding(5),
			Text = colorName,
			TextAlign = ContentAlignment.MiddleCenter
		};

		private readonly HScrollBar scrollBarTransparency = new HScrollBar()
		{
			Width = 200,
			Height = 20,
			Margin = new Padding(5),
		};

		/// <summary>
		/// цвет маркера
		/// </summary>
		public Color ChosenColor => buttonColor.BackColor;

		/// <summary>
		/// событие изменения какого-либо параметра аннотации-маркера
		/// </summary>
		public event EventHandler ColorChanged;

		/// <summary>
		/// диалог создания аннотации-маркера FilledRectangle
		/// </summary>
		/// <param name="editor">контрол, из которого открывается диалог</param>
		/// <param name="initialColor">цвет маркера</param>
		public TiffAnnotationMarkerDialog(DocumentImageEditorControl basic, Point location, Color? initialColor = null) : base(basic, location)
		{
			var color = Color.FromArgb(50, Color.Yellow);

			if (!(initialColor is null))
			{
				color = (Color)initialColor;
			}

			buttonColor.BackColor = color;
			buttonColor.ForeColor = Color.FromArgb(255 - color.A, 255 - color.R, 255 - color.G, 255 - color.B);
			scrollBarTransparency.SetRealRelativeValue(color.A / (double)255);

			flowLayoutPanelButtons.Controls.Add(buttonCancel);
			flowLayoutPanelButtons.Controls.Add(buttonOK);

			mainPanel.Controls.Add(buttonColor);
			mainPanel.SetFlowBreak(buttonColor, true);
			mainPanel.Controls.Add(scrollBarTransparency);
			mainPanel.SetFlowBreak(scrollBarTransparency, true);
			mainPanel.Controls.Add(flowLayoutPanelButtons);
			mainPanel.Width = scrollBarTransparency.Width + 10;

			Controls.Add(mainPanel);

			scrollBarTransparency.ValueChanged += (o, e) =>
			{
				var alpha = (int)(255 * scrollBarTransparency.GetRealRelativeValue());
				color = Color.FromArgb(alpha, buttonColor.BackColor);
				buttonColor.BackColor = color;
				buttonColor.ForeColor = Color.FromArgb(255 - color.A, 255 - color.R, 255 - color.G, 255 - color.B);
				ColorChanged?.Invoke(this, EventArgs.Empty);
			};

			buttonColor.Click += (o, e) =>
			{
				var colorDialog = new ColorDialog() { Color = buttonColor.BackColor };

				if (colorDialog.ShowDialog() == DialogResult.OK)
				{
					var alpha = (int)(255 * scrollBarTransparency.GetRealRelativeValue());
					color = Color.FromArgb(alpha, colorDialog.Color);
					buttonColor.BackColor = color;
					buttonColor.ForeColor = Color.FromArgb(255 - color.A, 255 - color.R, 255 - color.G, 255 - color.B);
					ColorChanged?.Invoke(this, EventArgs.Empty);
				}
			};

			buttonOK.Click += (o, e) =>
			{
				this.DialogResult = DialogResult.OK;
				this.Close();
			};
			
			buttonCancel.Click += (o, e) => this.Close();

			this.Text = chooseColorName;
			this.Width = scrollBarTransparency.Width + 10;
			this.ClientSize = new Size(scrollBarTransparency.Width + 10, flowLayoutPanelButtons.Bottom + 5);

			AdjustLocation();
		}
	}
}