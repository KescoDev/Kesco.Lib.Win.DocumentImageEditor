using System.Collections.Generic;
using System;
using System.Windows.Forms;
using System.Threading.Tasks;
using Kesco.Lib.Win.DocumentImageEditor.Models;
using Kesco.Lib.Win.DocumentImageEditor.Models.TiffAnnotations;
using System.Drawing;
using Kesco.Lib.Win.DocumentImageEditor.States;
using Kesco.Lib.Win.DocumentImageEditor.Undo;

namespace Kesco.Lib.Win.DocumentImageEditor
{
	/// <summary>
	/// класс для транслирования интерфейса
	/// </summary>
	/// <remarks>
	/// интерфейс контрола для отображения и редактирования файлов изображений
	/// </remarks>
	/// <param name="settings">параметры контрола</param>
	/// <param name="fileName">имя файла</param>
	public abstract class ImageEditorControlAbstract(ImageEditorControlSettings settings) : UserControl, IImageEditorControl
	{
		protected ImageModel imageModelCurrent = null;
		protected PageModel pageModelCurrent = null;
		protected readonly ImageEditorControlSettings settings = settings;
		protected readonly Dictionary<string, ImageModel> imageModels = [];
		protected readonly Dictionary<Keys, ActionType> actionByKeys = [];

		public event FileOperationEventHandler FileOperationStarted;
		public virtual void OnFileOperationStarted(string fileName, string extraFileName, bool success) =>
			FileOperationStarted?.Invoke(this, new FileOperationEventArgs(fileName, extraFileName, success));

		public event FileOperationEventHandler FileOperationFinished;
		public virtual void OnFileOperationFinished(string fileName, string extraFileName, bool success) =>
			FileOperationFinished?.Invoke(this, new FileOperationEventArgs(fileName, extraFileName, success));

		public event TiffAnnotationEventHandler TiffAnnotationEvent;
		public virtual void OnTiffAnnotationEvent(TiffAnnotationModel tam, ModificationType modificationType) =>
			TiffAnnotationEvent?.Invoke(this, new TiffAnnotationEventArgs(tam, modificationType));

		public event SetStampEventHandler SetStamp;
		public virtual void OnSetStamp(PageModel pageModel, Point location, SetStampType setStampType) =>
			SetStamp?.Invoke(this, new SetStampEventArgs(pageModel, location, setStampType));

		public event AddExtraFileBeforePageEventHandler AddExtraFileBeforePage;
		public virtual void OnAddExtraFileBeforePage(PageModel pageModel) =>
			AddExtraFileBeforePage?.Invoke(this, new AddExtraFileBeforePageEventArgs(pageModel));

		public event ApplyChangesEventHandler ApplyChanges;
		public virtual void OnApplyChanges(ApplyChangesState applyChangesState) =>
			ApplyChanges?.Invoke(this, new ApplyChangesEventArgs(applyChangesState));

		public event ChangePageModelEventHandler BeforeChangeCurrentPageModel;
		public virtual void OnBeforeChangeCurrentPageModel() =>
			BeforeChangeCurrentPageModel?.Invoke(this, new ChangePageModelEventArgs(pageModelCurrent));

		public event ChangePageModelEventHandler AfterChangeCurrentPageModel;
		public virtual void OnAfterChangeCurrentPageModel() =>
			AfterChangeCurrentPageModel?.Invoke(this, new ChangePageModelEventArgs(pageModelCurrent));

		public event ChangeImageModelEventHandler BeforeChangeCurrentImageModel;
		public virtual void OnBeforeChangeCurrentImageModel(ChangeType changeType) =>
			BeforeChangeCurrentImageModel?.Invoke(this, new ChangeImageModelEventArgs(imageModelCurrent, changeType));

		public event ChangeImageModelEventHandler AfterChangeCurrentImageModel;
		public virtual void OnAfterChangeCurrentImageModel(ChangeType changeType) =>
			AfterChangeCurrentImageModel?.Invoke(this, new ChangeImageModelEventArgs(imageModelCurrent, changeType));

