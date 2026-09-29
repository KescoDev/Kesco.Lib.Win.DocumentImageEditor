using System;
using System.Drawing;
using System.Windows.Forms;
using Kesco.Lib.Win.DocumentImageEditor.Tools;

namespace Kesco.Lib.Win.DocumentImageEditor.Dialogs
{
	/// <summary>
	/// диалог создания текстовой аннотации TypedText и AttachedNote
	/// </summary>
	public class TiffAnnotationTextDialog : DocumentImageEditorControlDialogBase
	{
		private readonly static string chooseTextName = resources.GetString("chooseTextName");
		private readonly static string textColorName = resources.GetString("textColorName");
		private readonly static string backColorName = resources.GetString("backColorName");
		private readonly static string fontName = resources.GetString("fontName");

		private readonly Timer textChangeTimer = new Timer() { Interval = 500 };

		private readonly TextBox textBox = new TextBox()
		{
			Width = 200,
			Height = 150,
			BorderStyle = BorderStyle.None,
			Margin = new Padding(5),
			Multiline = true,
		};

		private readonly Button labelTextColor = new Button()
		{
			Width = 200,
			Height = 20,
			FlatStyle = FlatStyle.Popup,
			Margin = new Padding(5),
			Text = textColorName,
			TextAlign = ContentAlignment.MiddleCenter
		};

		private readonly Button buttonFont = new Button()
		{
			Width = 200,
			Height = 20,
			FlatStyle = FlatStyle.Popup,
			Margin = new Padding(5),
			Text = fontName,
			TextAlign = ContentAlignment.MiddleCenter
		};

		private readonly Button buttonFrameBackColor = new Button()
		{
			Width = 200,
			Height = 20,
			FlatStyle = FlatStyle.Popup,
			Margin = new Padding(5),
			Text = backColorName,
			TextAlign = ContentAlignment.MiddleCenter,
		};

		private readonly HScrollBar scrollBarTransparency = new HScrollBar()
		{
			Width = 200,
			Height = 20,
			Margin = new Padding(5),
		};

		private Font font = new Font("Arial", 12);

		/// <summary>
		/// текст аннотации
		/// </summary>
		public string TypedText => textBox.Text;

		/// <summary>
		/// цвет текста (прозрачность отсутствует)
		/// </summary>
		public Color TextColor => labelTextColor.BackColor;

		/// <summary>
		/// фонт текста
		/// </summary>
		public Font ChosenFont => font;

		/// <summary>
		/// цвет фона заметки (с учётом прозрачности)
		/// </summary>
		public Color FrameBackColor => buttonFrameBackColor.BackColor;

		/// <summary>
		/// толщина рамки прямоугольника от 0 до 1000. 1000 -- рамка "схлопывается" по минимальному размеру прямоугольника.
		/// </summary>
		public int RelativeThickness => 5;// всегда 0.5% от минимального размера (ширина или высота) 

		/// <summary>
		/// событие изменения какого-либо параметра текстовой аннотации
		/// </summary>
		public event EventHandler TypedTextChanged;

