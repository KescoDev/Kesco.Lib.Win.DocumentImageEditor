using Kesco.Lib.Win.DocumentImageEditor.Models;
using static Kesco.Lib.Win.DocumentImageEditor.DocumentImageEditorControl;

namespace Kesco.Lib.Win.DocumentImageEditor.DisplayTypes
{
	public class ImageFileFormatDisplay(ImageFileFormat type)
	{
		public ImageFileFormat Type { get; private set;	} = type;
		public string Name => GetImageFileFormatName(Type);
	}
}
