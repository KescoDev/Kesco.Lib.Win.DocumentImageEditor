using Kesco.Lib.Win.DocumentImageEditor.Models;

namespace Kesco.Lib.Win.DocumentImageEditor.Undo
{
	public class UndoStop : UndoAbstract
	{
		public UndoStop() : base(null) { }
		public override void Undo() {}
		public override UndoAbstract MakeUndoCloneUnsafe(ImageModel ImageModelClone) => new UndoStop();
		public override UndoAbstract MakeRedoObject() => new UndoStop();
	}
}