		/// <summary>
		/// диалог создания текстовой аннотации TypedText и AttachedNote
		/// </summary>
		/// <param name="editor">контрол, из которого открывается диалог</param>
		/// <param name="withBackColorAndFrame">если <see langword="false"/>, то простой текст (TyprdText), иначе с фоном и рамкой (AttachedNote)</param>
		/// <param name="initialText">текст заметки</param>
		/// <param name="initialFont">фонт заметки</param>
		/// <param name="initialTextColor">цвет текста заметки</param>
		/// <param name="initialBackColor">цвет фона</param>
		public TiffAnnotationTextDialog(
			DocumentImageEditorControl editor, 
			Point location,
			bool withBackColorAndFrame = false, 
			string initialText = null, 
			Font initialFont = null, 
			Color? initialTextColor = null, 
			Color? initialBackColor = null) : base(editor, location)
		{
			textBox.Text = initialText;

			if (initialFont != null)
			{
				font = initialFont;
			}

			textBox.Font = new Font(font.FontFamily.Name, 12);
			buttonFont.Text = $"{font.FontFamily.Name } {font.Size}";

			var textColor = Color.Black;

			if (!(initialTextColor is null))
			{
				textColor = Color.FromArgb(255, (Color)initialTextColor);
			}

			labelTextColor.BackColor = textColor;
			labelTextColor.ForeColor = Color.FromArgb(255 - textColor.A, 255 - textColor.R, 255 - textColor.G, 255 - textColor.B);

			mainPanel.Controls.Add(textBox);
			mainPanel.SetFlowBreak(textBox, true);
			mainPanel.Controls.Add(labelTextColor);
			mainPanel.SetFlowBreak(labelTextColor, true);
			mainPanel.Controls.Add(buttonFont);
			mainPanel.SetFlowBreak(buttonFont, true);

			if (withBackColorAndFrame)
			{
				var color = Color.FromArgb(128, Color.Yellow);

				if (!(initialBackColor is null))
				{
					color = (Color)initialBackColor;
				}

				buttonFrameBackColor.BackColor = color;
				buttonFrameBackColor.ForeColor = Color.FromArgb(255 - color.A, 255 - color.R, 255 - color.G, 255 - color.B);
				scrollBarTransparency.SetRealRelativeValue(color.A / (double)255);

				mainPanel.Controls.Add(buttonFrameBackColor);
				mainPanel.SetFlowBreak(buttonFrameBackColor, true);
				mainPanel.Controls.Add(scrollBarTransparency);
				mainPanel.SetFlowBreak(scrollBarTransparency, true);

				scrollBarTransparency.ValueChanged += (o, e) =>
				{
					var alpha = (int)(255 * scrollBarTransparency.GetRealRelativeValue());
					color = Color.FromArgb(alpha, buttonFrameBackColor.BackColor);
					buttonFrameBackColor.BackColor = color;
					buttonFrameBackColor.ForeColor = Color.FromArgb(255 - color.A, 255 - color.R, 255 - color.G, 255 - color.B);

					TypedTextChanged?.Invoke(this, EventArgs.Empty);
				};

				buttonFrameBackColor.Click += (o, e) =>
				{
					var colorDialog = new ColorDialog() { Color = buttonFrameBackColor.BackColor };

					if (colorDialog.ShowDialog() == DialogResult.OK)
					{
						var alpha = (int)(255 * scrollBarTransparency.GetRealRelativeValue());
						color = Color.FromArgb(alpha, colorDialog.Color);
						buttonFrameBackColor.BackColor = color;
						buttonFrameBackColor.ForeColor = Color.FromArgb(255 - color.A, 255 - color.R, 255 - color.G, 255 - color.B);

						TypedTextChanged?.Invoke(this, EventArgs.Empty);
					}
				};
			}

			flowLayoutPanelButtons.Controls.Add(buttonCancel);
			flowLayoutPanelButtons.Controls.Add(buttonOK);

			mainPanel.Controls.Add(flowLayoutPanelButtons);
			mainPanel.Width = textBox.Width + 10;

			this.Controls.Add(mainPanel);

			textChangeTimer.Tick += (o, e) => 
			{
				textChangeTimer.Stop();
				TypedTextChanged?.Invoke(this, EventArgs.Empty);
			};

			textBox.TextChanged += (o, e) => 
			{
				textChangeTimer.Stop();
				textChangeTimer.Start();
			};

			buttonFont.Click += (o, e) =>
			{
				var fontDialog = new FontDialog() { Font = font };

				if (fontDialog.ShowDialog() == DialogResult.OK)
				{
					font = fontDialog.Font;
					textBox.Font = new Font(font.FontFamily.Name, 12, font.Style);
					buttonFont.Text = $"{font.FontFamily.Name} {font.Size}";

					TypedTextChanged?.Invoke(this, EventArgs.Empty);
				}
			};

			labelTextColor.Click += (o, e) =>
			{
				var colorDialog = new ColorDialog() { Color = labelTextColor.BackColor };

				if (colorDialog.ShowDialog() == DialogResult.OK)
				{
					textColor = colorDialog.Color;
					labelTextColor.BackColor = textColor;
					labelTextColor.ForeColor = Color.FromArgb(255 - textColor.A, 255 - textColor.R, 255 - textColor.G, 255 - textColor.B);

					TypedTextChanged?.Invoke(this, EventArgs.Empty);
				}
			};

			buttonOK.Click += (o, e) =>
			{
				void ok(object _ = null, EventArgs __ = null)
				{
					textChangeTimer.Tick -= ok;
					this.DialogResult = DialogResult.OK;
					this.Close();
				}

				if (textChangeTimer.Enabled)//если уже был начат ввод и он не успел отобразиться
				{
					textChangeTimer.Tick += ok;
				}
				else
				{
					ok();
				}				
			};

			buttonCancel.Click += (o, e) => this.Close();

			this.Text = chooseTextName;
			this.Width = textBox.Width + 10;
			this.ClientSize = new Size(textBox.Width + 10, flowLayoutPanelButtons.Bottom + 5);

			AdjustLocation();
		}
	}
}