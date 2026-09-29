using System;
using System.Drawing;
using System.Windows.Forms;
using Kesco.Lib.Win.DocumentImageEditor.Tools;

namespace Kesco.Lib.Win.DocumentImageEditor.Dialogs
{
	/// <summary>
	/// диалог создания рамочной аннотации HollowRectangle
	/// </summary>
	public class TiffAnnotationFrameDialog : DocumentImageEditorControlDialogBase
	{
		private readonly static string chooseFrameName = resources.GetString("chooseFrameName");
		private readonly static string colorName = resources.GetString("colorName");

		private readonly Button buttonFrame = new Button()
		{
			Width = 200,
			Height = 40,
			FlatStyle = FlatStyle.Popup,
			Margin = new Padding(5),
			Text = colorName,
			TextAlign = ContentAlignment.MiddleCenter,
			BackColor = Color.White,
		};

		private readonly HScrollBar scrollBarTransparency = new HScrollBar()
		{
			Width = 200,
			Height = 20,
			Margin = new Padding(5),
		};

		private readonly HScrollBar scrollBarThickness = new HScrollBar()
		{
			Width = 200,
			Height = 20,
			Margin = new Padding(5),
			Minimum = 0,
			Maximum = 1000,
			SmallChange = 1,
		};

		/// <summary>
		/// цвет рамки прямоугольника (с учётом прозрачности)
		/// </summary>
		public Color ChosenColor => buttonFrame.BackColor;

		/// <summary>
		/// толщина рамки прямоугольника в десятых процента (от 0 до 1000). 1000 -- рамка "схлопывается" по минимальному размеру прямоугольника.
		/// </summary>
		public int RelativeThickness => (int)(1000 * scrollBarThickness.GetRealRelativeValue());

		/// <summary>
		/// событие изменения какого-либо параметра аннотации-рамки
		/// </summary>
		public event EventHandler FrameChanged;

		/// <summary>
		/// диалог создания рамочной аннотации HollowRectangle
		/// </summary>
		/// <param name="editor">контрол, из которого открывается диалог</param>
		/// <param name="initialColor">цвет рамки</param>
		/// <param name="initialThickness">относительная толщина рамки в десятых процента (от 0 до 1000) от минимального размера (ширины или длины</param>
		public TiffAnnotationFrameDialog(DocumentImageEditorControl editor, Point location, Color? initialColor = null, int initialThickness = 0) : base(editor, location)
		{
			var color = Color.FromArgb(128, Color.Red);

			if (!(initialColor is null))
			{
				initialThickness = initialThickness < 0 ? 0 : initialThickness > 1000 ? 1000 : initialThickness;
				color = (Color)initialColor;
			}

			buttonFrame.BackColor = color;
			buttonFrame.ForeColor = Color.FromArgb(255 - color.A, 255 - color.R, 255 - color.G, 255 - color.B);
			scrollBarTransparency.SetRealRelativeValue(color.A / (double)255);
			scrollBarThickness.SetRealRelativeValue(initialThickness / (double)1000);

			flowLayoutPanelButtons.Controls.Add(buttonCancel);
			flowLayoutPanelButtons.Controls.Add(buttonOK);

			mainPanel.Controls.Add(buttonFrame);
			mainPanel.SetFlowBreak(buttonFrame, true);
			mainPanel.Controls.Add(scrollBarTransparency);
			mainPanel.SetFlowBreak(scrollBarTransparency, true);
			mainPanel.Controls.Add(scrollBarThickness);
			mainPanel.SetFlowBreak(scrollBarThickness, true);
			mainPanel.Controls.Add(flowLayoutPanelButtons);
			mainPanel.Width = scrollBarTransparency.Width + 10;

			this.Controls.Add(mainPanel);

			scrollBarTransparency.ValueChanged += (o, e) =>
			{
				var alpha = (int)(255 * scrollBarTransparency.GetRealRelativeValue());
				color = Color.FromArgb(alpha, buttonFrame.BackColor);
				buttonFrame.BackColor = color;
				buttonFrame.ForeColor = Color.FromArgb(255 - color.A, 255 - color.R, 255 - color.G, 255 - color.B);

				FrameChanged?.Invoke(this, EventArgs.Empty);
			};

			scrollBarThickness.ValueChanged += (o, e) =>
			{
				FrameChanged?.Invoke(this, EventArgs.Empty);
			};

			buttonFrame.Click += (o, e) =>
			{
				var colorDialog = new ColorDialog() { Color = buttonFrame.BackColor };

				if (colorDialog.ShowDialog() == DialogResult.OK)
				{
					var alpha = (int)(255 * scrollBarTransparency.GetRealRelativeValue());
					color = Color.FromArgb(alpha, colorDialog.Color);
					buttonFrame.BackColor = color;
					buttonFrame.ForeColor = Color.FromArgb(255 - color.A, 255 - color.R, 255 - color.G, 255 - color.B);

					FrameChanged?.Invoke(this, EventArgs.Empty);
				}
			};

			buttonOK.Click += (o, e) =>
			{
				this.DialogResult = DialogResult.OK;
				this.Close();
			};

			buttonCancel.Click += (o, e) => this.Close();

			this.Text = chooseFrameName;
			this.Width = scrollBarTransparency.Width + 10;
			this.ClientSize = new Size(scrollBarTransparency.Width + 10, flowLayoutPanelButtons.Bottom + 5);

			AdjustLocation();
		}
	}
}