		public event RegisterUndoObjectEventHandler RegisterNewUndoObject;
		public virtual void OnRegisterNewUndoObject(ImageModel imageModel, UndoAbstract undoObject) =>
			RegisterNewUndoObject?.Invoke(this, new RegisterUndoObjectEventArgs(imageModel, undoObject));

		public event PreviewKeyDownEventHandler RaiseHotKeyEvent;
		public virtual void OnRaiseHotKeyEvent(PreviewKeyDownEventArgs e) =>
			RaiseHotKeyEvent?.Invoke(this, e);

		public ImageModel ImageModelCurrent => imageModelCurrent;
		public PageModel PageModelCurrent => pageModelCurrent;
		public string FileNameCurrent => imageModelCurrent?.FileNameFull;
		public Dictionary<string, ImageModel> ImageModels => imageModels;

		public abstract void RedrawPage();
		public abstract void LoadFileAsync(string filename);
		public abstract void LoadImageModelAsync(ImageModel im);
		public abstract void ReloadImageModelAsync();
		public abstract void ClearImageModelChanges();
		public abstract void AddExtraFileToCurrentImageModelAsync(string extraFileName, int pageNumber = -1);
		public abstract void SaveImageModelToFileAsync(string newFileName, bool useMark, string mark, TiffAnnotationView tav = null);
		public abstract void ReportProcess(int progress);
		public abstract void BatchProcessing(List<Task> tasks, bool isParallel, Action lastProcess = null);
		public abstract void PrintPage(PageModel pm, bool fitScale);
		public abstract void SetDocumentsCount(int filesCount);
		public abstract void UnsubscribeFromEvents(ImageModel im);

		public abstract FlowLayoutPanel SetFlowLayoutPanelViewToolsOut(Control outerControl);
		public abstract FlowLayoutPanel SetFlowLayoutPanelSaveToolsOut(Control outerControl);
		public abstract FlowLayoutPanel SetFlowLayoutPanelInfoToolsOut(Control outerControl);

		protected virtual void RegisterHotKey(Keys keys, ActionType action)
		{
			if (action == ActionType.None)
			{
				if (actionByKeys.ContainsKey(keys))
				{
					actionByKeys.Remove(keys);
				}
			}
			else
			{
				actionByKeys[keys] = action;
			}
		}
	}

	[Flags]
	public enum ImageEditorControlSettings
	{
		Primitive = 0,
		CanSelectFragment = 1,
		ShowUndoRedo = 2,
		CanScale = 4,
		CanChangeFileName = 8,
		UseViewTools = 16,
		UseSaveTools = 32,
		UseInfoTools = 64,
		CanShiftPages = 128,
		CanDeletePages = 256,
		CanAddExtraFiles = 512,
		CanSetStamps = 1024,
		CanSetTiffAnnotations = 2048,
		CanCrop = 4096,
		CanFlipPage = 8192,
		SavePageView = 16384,
		CanSelectPagesMultiple = 32768,
		ShowSaveStamps = 65536,
		All = CanSelectFragment | ShowUndoRedo | CanScale | CanChangeFileName | UseSaveTools | UseViewTools | 
			UseInfoTools | CanShiftPages | 	CanDeletePages | CanAddExtraFiles | CanSetStamps | CanSetTiffAnnotations | 
			CanCrop | CanFlipPage | SavePageView | CanSelectPagesMultiple | ShowSaveStamps,
	}

	public enum ImageCacheSettings
	{
		NoCache = 0,
		InternalCache = 1,
		ExternalCache = 2,
	}

	public enum ActionType
	{
		None,
		PageForward,
		PageBack,
		RotateL,
		RotateR,
		ZoomIn,
		ZoomOut,
		Undo,
		Redo,
		RemoveExtraObjects,
		Unselect,
	}
}