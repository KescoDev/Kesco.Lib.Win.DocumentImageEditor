using System.Drawing;
using Kesco.Lib.Win.DocumentImageEditor.DisplayTypes;
using Kesco.Lib.Win.DocumentImageEditor.Models;

namespace Kesco.Lib.Win.DocumentImageEditor.States
{
	public class PageViewState
	{
		public bool InitialLoad { get; set; } = true;
		public Point Shift { get; set; } = new Point();
		public DrawSizeTypeScaleDisplay DrawSizeTypeScale { get; set; } = new DrawSizeTypeScaleDisplay(DrawSizeType.FitToWidth);
	}
}