using System.ComponentModel;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace Kesco.Lib.Win.DocumentImageEditor.Dialogs
{
	/// <summary>
	/// базовый класс диалогов для редактора. реализует общие uis и функционал уведомления редактора об открытом диалоге.
	/// кроме того, реализует имитацию модальности при открытии диалога. 
	/// </summary>
	public class DocumentImageEditorControlDialogBase : Form
	{
		protected static readonly ComponentResourceManager resources = new ComponentResourceManager(typeof(DocumentImageEditorControl));
		protected readonly static string okName = resources.GetString("okName");
		protected readonly static string cancelName = resources.GetString("cancelName");

		protected readonly FlowLayoutPanel mainPanel = new FlowLayoutPanel()
		{
			AutoSize = true,
			FlowDirection = FlowDirection.RightToLeft,
			Dock = DockStyle.Fill,
		};

		protected readonly FlowLayoutPanel flowLayoutPanelButtons = new FlowLayoutPanel
		{
			AutoSize = true,
			FlowDirection = FlowDirection.RightToLeft,
			Dock = DockStyle.Fill
		};

		protected readonly Button buttonOK = new Button()
		{
			Text = okName,
			Margin = new Padding(5),
			Height = 20,
			FlatStyle = FlatStyle.Popup,
		};

		protected readonly Button buttonCancel = new Button()
		{
			Text = cancelName,
			Margin = new Padding(5),
			Height = 20,
			FlatStyle = FlatStyle.Popup,
		};

		/// <summary>
		/// базовый класс диалогов для редактора. реализует общие uis
		/// </summary>
		/// <param name="editor">контрол, из которого открывается диалог</param>
		protected DocumentImageEditorControlDialogBase(DocumentImageEditorControl editor, Point location)
		{
			this.Controls.Add(mainPanel);
			this.ShowIcon = false;
			this.CancelButton = buttonCancel;
			this.AcceptButton = buttonOK;
			this.FormBorderStyle = FormBorderStyle.FixedToolWindow;
			this.StartPosition = FormStartPosition.Manual;
			this.DoubleBuffered = true;
			this.Location = location;
		}

		private Rectangle GetAllMonitorsBounds()
		{
			var l = Screen.AllScreens.Min(x => x.Bounds.Left);
			var r = Screen.AllScreens.Max(x => x.Bounds.Right);
			var t = Screen.AllScreens.Min(x => x.Bounds.Top);
			var b = Screen.AllScreens.Max(x => x.Bounds.Bottom);

			return new Rectangle(l, t, r - l, b - t);
		}

		protected void AdjustLocation()
		{
			Rectangle bounds = GetAllMonitorsBounds();

			//показываем нижний и правый край, если диалог скрылся справа внизу
			var deltaX = this.Location.X + this.Width - bounds.Right is int dx1 && dx1 > 0 ? dx1 : 0;
			var deltaY = this.Location.Y + this.Height - bounds.Bottom is int dy1 && dy1 > 0 ? dy1 : 0;

			this.Location = new Point(this.Location.X - deltaX, this.Location.Y);
			this.Location = new Point(this.Location.X, this.Location.Y - deltaY);

			//показываем левый и верхний край (если слишком сильно сдвинули влево вверх)
			deltaY = this.Location.Y - bounds.Top is int dy2 && dy2 < 0 ? dy2 : 0;
			deltaX = this.Location.X - bounds.Left is int dx2 && dx2 < 0 ? dx2 : 0;

			this.Location = new Point(this.Location.X - deltaX, this.Location.Y);
			this.Location = new Point(this.Location.X, this.Location.Y - deltaY);
		}
	}
}