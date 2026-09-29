using Kesco.Lib.Win.DocumentImageEditor.Models;
using static Kesco.Lib.Win.DocumentImageEditor.DocumentImageEditorControl;

namespace Kesco.Lib.Win.DocumentImageEditor.DisplayTypes
{
	public class ColorizeTypeDisplay(ColorizeType type)
	{
		public ColorizeType Type { get; private set; } = type;
		public string Name => GetColorizeTypeName(Type);
	}
}
