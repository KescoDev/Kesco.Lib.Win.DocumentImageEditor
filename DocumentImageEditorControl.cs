using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using Color = System.Drawing.Color;

using Kesco.Lib.Win.DocumentImageEditor.Undo;
using Kesco.Lib.Win.DocumentImageEditor.DisplayTypes;
using Kesco.Lib.Win.DocumentImageEditor.Dialogs;
using Kesco.Lib.Win.DocumentImageEditor.States;
using Kesco.Lib.Win.DocumentImageEditor.Tools;
using Kesco.Lib.Win.DocumentImageEditor.Models;
using Kesco.Lib.Win.DocumentImageEditor.Models.TiffAnnotations;
using System.Drawing.Drawing2D;

namespace Kesco.Lib.Win.DocumentImageEditor
{
	/// <summary>
	/// контрол для отображения и редактирования файлов изображений
	/// </summary>
	public class DocumentImageEditorControl : ImageEditorControlAbstract
	{
		private static readonly ComponentResourceManager resources = new ComponentResourceManager(typeof(DocumentImageEditorControl));
		private readonly static string documentImageEditorControlName = resources.GetString("formName");
		private readonly static string deletePageName = resources.GetString("deletePageName");
		private readonly static string colorizeName = resources.GetString("colorizeName");
		private readonly static string bwName = resources.GetString("bwName");
		private readonly static string grayName = resources.GetString("grayName");
		private readonly static string rotateRName = resources.GetString("rotateRName");
		private readonly static string rotateLName = resources.GetString("rotateLName");
		private readonly static string flipXName = resources.GetString("flipXName");
		private readonly static string flipYName = resources.GetString("flipYName");
		private readonly static string cropName = resources.GetString("cropName");
		private readonly static string uncropName = resources.GetString("uncropName");
		private readonly static string fitToSelectionName = resources.GetString("fitToSelectionName");
		private readonly static string hasNotesName = resources.GetString("hasNotesName");
		private readonly static string setStampOnLocationName = resources.GetString("setStampOnLocationName");
		private readonly static string setStampFullImageName = resources.GetString("setStampFullImageName");
		private readonly static string setStampFitToImageName = resources.GetString("setStampFitToImageName");
		private readonly static string removeStampName = resources.GetString("removeStampName");
		private readonly static string removeAnnotationName = resources.GetString("removeAnnotationName");
		private readonly static string editAnnotationName = resources.GetString("editAnnotationName");
		private readonly static string setMarkerAnnotationName = resources.GetString("setMarkerAnnotationName");
		private readonly static string setFrameAnnotationName = resources.GetString("setFrameAnnotationName");
		private readonly static string setSimpleTextAnnotationName = resources.GetString("setSimpleTextAnnotationName");
		private readonly static string setTextWithBackgroundAnnotationName = resources.GetString("setTextWithBackgroundAnnotationName");
		private readonly static string keepAnnotationsName = resources.GetString("keepAnnotationsName");
		private readonly static string loseAnnotationsName = resources.GetString("loseAnnotationsName");
		private readonly static string burnAnnotationsName = resources.GetString("burnAnnotationsName");
		private readonly static string physicalSizeName = resources.GetString("physicalSizeName");
		private readonly static string fitToWindowName = resources.GetString("fitToWindowName");
		private readonly static string fitToHeightName = resources.GetString("fitToHeightName");
		private readonly static string fitToWidthName = resources.GetString("fitToWidthName");
		private readonly static string loseStampsName = resources.GetString("loseStampsName");
		private readonly static string burnStampsName = resources.GetString("burnStampsName");
		private readonly static string shiftPageDownName = resources.GetString("shiftPageDownName");
		private readonly static string shiftPageUpName = resources.GetString("shiftPageUpName");
		private readonly static string addExtraFileBeforeThisPageName = resources.GetString("addExtraFileBeforeThisPageName");
		private readonly static string documentNameName = resources.GetString("documentNameName");
		private readonly static string changeDocumentNameName = resources.GetString("changeDocumentNameName");
		private readonly static string attentionName = resources.GetString("attentionName");
		private readonly static string cannotSaveName = resources.GetString("cannotSaveName");
		private readonly static string savePlainImageName = resources.GetString("savePlainImageName");
		private readonly static string fileExistsName = resources.GetString("fileExistsName");
		private readonly static string applyToName = resources.GetString("applyToName");
		private readonly static string documentTitleName = resources.GetString("documentTitleName");
		private readonly static string pageTitleName = resources.GetString("pageTitleName");
		private readonly static string annotationAddedName = resources.GetString("annotationAddedName");
		private readonly static string annotationEditedName = resources.GetString("annotationEditedName");
		private readonly static string annotationRemovedName = resources.GetString("annotationRemovedName");
		private readonly static string extraModelAddedName = resources.GetString("extraModelAddedName");
		private readonly static string documentNameChangedName = resources.GetString("documentNameChangedName");
		private readonly static string pageDeletedName = resources.GetString("pageDeletedName");
		private readonly static string pagesDeletedMultipleName = resources.GetString("pagesDeletedMultipleName");
		private readonly static string pageRestoredName = resources.GetString("pageRestoredName");
		private readonly static string pagesRestoredMultipleName = resources.GetString("pagesRestoredMultipleName");
		private readonly static string pageShiftedName = resources.GetString("pageShiftedName");
		private readonly static string stampAddedName = resources.GetString("stampAddedName");
		private readonly static string stampEditedName = resources.GetString("stampEditedName");
		private readonly static string stampRemovedName = resources.GetString("stampRemovedName");
		private readonly static string undoName = resources.GetString("undoName");
		private readonly static string redoName = resources.GetString("redoName");
		private readonly static string zoomInName = resources.GetString("zoomInName");
		private readonly static string zoomOutName = resources.GetString("zoomOutName");
		private readonly static string previousPageName = resources.GetString("previousPageName");
		private readonly static string nextPageName = resources.GetString("nextPageName");
		private readonly static string cannotAddNoImageName = resources.GetString("cannotAddNoImageName");
		private readonly static string selectFragmentName = resources.GetString("selectFragmentName");
		private readonly static string cannotWriteToDirectoryName = resources.GetString("cannotWriteToDirectoryName");
		private readonly static string showThumbnailsName = resources.GetString("showThumbnailsName");
		private readonly static string addToSelectionMultipleName = resources.GetString("addToSelectionMultipleName");
		private readonly static string removeFromSelectionMultipleName = resources.GetString("removeFromSelectionMultipleName");
		private readonly static string copyPageTextName = resources.GetString("copyPageTextName");

		private readonly static int scaleMaximum = 100;

		private readonly ImageFileFormatDisplay[] imageFileFormats =
			[.. ((ImageFileFormat[])Enum
			.GetValues(typeof(ImageFileFormat)))
			.Select(y => new ImageFileFormatDisplay(y))];

		private readonly ColorizeTypeDisplay[] colorizeTypes =
			[.. ((ColorizeType[])Enum
			.GetValues(typeof(ColorizeType)))
			.Select(y => new ColorizeTypeDisplay(y))];

		private readonly DrawSizeTypeScaleDisplay[] drawSizeTypes = DrawSizeTypeScaleDisplay.DrawSizeTypeDisplaysStandard;

		private readonly ExtraObjectsSaveTypeDisplay[] tiffAnnotationSaveTypes =
			[.. ((ExtraObjectsSaveType[])Enum
			.GetValues(typeof(ExtraObjectsSaveType)))
			.Select(x => new ExtraObjectsSaveTypeDisplay(x, ExtraObjectType.TiffAnnotationExtraObject))];

		private readonly ExtraObjectsSaveTypeDisplay[] stampSaveTypes =
			[.. ((ExtraObjectsSaveType[])Enum
			.GetValues(typeof(ExtraObjectsSaveType)))
			.Where(x => x != ExtraObjectsSaveType.Keep)
			.Select(x => new ExtraObjectsSaveTypeDisplay(x, ExtraObjectType.StampExtraObject))];

		private HashSet<string> tiffAnnotationOiGroupsFull = new HashSet<string>();
		private HashSet<string> tiffAnnotationOiGroupsCurrentPage = new HashSet<string>();
		private readonly TiffAnnotationView tiffAnnotationViewCurrent = new TiffAnnotationView();
		
		private readonly bool canSelectFragment = false;
		private readonly bool showUndoRedo = false;
		private readonly bool canScale = false;
		private readonly bool canChangeFileName = false;
		private readonly bool canShiftPages = false;
		private readonly bool canDeletePages = false;
		private readonly bool canAddExtraFiles = false;
		private readonly bool canSetStamps = false;
		private readonly bool canSetTiffAnnotations = false;
		private readonly bool canCrop = false;
		private readonly bool canFlipPage = false;
		private readonly bool savePageView = false;
		private readonly bool canSelectPagesMultiple = false;
		private readonly bool showSaveStamps = false;

		protected readonly ILogger logger = null;
		protected readonly ImageCacheSettings cacheSettings = ImageCacheSettings.NoCache;

		protected bool useViewTools = false;
		protected bool useSaveTools = false;
		protected bool useInfoTools = false;
		protected bool canEdit = true;
		protected bool restrictSetTiffAnnotations = false;

		protected readonly TableLayoutPanel tableLayoutPanelMain = new TableLayoutPanel();
		protected readonly FlowLayoutPanel flowLayoutPanelSaveTools = new FlowLayoutPanel();
		protected readonly FlowLayoutPanel flowLayoutPanelViewTools = new FlowLayoutPanel();
		protected readonly Panel panelSplit = new Panel();
		protected readonly FlowLayoutPanel flowLayoutPanelInfoTools = new FlowLayoutPanel();

		protected readonly Label labelDocumentTitle = new Label();
		protected readonly Button buttonShowThumbnails = new Button();
		protected readonly Button buttonDocumentName = new Button();
		protected readonly ComboBox comboboxImageFileFormatType = new ComboBox();
		protected readonly ComboBox comboboxColorizeType = new ComboBox();
		protected readonly ComboBox comboboxTiffAnnotationSaveType = new ComboBox();
		protected readonly ComboBox comboboxStampSaveType = new ComboBox();
		protected readonly Button buttonApplyTo = new Button();
		protected readonly Label labelPageTitle = new Label();
		protected readonly Button buttonUndo = new Button();
		protected readonly Button buttonRedo = new Button();
		protected readonly Button buttonPreviousPage = new Button();
		protected readonly ComboBox comboboxPages = new ComboBox();
		protected readonly Button buttonNextPage = new Button();
		protected readonly ComboBox comboboxDrawSizeType = new ComboBox();
		protected readonly Button buttonZoomIn = new Button();
		protected readonly Button buttonZoomOut = new Button();
		protected readonly Button buttonRotateL = new Button();
		protected readonly Button buttonRotateR = new Button();
		protected readonly Button buttonFlipX = new Button();
		protected readonly Button buttonFlipY = new Button();
		protected readonly Button buttonSelectFragment = new Button();
		protected readonly PanelSelectionMultiple panelSelectionMultiple = new PanelSelectionMultiple();

		protected readonly Label labelInfo = new Label();
		protected readonly ProgressBar progressBarApply = new ProgressBar();

		protected readonly SplitContainer splitContainerPage = new SplitContainer();
		protected readonly ListViewWithScrollEvent listViewThumbnails = new ListViewWithScrollEvent();
		protected readonly Panel panelView = new Panel();

		protected readonly HScrollBar hScrollBar = new HScrollBar() { Visible = false };
		protected readonly VScrollBar vScrollBar = new VScrollBar() { Visible = false };
		protected readonly int scrollSize;

		protected readonly ToolTip toolTip = new ToolTip() { AutoPopDelay = 5000, ReshowDelay = 100, };
		protected readonly Cursor handCursor = new Cursor(Resources.ImageMoveCursor.GetHicon());
		protected readonly Cursor moveCursor = new Cursor(Resources.ImageMoveCursor2.GetHicon());

		protected readonly Timer timerResize = new Timer() { Interval = 500 };//предотвращение лагания при ресайзе
		protected readonly Timer timerFragmentSelection = new Timer() { Interval = 500 };//отсрочка запуска режима выделения после нажатия кнопку мыши
		protected readonly System.Timers.Timer timerRebuildThumbnails = new System.Timers.Timer(100);//для предотвращения мелькания при множественном удалении/восстановлении страниц
		protected readonly System.Timers.Timer timerGetApplyStateAndCheckButtonApplyTo = new System.Timers.Timer(100);//для предотвращения мелькания при применении состояний
		protected readonly Timer timerDrawThumbnails = new Timer() { Interval = 100 };//для корректной работы скролла превью, если страниц очень много
		protected readonly System.Timers.Timer timerWaitCursorBreaking = new System.Timers.Timer(100);//для запуска прекращения курсора ожидания

		protected Font buttonFont = null;

		private bool isResizing = false;
		private bool isFrafmentSelecting = false;
		private bool isPageMoving = false;
		private bool isStampMoving = false;
		private bool isTiffAnnotationMoving = false;
		private bool isFreezing = false;
		private bool isDisposing = false;
		private bool canCheckState = true;
		private bool isButtonSelectFragmentOn = false;//состояние нажатия кнопки постоянного выделения фрагмента
		private bool isButtonShowThumbnailsOn = true;//состояние нажатия кнопки показа панели превью

		protected double scale = 1;
		private Point pointStart = new Point();
		private Point pointEnd = new Point();
		private Point locationTiffAnnotationOrStamp = new Point();
		protected Point shift = new Point();
		private Point lastShift = new Point();//чтобы сохранить shift и писать его в состояние отображения последней открытой страницы,
						      //а то shift успевает измениться к моменту записи
		private MovingBorder movingBorderType = MovingBorder.None;
		private bool canDrawThumbnails = true;
		private bool canDrawPage = true;
		private bool canChangeImageFileFormat = true;
		private int documentsCount = 1;
		private bool notManualScrollAdjusting = false;
		private bool enterOnComboboxPages = false;
		private double pagePaddingRate = 0.05;
		private PageModel lastSelectedMultiplePage = null;

		private ApplyChangesState applyChangesState = new ApplyChangesState();
		public Func<PageModel, Bitmap> GetBitmapForPrint = null;

		private bool IsStampSelecting => pageModelCurrent is PageModel pm && pm.StampSelected is not null;
		private bool IsTiffAnnotationSelecting => pageModelCurrent is PageModel pm && pm.TiffAnnotationSelected is not null;

		protected ImageFileFormat ImageFileFormatTypeChosen =>
			comboboxImageFileFormatType.SelectedItem is null ?
			ImageFileFormat.Unknown :
			((ImageFileFormatDisplay)comboboxImageFileFormatType.SelectedItem).Type;

		protected ColorizeType ColorizeTypeChosen =>
			comboboxColorizeType.SelectedItem is null ?
			ColorizeType.Colorize :
			((ColorizeTypeDisplay)comboboxColorizeType.SelectedItem).Type;

		protected DrawSizeTypeScaleDisplay DrawSizeTypeScaleDisplayChosen =>
			comboboxDrawSizeType.SelectedItem is null ?
			new DrawSizeTypeScaleDisplay(DrawSizeType.Custom, 1) :
			((DrawSizeTypeScaleDisplay)comboboxDrawSizeType.SelectedItem);

		protected ExtraObjectsSaveType TiffAnnotationSaveTypeChosen =>
			comboboxTiffAnnotationSaveType.SelectedItem is null ?
			ExtraObjectsSaveType.Lose :
			((ExtraObjectsSaveTypeDisplay)comboboxTiffAnnotationSaveType.SelectedItem).Type;

		protected ExtraObjectsSaveType StampSaveTypeChosen =>
			comboboxStampSaveType.SelectedItem is null ?
			ExtraObjectsSaveType.Lose :
			((ExtraObjectsSaveTypeDisplay)comboboxStampSaveType.SelectedItem).Type;

		protected bool IsButtonSelectFragmentOn//состояние нажатия кнопки постоянного выделения фрагмента
		{
			get => isButtonSelectFragmentOn;
			set
			{
				if (isButtonSelectFragmentOn != value)
				{
					isButtonSelectFragmentOn = value;

					if (isButtonSelectFragmentOn)
					{
						buttonSelectFragment.SafeThreadInvoke(() => buttonSelectFragment.BackColor = SystemColors.ButtonHighlight);
						StartSelectFragment();
					}
					else
					{
						buttonSelectFragment.SafeThreadInvoke(() => buttonSelectFragment.BackColor = SystemColors.Control);
					}

					pageModelCurrent?.ClearSelection();
					PaintPageModelSafeThread();
				}
			}
		}

		protected bool IsButtonShowThumbnailsOn//состояние нажатия кнопки постоянного выделения фрагмента
		{
			get => isButtonShowThumbnailsOn;
			set
			{
				if (isButtonShowThumbnailsOn != value)
				{
					isButtonShowThumbnailsOn = value;

					this.SafeThreadInvoke(() =>
					{
						if (isButtonShowThumbnailsOn)
						{
							buttonShowThumbnails.BackColor = SystemColors.ButtonHighlight;
						}
						else
						{
							buttonShowThumbnails.BackColor = SystemColors.Control;
						}

						splitContainerPage.Panel1Collapsed = !isButtonShowThumbnailsOn;
					});
				}
			}
		}

		public static string AttentionName => attentionName;
		public HashSet<string> TiffAnnotationOiGroupsFull => tiffAnnotationOiGroupsFull;
		public HashSet<string> TiffAnnotationOiGroupsCurrentPage => tiffAnnotationOiGroupsCurrentPage;
		public TiffAnnotationView TiffAnnotationViewCurrent => tiffAnnotationViewCurrent;

		public string TiffAnnotationOiGroupCurrentUser
		{
			get => tiffAnnotationViewCurrent.TiffAnnotationOiGroupCurrentUser;
			set
			{
				if (value != tiffAnnotationViewCurrent.TiffAnnotationOiGroupCurrentUser)
				{
					tiffAnnotationViewCurrent.TiffAnnotationOiGroupCurrentUser = value;
					PaintPageModelSafeThread();
				}
			}
		}

		public HashSet<string> TiffAnnotationOiGroupsForView
		{
			get => tiffAnnotationViewCurrent.TiffAnnotationOiGroups;
			set
			{
				var oldValue = tiffAnnotationViewCurrent.TiffAnnotationOiGroups;

				if (!(
					value is null && oldValue is null ||
					value is not null && 
					oldValue is not null && 
					value.Count == oldValue.Count && 
					value.SetEquals(oldValue)))
				{
					tiffAnnotationViewCurrent.TiffAnnotationOiGroups = value;
					PaintPageModelSafeThread();
				}
			}
		}

		public FilteringTiffAnnotationsType FilteringTiffAnnotations
		{
			get => tiffAnnotationViewCurrent.FilteringTiffAnnotations;
			set
			{
				if (value != tiffAnnotationViewCurrent.FilteringTiffAnnotations)
				{
					tiffAnnotationViewCurrent.FilteringTiffAnnotations = value;
					PaintPageModelSafeThread();
				}
			}
		}

		/// <summary>
		/// устанавливает максимальный зазор в долях полного размера панели отступа края страницы от края панели
		/// </summary>
		public double PagePaddingRate
		{
			get => pagePaddingRate;
			set => pagePaddingRate = value < 0 ? 0 : value > 1 ? 1 : value;
		}

		/// <summary>
		/// позволяет запрещать извлечение текста страницы изображений
		/// </summary>
		public bool PreventExtractPageText { get; set; } = false;

		/// <summary>
		/// устанавливает тип алгоритма отрисовки
		/// </summary>
		public InterpolationMode InterpolationMode { get; set; } = InterpolationMode.Default;

		/// <summary>
		/// контрол для отображения и редактирования файлов изображений
		/// </summary>
		/// <param name="settings">настройки контрола (битовая маска)</param>
		/// <param name="logger">внешний логгер</param>
		/// <param name="filename">имя файла</param>
		public DocumentImageEditorControl(ImageEditorControlSettings settings, ImageCacheSettings cacheSettings, ILogger logger) : base(settings)
		{
			using (var scroll = new HScrollBar()) { scrollSize = scroll.Height; }
			this.logger = logger;
			this.cacheSettings = cacheSettings;

			this.canSelectFragment = this.settings.HasFlag(ImageEditorControlSettings.CanSelectFragment);
			this.showUndoRedo = this.settings.HasFlag(ImageEditorControlSettings.ShowUndoRedo);
			this.canScale = this.settings.HasFlag(ImageEditorControlSettings.CanScale);
			this.canChangeFileName = this.settings.HasFlag(ImageEditorControlSettings.CanChangeFileName);
			this.useViewTools = this.settings.HasFlag(ImageEditorControlSettings.UseViewTools);
			this.useSaveTools = this.settings.HasFlag(ImageEditorControlSettings.UseSaveTools);
			this.useInfoTools = this.settings.HasFlag(ImageEditorControlSettings.UseInfoTools);
			this.canShiftPages = this.settings.HasFlag(ImageEditorControlSettings.CanShiftPages);
			this.canDeletePages = this.settings.HasFlag(ImageEditorControlSettings.CanDeletePages);
			this.canAddExtraFiles = this.settings.HasFlag(ImageEditorControlSettings.CanAddExtraFiles);
			this.canSetStamps = this.settings.HasFlag(ImageEditorControlSettings.CanSetStamps);
			this.canSetTiffAnnotations = this.settings.HasFlag(ImageEditorControlSettings.CanSetTiffAnnotations);
			this.canCrop = this.settings.HasFlag(ImageEditorControlSettings.CanCrop);
			this.canFlipPage = this.settings.HasFlag(ImageEditorControlSettings.CanFlipPage);
			this.savePageView = this.settings.HasFlag(ImageEditorControlSettings.SavePageView);
			this.canSelectPagesMultiple = this.settings.HasFlag(ImageEditorControlSettings.CanSelectPagesMultiple);
			this.showSaveStamps = this.settings.HasFlag(ImageEditorControlSettings.ShowSaveStamps);

			RegisterHotKeysStandard();
			InitializeComponent();
		}

		#region public methods
		public override void RedrawPage() => PaintPageModelSafeThread();

		public override void LoadFileAsync(string filename)
		{
			if (isDisposing)
			{
				return;
			}

			var startTask = new Task(() => OnFileOperationStarted(filename, null, true));

			var setPageViewTask = new Task(() =>
			{
				if (pageModelCurrent is PageModel pmLast && savePageView)
				{
					SetPageViewStateSafeThread(pmLast);
				}
			});

			var updateModelTask = new Task(() =>
			{
				FreezeUIsSafeThread(true);
				UpdateCurrentImageModel(filename, false);
			});

			var buildThumbnailsTask = new Task(BuildThumbnailsSafeThread);
			var setupUIsTask = new Task(SetupAllUIsAfterLoading);
			void lastProcess() => OnFileOperationFinished(filename, null, true);

			BatchProcessing([startTask, setPageViewTask, updateModelTask, buildThumbnailsTask, setupUIsTask], false, lastProcess);
		}

		public override void LoadImageModelAsync(ImageModel imageModel) 
		{
			if (isDisposing)
			{
				return;
			}

			var startTask = new Task(() => OnFileOperationStarted(imageModel?.FileNameFull, null, true));

			var setPageViewTask = new Task(() =>
			{
				if (pageModelCurrent is PageModel pmLast && savePageView)
				{
					SetPageViewStateSafeThread(pmLast);
				}
			});

			var updateModelTask = new Task(() =>
			{
				FreezeUIsSafeThread(true);
				UpdateCurrentImageModel(imageModel, false);
			});

			var buildThumbnailsTask = new Task(BuildThumbnailsSafeThread);
			var setupUIsTask = new Task(SetupAllUIsAfterLoading);
			var finishTask = new Task(() => OnFileOperationFinished(imageModel?.FileNameFull, null, true));

			BatchProcessing([startTask, setPageViewTask, updateModelTask, buildThumbnailsTask, setupUIsTask, finishTask], false);
		}

		public override void ReloadImageModelAsync()
		{
			if (isDisposing)
			{
				return;
			}

			OnFileOperationStarted(this.FileNameCurrent, null, true);

			var resetTask = new Task(() =>
			{
				FreezeUIsSafeThread(true);
				OnBeforeChangeCurrentImageModel(ChangeType.Reset);
				this.ProvideActionWithWaitCursor(() => this.imageModelCurrent?.Reset());
				OnAfterChangeCurrentImageModel(ChangeType.Reset);
			});

			var tuneTiffAnnotationTask = new Task(() => 
			{
				tiffAnnotationOiGroupsFull =
					imageModelCurrent is null ?
					[] :
					[.. imageModelCurrent.GetTiffAnnotationOiGroups().Where(x => !string.IsNullOrEmpty(x))];

				TiffAnnotationOiGroupsForView = [.. tiffAnnotationOiGroupsFull];

				OnTiffAnnotationEvent(null, ModificationType.JustNotify);
			});

			var buildThumbnailsTask = new Task(BuildThumbnailsSafeThread);
			var setupUIsTask = new Task(SetupAllUIsAfterLoading);
			void lastProcess() => OnFileOperationFinished(this.FileNameCurrent, null, true);

			BatchProcessing([resetTask, tuneTiffAnnotationTask, buildThumbnailsTask, setupUIsTask], false, lastProcess);
		}

		public override void ClearImageModelChanges()
		{
			OnBeforeChangeCurrentImageModel(ChangeType.ClearChanges);
			imageModelCurrent?.ClearChanges();
			OnAfterChangeCurrentImageModel(ChangeType.ClearChanges);
		}

		public override void AddExtraFileToCurrentImageModelAsync(string extraFileName, int pageNumber = -1)
		{
			if (isDisposing || !canAddExtraFiles)
			{
				return;
			}

			OnFileOperationStarted(this.FileNameCurrent, extraFileName, true);
			var success = false;

			ImageModel extra = null;

			var addTask = new Task(() =>
			{
				FreezeUIsSafeThread(true);

				success = !(imageModelCurrent is null) && imageModelCurrent.AddExtraFile(extraFileName, pageNumber);

				if (success)
				{
					extra = imageModelCurrent.ImageModelsExtra.Last();

					extra.ChosenPagesChanged += StartGetApplyStateAndCheckButtonApplyToSafeThread;
					extra.ChosenPagesChanged += StartRebuildThumbnailsAndComboboxPagesSafeThread;
					extra.ChosenPagesChanged += panelSelectionMultiple.SetTextBoxPagesMulipleSelectedTextSafeThread;
					extra.SelectedMultiplePagesChanged += panelSelectionMultiple.SetTextBoxPagesMulipleSelectedTextSafeThread;

					RegisterUndoObject(new UndoExtraModelAdd(extra, pageNumber));
				}
				else
				{
					this.SafeThreadInvoke(() =>
						MessageBox.Show(this, cannotAddNoImageName, attentionName, MessageBoxButtons.OK));
				}
			});

			var buildThumbnailsTask = new Task( () => 
			{
				if (success)
				{
					BuildThumbnailsSafeThread();
				}
			});

			var tuneComboboxPagesTask = new Task(() =>
			{
				if (success)
				{
					SetupComboboxPagesSafeThread();

					var extraPages = extra.PagesChosen.Where(x => x.ImageModelParent == extra);

					if (extraPages.Any())
					{
						extraPages.First().IsSelectedSingle = true;//переходим на первую страницу экстра модели
					}
				}

				FreezeUIsSafeThread(false);
				OnFileOperationFinished(FileNameCurrent, extraFileName, success);
			});

			void lastProcess() => OnFileOperationFinished(this.FileNameCurrent, extraFileName, success);

			BatchProcessing([addTask, buildThumbnailsTask, tuneComboboxPagesTask], false, lastProcess);
		}

		public override void SaveImageModelToFileAsync(string newFileName, bool useMark, string mark, TiffAnnotationView tav = null)
		{
			if (isDisposing)
			{
				return;
			}

			tav ??= TiffAnnotationView.NotFiltering;

			if (
				string.IsNullOrEmpty(newFileName) ||
				imageModelCurrent is null ||
				(imageModelCurrent.FileError && imageModelCurrent.SourceType != SourceType.BytesSource) ||
				imageModelCurrent.ImageFailed && newFileName == imageModelCurrent.FileNameFull ||
				imageModelCurrent.IsPlainImage && imageModelCurrent.ImageFileFormatChosen == imageModelCurrent.ImageFileFormatOrigin && newFileName == imageModelCurrent.FileNameFull ||
				!(imageModelCurrent.ImageFailed || imageModelCurrent.PagesChosen.Any()) ||
				false)
			{
				this.SafeThreadInvoke(() => MessageBox.Show(this, cannotSaveName, attentionName, MessageBoxButtons.OK));
				return;
			}

			var imageFileFormat = imageModelCurrent.ImageFileFormatChosen;
			newFileName = CheckExtensionAndBuildRightFileName(newFileName, imageFileFormat);

			OnFileOperationStarted(newFileName, null, true);
			var success = false;

			var saveTask = new Task(() =>
			{
				FreezeUIsSafeThread(true);
				pageModelCurrent?.DeselectAllStamps();
				pageModelCurrent?.DeselectAllTiffAnnotations();

				if (imageModelCurrent.IsPlainImage && imageModelCurrent.ImageFileFormatChosen == imageModelCurrent.ImageFileFormatOrigin)
				{
					success = CopyPlainImageSafeThread(newFileName);
				}
				else if (imageModelCurrent.ImageFailed)
				{
					success = CopyNotImageSafeThread(ref newFileName);
				}
				else
				{
					success = SaveImageSafeThread(newFileName, useMark, mark, tav);
				}
			});

			var updateModelTask = new Task(() =>
			{
				if (success)
				{
					if (pageModelCurrent is PageModel pmLast && savePageView)
					{
						SetPageViewStateSafeThread(pmLast);
					}

					UpdateCurrentImageModel(newFileName, true);
				}
			});

			var buildThumbnailsTask = new Task(() =>
			{
				if (success)
				{
					BuildThumbnailsSafeThread();
				}
			});

			var setupUIsTask = new Task(() =>
			{
				if (success)
				{
					SetupAllUIsAfterLoading();
				}
			});

			void lastProcess() => OnFileOperationFinished(newFileName, null, success);

			BatchProcessing([saveTask, updateModelTask, buildThumbnailsTask, setupUIsTask], false, lastProcess);
		}

		public override void ReportProcess(int progress)
		{
			if (isDisposing)
			{
				return;
			}

			var show = progress > 0 && progress < 100;

			progressBarApply.SafeThreadInvoke(() =>
			{
				progressBarApply.Value = progress;
				progressBarApply.Visible = show;
			});

			this.SafeThreadInvoke(() => this.UseWaitCursor = show);
		}

		public override void BatchProcessing(List<Task> tasks, bool isParallel, Action lastProcess = null)
		{
			if (isDisposing)
			{
				return;
			}

			if (tasks?.Count == 0)
			{
				lastProcess?.Invoke();
				return;
			}

			var ind = 0;
			var startProgress = 10;
			var delta = (100 - startProgress) / (double)tasks.Count;

			ReportProcess(startProgress);

			if (isParallel)
			{
				foreach (var t in tasks)
				{
					if (!(t.IsCanceled || t.IsCompleted || t.IsFaulted))
					{
						t.Start();
						t.ContinueWith(x =>
						{
							System.Threading.Interlocked.Increment(ref ind);
							ReportProcess(startProgress + (int)(ind * delta));
						});
					}
				}

				Task.Factory.ContinueWhenAll([.. tasks], ts => lastProcess?.Invoke());
			}
			else
			{
				var t = tasks[0];

				if (!(t.IsCanceled || t.IsCompleted || t.IsFaulted))
				{
					t.Start();
					t.ContinueWith(taskCont);
				}

				void taskCont(Task t)
				{
					System.Threading.Interlocked.Increment(ref ind);
					ReportProcess(startProgress + (int)(ind * delta));

					if (ind < tasks.Count)
					{
						var newTask = tasks[ind];
						newTask.Start();
						newTask.ContinueWith(taskCont);
					}
					else
					{
						lastProcess?.Invoke();
					}
				}
			}
		}

		public override void PrintPage(PageModel pm, bool fitScale)
		{
			if (isDisposing || pm is null)
			{
				return;
			}

			var printPreviewDialog = new PrintPreviewDialog
			{
				Document = new System.Drawing.Printing.PrintDocument(),
			};

			printPreviewDialog.SetupPrintPreviewDialog();
			var pageSettingsCurrent = new PageSettingsQuick(printPreviewDialog.Document.DefaultPageSettings); 

			printPreviewDialog.Document.PrintPage += (o1, e1) =>
			{
				var pea = new PaintEventArgs(e1.Graphics, e1.PageBounds);
				pea.PrintPageModel(
					pageSettingsCurrent, 
					pm, 
					fitScale, 
					PrintOrientation.Auto, 
					PrintArea.Page, 
					tiffAnnotationViewCurrent,
					true, 
					false, 
					out _);
			};

			printPreviewDialog.ShowDialog();
		}

		public override void SetDocumentsCount(int documentsCount)
		{
			if (isDisposing)
			{
				return;
			}

			this.documentsCount = documentsCount;
			StartGetApplyStateAndCheckButtonApplyToSafeThread();
		}

		public override void UnsubscribeFromEvents(ImageModel im)
		{
			if (im is not null)
			{
				im.DocumentNameChanged -= SetupInfoLabelSafeThread;
				im.ChosenPagesChanged -= StartGetApplyStateAndCheckButtonApplyToSafeThread;
				im.ChosenPagesChanged -= StartRebuildThumbnailsAndComboboxPagesSafeThread;
				im.ChosenPagesChanged -= panelSelectionMultiple.SetTextBoxPagesMulipleSelectedTextSafeThread;
				im.SelectedMultiplePagesChanged -= panelSelectionMultiple.SetTextBoxPagesMulipleSelectedTextSafeThread;
			}
		}

		public override FlowLayoutPanel SetFlowLayoutPanelViewToolsOut(Control outerControl) =>
			flowLayoutPanelViewTools.SetPanelOut(outerControl, ref useViewTools);
		public override FlowLayoutPanel SetFlowLayoutPanelSaveToolsOut(Control outerControl) =>
			flowLayoutPanelSaveTools.SetPanelOut(outerControl, ref useSaveTools);
		public override FlowLayoutPanel SetFlowLayoutPanelInfoToolsOut(Control outerControl) =>
			flowLayoutPanelInfoTools.SetPanelOut(outerControl, ref useInfoTools);

		public static string GetAnotationTypeName(ExtraObjectsSaveType annotationSaveType)
		{
			return annotationSaveType switch
			{
				ExtraObjectsSaveType.Lose => loseAnnotationsName,
				ExtraObjectsSaveType.Burn => burnAnnotationsName,
				_ => keepAnnotationsName,
			};
		}

		public static string GetStampTypeName(ExtraObjectsSaveType annotationSaveType)
		{
			return annotationSaveType switch
			{
				ExtraObjectsSaveType.Lose => loseStampsName,
				_ => burnStampsName,
			};
		}

		public static string GetColorizeTypeName(ColorizeType colorizeType)
		{
			return colorizeType switch
			{
				ColorizeType.Gray => grayName,
				ColorizeType.BW => bwName,
				_ => colorizeName,
			};
		}

		public static string GetDrawSizeTypeName(DrawSizeType drawSizeType, double scale)
		{
			return drawSizeType switch
			{
				DrawSizeType.PhysicalSize => physicalSizeName,
				DrawSizeType.FitToWindow => fitToWindowName,
				DrawSizeType.FitToHeight => fitToHeightName,
				DrawSizeType.FitToWidth => fitToWidthName,
				_ => $" {Math.Round(scale * 100)}%",
			};
		}

		public static string GetImageFileFormatName(ImageFileFormat imageFileFormat) =>
			imageFileFormat == ImageFileFormat.Unknown ? "?" : $"{imageFileFormat}";
		#endregion

		#region common
		protected override void Dispose(bool disposing)
		{
			isDisposing = disposing;

			foreach (var im in imageModels?.Values)
			{
				if (im is not null && !im.IsDisposing)
				{
					UnsubscribeFromEvents(im);
					im?.Dispose(disposing);
				}
			}

			base.Dispose(disposing);
		}

		protected Point GetPointOnPageModel(PageModel pm, Point pointOnPanel) =>
			pm.GetPointOnPageFromPointOnPanel(pointOnPanel, shift, panelView.ClientSize, DrawSizeTypeScaleDisplayChosen.Type, scale);
		#endregion

		#region design
		private void InitializeComponent()
		{
			timerFragmentSelection.Tick += StartSelectFragment;
			timerResize.Tick += ResizePage;
			timerRebuildThumbnails.Elapsed += RebuildThumbnailsAndComboboxPagesSafeThread;
			timerGetApplyStateAndCheckButtonApplyTo.Elapsed += GetApplyStateAndCheckButtonApplyToSafeThread;
			timerDrawThumbnails.Tick += DrawThumbnails;
			timerWaitCursorBreaking.Elapsed += BreakWaitCursorSafeThread;

			buttonFont = buttonDocumentName is null ? new Font("Microsoft sans serif", 8.25f) : buttonDocumentName.Font;

			toolTip.BackColor = Color.White;
			toolTip.OwnerDraw = true;
			toolTip.Draw += DrawToolTip;
			toolTip.Popup += SetToolTipSize;

			labelDocumentTitle.Text = documentTitleName;
			labelDocumentTitle.Width = TextRenderer.MeasureText(labelDocumentTitle.Text, labelDocumentTitle.Font).Width + 10;
			labelDocumentTitle.TextAlign = ContentAlignment.BottomCenter;
			labelDocumentTitle.Enabled = false;

			buttonDocumentName.Text = documentNameName;
			buttonDocumentName.Width = TextRenderer.MeasureText(buttonDocumentName.Text, buttonDocumentName.Font).Width + 20;
			buttonDocumentName.FlatStyle = FlatStyle.Flat;
			buttonDocumentName.FlatAppearance.BorderColor = SystemColors.Control;
			buttonDocumentName.Visible = canChangeFileName;
			buttonDocumentName.Click += ChangeDocumentName;
			toolTip.SetToolTip(buttonDocumentName, changeDocumentNameName);

			comboboxImageFileFormatType.DataSource = new ImageFileFormatDisplay[] { new ImageFileFormatDisplay(ImageFileFormat.Unknown) };
			comboboxImageFileFormatType.DisplayMember = "Name";
			comboboxImageFileFormatType.ValueMember = "Type";
			comboboxImageFileFormatType.DropDownStyle = ComboBoxStyle.DropDownList;
			comboboxImageFileFormatType.FlatStyle = FlatStyle.Popup;
			comboboxImageFileFormatType.SelectedIndexChanged += ChangeImageFileFormat;
			comboboxImageFileFormatType.SelectedIndexChanged += StartGetApplyStateAndCheckButtonApplyToSafeThread;
			comboboxImageFileFormatType.PreviewKeyDown += ProcessHotKeys;
			comboboxImageFileFormatType.Width = imageFileFormats.Select(x => TextRenderer.MeasureText(x.Name, comboboxTiffAnnotationSaveType.Font).Width).Max() + 20;

			buttonDocumentName.Height = comboboxImageFileFormatType.Height;
			labelDocumentTitle.Height = comboboxImageFileFormatType.Height;

			labelPageTitle.Text = pageTitleName;
			labelPageTitle.Width = TextRenderer.MeasureText(labelPageTitle.Text, labelPageTitle.Font).Width + 10;
			labelPageTitle.Height = comboboxImageFileFormatType.Height;
			labelPageTitle.TextAlign = ContentAlignment.BottomCenter;
			labelPageTitle.Enabled = false;

			comboboxColorizeType.DataSource = colorizeTypes;
			comboboxColorizeType.DisplayMember = "Name";
			comboboxColorizeType.ValueMember = "Type";
			comboboxColorizeType.SelectedItem = colorizeTypes.FirstOrDefault(x => x.Type == ColorizeType.Gray);
			comboboxColorizeType.DropDownStyle = ComboBoxStyle.DropDownList;
			comboboxColorizeType.FlatStyle = FlatStyle.Popup;
			comboboxColorizeType.SelectedIndexChanged += ChangeColorize;
			comboboxColorizeType.SelectedIndexChanged += StartGetApplyStateAndCheckButtonApplyToSafeThread;
			comboboxColorizeType.EnabledChanged += StartGetApplyStateAndCheckButtonApplyToSafeThread;
			comboboxColorizeType.PreviewKeyDown += ProcessHotKeys;
			comboboxColorizeType.Width = colorizeTypes
				.Select(x => TextRenderer.MeasureText(x.Name, comboboxTiffAnnotationSaveType.Font).Width).Max() + 20;

			comboboxTiffAnnotationSaveType.DataSource = tiffAnnotationSaveTypes;
			comboboxTiffAnnotationSaveType.DisplayMember = "Name";
			comboboxTiffAnnotationSaveType.ValueMember = "Type";
			comboboxTiffAnnotationSaveType.DropDownStyle = ComboBoxStyle.DropDownList;
			comboboxTiffAnnotationSaveType.FlatStyle = FlatStyle.Popup;
			comboboxTiffAnnotationSaveType.SelectedIndexChanged += ChgangeTiffAnnotationSaveType;
			comboboxTiffAnnotationSaveType.SelectedIndexChanged += StartGetApplyStateAndCheckButtonApplyToSafeThread;
			comboboxTiffAnnotationSaveType.EnabledChanged += StartGetApplyStateAndCheckButtonApplyToSafeThread;
			comboboxTiffAnnotationSaveType.PreviewKeyDown += ProcessHotKeys;
			comboboxTiffAnnotationSaveType.Width = tiffAnnotationSaveTypes
				.Select(x => TextRenderer.MeasureText(x.Name, comboboxTiffAnnotationSaveType.Font).Width).Max() + 20;

			comboboxStampSaveType.DataSource = stampSaveTypes;
			comboboxStampSaveType.DisplayMember = "Name";
			comboboxStampSaveType.ValueMember = "Type";
			comboboxStampSaveType.DropDownStyle = ComboBoxStyle.DropDownList;
			comboboxStampSaveType.FlatStyle = FlatStyle.Popup;
			comboboxStampSaveType.Visible = showSaveStamps;
			comboboxStampSaveType.SelectedIndexChanged += ChgangeStampSaveType;
			comboboxStampSaveType.SelectedIndexChanged += StartGetApplyStateAndCheckButtonApplyToSafeThread;
			comboboxStampSaveType.EnabledChanged += StartGetApplyStateAndCheckButtonApplyToSafeThread;
			comboboxStampSaveType.PreviewKeyDown += ProcessHotKeys;
			comboboxStampSaveType.Width = stampSaveTypes
				.Select(x => TextRenderer.MeasureText(x.Name, comboboxStampSaveType.Font).Width).Max() + 20;

			buttonApplyTo.Text = applyToName;
			buttonApplyTo.Width = TextRenderer.MeasureText(buttonApplyTo.Text, buttonApplyTo.Font).Width + 20;
			buttonApplyTo.FlatStyle = FlatStyle.Flat;
			buttonApplyTo.FlatAppearance.BorderColor = SystemColors.Control;
			buttonApplyTo.Height = comboboxImageFileFormatType.Height;
			buttonApplyTo.Click += ApplyChangedSaveParameters;
			buttonApplyTo.PreviewKeyDown += ProcessHotKeys;

			buttonUndo.SetButtonStyle(Resources.ImageUndo, showUndoRedo);
			var m = buttonUndo.Margin;
			buttonUndo.Margin = new Padding(m.Left, m.Top, m.Right +8, m.Bottom);//подстройка под размеры кнопок undo/redo в архиве документов
			buttonUndo.Click += Undo;
			buttonUndo.MouseHover += BuildUndoRedoToolTip;

			buttonRedo.SetButtonStyle(Resources.ImageRedo, showUndoRedo);
			buttonRedo.Margin = buttonUndo.Margin;//подстройка под размеры кнопок undo/redo в архиве документов
			buttonRedo.Click += Redo;
			buttonRedo.MouseHover += BuildUndoRedoToolTip;

			buttonShowThumbnails.SetButtonStyle(Resources.ImageShowThumbnails);
			buttonShowThumbnails.BackColor = SystemColors.ButtonHighlight;
			buttonShowThumbnails.Click += (o, e) => IsButtonShowThumbnailsOn = !IsButtonShowThumbnailsOn;
			buttonShowThumbnails.PreviewKeyDown += ProcessHotKeys;
			toolTip.SetToolTip(buttonShowThumbnails, showThumbnailsName);

			buttonPreviousPage.SetButtonStyle(Resources.ImagePreviousPage);
			buttonPreviousPage.Click += PageBack;
			toolTip.SetToolTip(buttonPreviousPage, previousPageName);

			comboboxPages.DisplayMember = "PageNumberDisplayedSimple";
			comboboxPages.DropDownStyle = ComboBoxStyle.DropDown;
			comboboxPages.FlatStyle = FlatStyle.Popup;
			comboboxPages.Width = 20;
			comboboxPages.AutoCompleteSource = AutoCompleteSource.CustomSource;
			comboboxPages.AutoCompleteMode = AutoCompleteMode.Suggest;
			comboboxPages.SelectedIndexChanged += SelectPageOnCombobox;
			comboboxPages.PreviewKeyDown += (o, e) => enterOnComboboxPages = e.KeyCode == Keys.Enter;
			comboboxPages.KeyDown += EnterPageNumber;
			comboboxPages.Click += (o, e) => comboboxPages.DroppedDown = true;

			buttonNextPage.SetButtonStyle(Resources.ImageNextPage);
			buttonNextPage.Click += PageForward;
			toolTip.SetToolTip(buttonNextPage, nextPageName);

			comboboxDrawSizeType.Visible = canScale;
			comboboxDrawSizeType.Items.AddRange(drawSizeTypes);
			comboboxDrawSizeType.DisplayMember = "Name";
			comboboxDrawSizeType.ValueMember = "Type";
			comboboxDrawSizeType.DropDownStyle = ComboBoxStyle.DropDown;
			comboboxDrawSizeType.FlatStyle = FlatStyle.Popup;
			comboboxDrawSizeType.SelectedItem = drawSizeTypes.FirstOrDefault(x => x.Type == DrawSizeType.FitToWidth);
			comboboxDrawSizeType.SelectedIndexChanged += AfterDrawSizeTypeChanged;
			comboboxDrawSizeType.KeyDown += EnterNewScale;
			comboboxDrawSizeType.Click += (o, e) => comboboxDrawSizeType.DroppedDown = true;
			comboboxDrawSizeType.Width = drawSizeTypes
				.Select(x => TextRenderer.MeasureText(x.Name, comboboxDrawSizeType.Font).Width).Max() + 20;

			buttonZoomIn.SetButtonStyle(Resources.ImageSizeUp, canScale);
			buttonZoomIn.Click += ZoomIn;
			toolTip.SetToolTip(buttonZoomIn, zoomInName);

			buttonZoomOut.SetButtonStyle(Resources.ImageSizeDown, canScale);
			buttonZoomOut.Click += ZoomOut;
			toolTip.SetToolTip(buttonZoomOut, zoomOutName);

			buttonRotateL.SetButtonStyle(Resources.ImageRotateL);
			buttonRotateL.Click += RotateL;
			buttonRotateL.PreviewKeyDown += ProcessHotKeys;
			toolTip.SetToolTip(buttonRotateL, rotateLName);

			buttonRotateR.SetButtonStyle(Resources.ImageRotateR);
			buttonRotateR.Click += RotateR;
			buttonRotateR.PreviewKeyDown += ProcessHotKeys;
			toolTip.SetToolTip(buttonRotateR, rotateRName);

			buttonFlipX.SetButtonStyle(Resources.ImageFlipX, canFlipPage);
			buttonFlipX.Click += FlipX;
			buttonFlipX.PreviewKeyDown += ProcessHotKeys;
			toolTip.SetToolTip(buttonFlipX, flipXName);

			buttonFlipY.SetButtonStyle(Resources.ImageFlipY, canFlipPage);
			buttonFlipY.Click += FlipY;
			buttonFlipY.PreviewKeyDown += ProcessHotKeys;
			toolTip.SetToolTip(buttonFlipY, flipYName);

			panelSelectionMultiple.Visible = canSelectPagesMultiple;
			panelSelectionMultiple.CanDeletePagesOnContentMenu = canEdit;
			panelSelectionMultiple.ShowButtonPagesSelectedMultipleApply = true;
			panelSelectionMultiple.AfterSelectedMultiple += (o, e) => panelView.Focus();
			panelSelectionMultiple.DeleteSelectetPages += DeleteSelectedPages;

			buttonSelectFragment.SetButtonStyle(Resources.ImageOutline, canSelectFragment);
			buttonSelectFragment.Click += (o, e) => IsButtonSelectFragmentOn = !IsButtonSelectFragmentOn;
			buttonSelectFragment.PreviewKeyDown += ProcessHotKeys;
			toolTip.SetToolTip(buttonSelectFragment, selectFragmentName);

			flowLayoutPanelSaveTools.AutoSize = true;
			flowLayoutPanelSaveTools.Dock = DockStyle.Fill;
			flowLayoutPanelSaveTools.Controls.Add(labelDocumentTitle);
			flowLayoutPanelSaveTools.Controls.Add(buttonDocumentName);
			flowLayoutPanelSaveTools.Controls.Add(comboboxImageFileFormatType);
			flowLayoutPanelSaveTools.Controls.Add(labelPageTitle);
			flowLayoutPanelSaveTools.Controls.Add(comboboxColorizeType);
			flowLayoutPanelSaveTools.Controls.Add(comboboxTiffAnnotationSaveType);
			flowLayoutPanelSaveTools.Controls.Add(comboboxStampSaveType);
			flowLayoutPanelSaveTools.Controls.Add(buttonApplyTo);
			flowLayoutPanelSaveTools.PreviewKeyDown += ProcessHotKeys;

			flowLayoutPanelViewTools.AutoSize = true;
			flowLayoutPanelViewTools.Dock = DockStyle.Fill;
			flowLayoutPanelViewTools.Controls.Add(buttonUndo);
			flowLayoutPanelViewTools.Controls.Add(buttonRedo);
			flowLayoutPanelViewTools.Controls.Add(buttonShowThumbnails);
			flowLayoutPanelViewTools.Controls.Add(buttonPreviousPage);
			flowLayoutPanelViewTools.Controls.Add(comboboxPages);
			flowLayoutPanelViewTools.Controls.Add(buttonNextPage);
			flowLayoutPanelViewTools.Controls.Add(comboboxDrawSizeType);
			flowLayoutPanelViewTools.Controls.Add(buttonZoomIn);
			flowLayoutPanelViewTools.Controls.Add(buttonZoomOut);
			flowLayoutPanelViewTools.Controls.Add(buttonRotateL);
			flowLayoutPanelViewTools.Controls.Add(buttonRotateR);
			flowLayoutPanelViewTools.Controls.Add(buttonFlipX);
			flowLayoutPanelViewTools.Controls.Add(buttonFlipY);
			flowLayoutPanelViewTools.Controls.Add(panelSelectionMultiple);
			flowLayoutPanelViewTools.Controls.Add(buttonSelectFragment);
			flowLayoutPanelViewTools.PreviewKeyDown += ProcessHotKeys;

			labelInfo.Name = "labelInfo";
			labelInfo.AutoSize = true;
			labelInfo.Margin = new Padding();

			progressBarApply.Name = "progressBarApply";
			progressBarApply.AutoSize = true;
			progressBarApply.Margin = new Padding();
			progressBarApply.Visible = false;

			flowLayoutPanelInfoTools.AutoSize = true;
			flowLayoutPanelInfoTools.Dock = DockStyle.Fill;
			flowLayoutPanelInfoTools.Controls.Add(labelInfo);
			flowLayoutPanelInfoTools.Controls.Add(progressBarApply);

			listViewThumbnails.AutoSize = true;
			listViewThumbnails.BorderStyle = BorderStyle.Fixed3D;
			listViewThumbnails.BackColor = Color.AliceBlue;
			listViewThumbnails.Dock = DockStyle.Fill;
			listViewThumbnails.BorderStyle = BorderStyle.FixedSingle;
			listViewThumbnails.View = View.Tile;
			listViewThumbnails.OwnerDraw = true;
			listViewThumbnails.MultiSelect = false;
			listViewThumbnails.AutoArrange = true;
			listViewThumbnails.ListViewItemSorter = new ListViewComparer();
			listViewThumbnails.GotFocus += (o, e) => panelView.Focus();//иначе на listViewThumbnails запускается "встроенная" обработка HotKeys
			listViewThumbnails.Scroll += StartDrawThumbnails;
			listViewThumbnails.MouseWheel += StartDrawThumbnails;
			listViewThumbnails.DrawItem += DrawThumbnailListViewItem;
			listViewThumbnails.MouseUp += BuildThumbnailContextMenu;
			listViewThumbnails.MouseDown += SelectPageOnThumbnailClick;
			listViewThumbnails.TileSize = new Size(
				ImageModel.ThumbnailSize.Width + ImageModel.ThumbnailMargin * 2,
				ImageModel.ThumbnailSize.Height + ImageModel.ThumbnailMargin * 4);

			panelView.Dock = DockStyle.Fill;
			panelView.BackColor = Color.AliceBlue;
			panelView.BorderStyle = BorderStyle.FixedSingle;
			panelView.AutoScroll = false;
			panelView.Resize += StartResizing;
			panelView.Paint += PaintPageModel;
			panelView.MouseEnter += CheckCursor;
			panelView.MouseDown += StartMoveOrThenFragmentSelect;
			panelView.MouseMove += MovingOrFragmentSelecting;
			panelView.MouseMove += ShowScroll;
			panelView.MouseUp += FinishMovingOrFragmentSelecting;
			panelView.MouseUp += BuildPagePanelContextMenu;
			panelView.MouseLeave += ReleaseAllExtraObjectsSelections;
			panelView.PreviewKeyDown += ProcessHotKeys;
			panelView.MouseWheel += ScaleOrMoveByWheel;
			panelView.DoubleClick += FitAndCenteringPage;

			hScrollBar.Location = new Point(0, panelView.Height - 5);
			hScrollBar.Height = 5;
			hScrollBar.ValueChanged += ScrollToShift;

			vScrollBar.Location = new Point(panelView.Width - scrollSize - 5);
			vScrollBar.Width = 5;
			vScrollBar.ValueChanged += ScrollToShift;

			panelView.Controls.Add(hScrollBar);
			panelView.Controls.Add(vScrollBar);

			splitContainerPage.Dock = DockStyle.Fill;
			splitContainerPage.FixedPanel = FixedPanel.Panel1;
			splitContainerPage.Panel1MinSize = 50;
			splitContainerPage.Panel1.Controls.Add(listViewThumbnails);
			splitContainerPage.Panel2.Controls.Add(panelView);
			splitContainerPage.PreviewKeyDown += ProcessHotKeys;

			panelSplit.Dock = DockStyle.Fill;
			panelSplit.AutoScroll = true;
			panelSplit.Controls.Add(splitContainerPage);
			splitContainerPage.SplitterDistance = 150;

			tableLayoutPanelMain.Dock = DockStyle.Fill;
			tableLayoutPanelMain.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
			tableLayoutPanelMain.RowStyles.Add(new RowStyle(SizeType.AutoSize));
			tableLayoutPanelMain.Controls.Add(flowLayoutPanelSaveTools, 0, 0);
			flowLayoutPanelSaveTools.Visible = useSaveTools;
			tableLayoutPanelMain.RowStyles.Add(new RowStyle(SizeType.AutoSize));
			tableLayoutPanelMain.Controls.Add(flowLayoutPanelViewTools, 0, 1);
			flowLayoutPanelViewTools.Visible = useViewTools;
			tableLayoutPanelMain.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
			tableLayoutPanelMain.Controls.Add(panelSplit, 0, 2);
			tableLayoutPanelMain.RowStyles.Add(new RowStyle(SizeType.Absolute, progressBarApply.Height));
			tableLayoutPanelMain.Controls.Add(flowLayoutPanelInfoTools, 0, 3);
			flowLayoutPanelInfoTools.Visible = useInfoTools;

			this.Controls.Add(tableLayoutPanelMain);
			this.AutoScroll = true;
			this.AutoScaleMode = AutoScaleMode.Font;
			this.Text = documentImageEditorControlName;
			this.DoubleBuffered = true;
			this.PreviewKeyDown += ProcessHotKeys;
		}

		public override void OnAfterChangeCurrentImageModel(ChangeType changeType)
		{
			if (changeType == ChangeType.New)
			{
				panelSelectionMultiple.ImageModelCurrent = imageModelCurrent;
			}

			base.OnAfterChangeCurrentImageModel (changeType);
		}

		private void DrawToolTip(object _, DrawToolTipEventArgs e)
		{
			e.DrawBackground();
			e.DrawBorder();
			e.Graphics.DrawString(e.ToolTipText, buttonFont, new SolidBrush(toolTip.ForeColor), new PointF(buttonFont.Height / 4, buttonFont.Height / 4));
		}

		private void SetToolTipSize(object _, PopupEventArgs e)
		{
			var txt = toolTip.GetToolTip(e.AssociatedControl);
			var tSize = TextRenderer.MeasureText(txt, buttonFont);
			e.ToolTipSize = new Size(tSize.Width + buttonFont.Height/2, tSize.Height + buttonFont.Height/2);
		}

		protected void FreezeUIsSafeThread(bool freeze)
		{
			if (isDisposing)
			{
				return;
			}

			this.SafeThreadInvoke(() =>
			{
				isFreezing = freeze;

				if (freeze)
				{
					UseWaitCursor = true;
				}

				buttonDocumentName.Enabled = !freeze;
				comboboxImageFileFormatType.Enabled = !freeze;
				comboboxColorizeType.Enabled = !freeze;
				comboboxTiffAnnotationSaveType.Enabled = !freeze;
				comboboxStampSaveType.Enabled = !freeze;
				buttonApplyTo.Enabled = !freeze;
				buttonUndo.Enabled = !freeze;
				buttonRedo.Enabled = !freeze;

				buttonShowThumbnails.Enabled = !freeze;
				buttonPreviousPage.Enabled = !freeze;
				comboboxPages.Enabled = !freeze;
				buttonNextPage.Enabled = !freeze;
				comboboxDrawSizeType.Enabled = !freeze;
				buttonZoomOut.Enabled = !freeze;
				buttonZoomIn.Enabled = !freeze;
				buttonRotateL.Enabled = !freeze;
				buttonRotateR.Enabled = !freeze;
				buttonFlipX.Enabled = !freeze;
				buttonFlipY.Enabled = !freeze;
				buttonSelectFragment.Enabled = !freeze;
				panelSelectionMultiple.Enabled = !freeze;
				panelSelectionMultiple.CanProcess = !freeze;

				if (!(freeze || pageModelCurrent is null))
				{
					SetupButtonSetColorizeAndComboboxesSaveType();
					SetupButtonsUndoRedoSafeThread();
					StartGetApplyStateAndCheckButtonApplyToSafeThread();
					StartRebuildThumbnailsAndComboboxPagesSafeThread();

					panelView.Visible = true;
					listViewThumbnails.Visible = true;
				}
			});

			if (!freeze)
			{
				StartBreakingWaitCursorSafeThread();
			}
		}

		private void BreakWaitCursorSafeThread(object o, EventArgs e)
		{
			this.SafeThreadInvoke(() =>
			{
				timerWaitCursorBreaking.Stop();
				UseWaitCursor = false;
			});
		}

		protected void StartBreakingWaitCursorSafeThread()
		{
			this.SafeThreadInvoke(() =>
			{
				timerWaitCursorBreaking.Stop();
				timerWaitCursorBreaking.Start();
			});
		}

		public override void OnAfterChangeCurrentPageModel()
		{
			tiffAnnotationOiGroupsCurrentPage = pageModelCurrent is null ? new HashSet<string>() : pageModelCurrent.GetTiffAnnotationOiGroups();
			base.OnAfterChangeCurrentPageModel();
		}

		private void SetupAllUIsAfterLoading()
		{
			if (isDisposing)
			{
				return;
			}

			this.SafeThreadInvoke(() =>
			{
				if (!savePageView)
				{
					SetComboboxDrawSizeTypeSelectedItem(new DrawSizeTypeScaleDisplay(DrawSizeType.FitToWindow));
				}
			});

			if (imageModelCurrent is ImageModel im && im.PagesChosen.Any())
			{
				if (im.PagesChosen.FirstOrDefault(x => x.IsSelectedSingle) is null)
				{
					im.PagesChosen.First().IsSelectedSingle = true;
				}

				OnBeforeChangeCurrentPageModel();
				pageModelCurrent = im.PagesChosen.FirstOrDefault(x => x.IsSelectedSingle);
				OnAfterChangeCurrentPageModel();
			}

			FreezeUIsSafeThread(false);

			comboboxImageFileFormatType.SafeThreadInvoke(() =>
			{
				var imageFileFormats = new List<ImageFileFormatDisplay>();

				if (imageModelCurrent is not null && !imageModelCurrent.ImageFailed)
				{
					imageFileFormats.Add(new ImageFileFormatDisplay(ImageFileFormat.Tiff));
					imageFileFormats.Add(new ImageFileFormatDisplay(ImageFileFormat.Pdf));

					if (imageModelCurrent.IsPlainImage && imageModelCurrent.SourceType == SourceType.FileSource)
					{
						imageFileFormats.Add(new ImageFileFormatDisplay(imageModelCurrent.ImageFileFormatOrigin));
					}

					canChangeImageFileFormat = false;
					comboboxImageFileFormatType.DataSource = imageFileFormats;
					comboboxImageFileFormatType.SelectedItem = imageFileFormats.FirstOrDefault(x => x.Type == imageModelCurrent.ImageFileFormatChosen);
					canChangeImageFileFormat = true;
				}
				else
				{
					imageFileFormats.Add(new ImageFileFormatDisplay(ImageFileFormat.Unknown));
					canChangeImageFileFormat = false;
					comboboxImageFileFormatType.DataSource = imageFileFormats;
					comboboxImageFileFormatType.SelectedItem = imageFileFormats.FirstOrDefault(x => x.Type == ImageFileFormat.Unknown);
					canChangeImageFileFormat = true;
				}
			});

			SetupInfoLabelSafeThread();
			StartGetApplyStateAndCheckButtonApplyToSafeThread();
			panelSelectionMultiple.SetTextBoxPagesMulipleSelectedTextSafeThread();

			if (!(imageModelCurrent is null || imageModelCurrent.ImageFailed))
			{
				splitContainerPage.SafeThreadInvoke(() => splitContainerPage.Visible = true);

				comboboxDrawSizeType.SafeThreadInvoke(() =>
				{
					ApplyPageViewState();
					CenteringPageIfFitToWidthOrFitToWindowSafeThread();
				});
			}
			else
			{
				FreezeUIsSafeThread(true);

				if (!(imageModelCurrent is null || imageModelCurrent.FileError && imageModelCurrent.SourceType != SourceType.BytesSource))
				{
					isFreezing = false;
					buttonDocumentName.SafeThreadInvoke(() => buttonDocumentName.Enabled = true);
					SetupButtonsUndoRedoSafeThread();
				}

				this.SafeThreadInvoke(() =>
				{
					splitContainerPage.Visible = false;
					UseWaitCursor = false;
				});
			}

			ScrollListViewThumbnailsToPageSafeTread();
		}

		private void SetupInfoLabelSafeThread(object o = null, EventArgs e = null)
		{
			labelInfo.SafeThreadInvoke(() =>
			{
				labelInfo.Text = imageModelCurrent?.DocumentNameChosen;
				labelInfo.Refresh();
			});
		}

		private static string GetDoName(UndoAbstract do_)
		{
			var type = do_.GetType();

			var res =
				type == typeof(UndoTiffAnnotationAdd) ? annotationAddedName :
				type == typeof(UndoTiffAnnotationEdit) ? annotationEditedName :
				type == typeof(UndoTiffAnnotationRemove) ? annotationRemovedName :
				type == typeof(UndoExtraModelAdd) ? extraModelAddedName :
				type == typeof(UndoDocumentNameChanged) ? documentNameChangedName :
				type == typeof(UndoPageDelete) ? 
					((UndoPageDelete)do_).IsMultiple ? pagesDeletedMultipleName : pageDeletedName : 
				type == typeof(UndoPageRestore) ? 
					((UndoPageRestore)do_).IsMultiple ? pagesRestoredMultipleName : pageRestoredName : 
				type == typeof(UndoPageShift) ? pageShiftedName :
				type == typeof(UndoPageFlipX) ? flipXName :
				type == typeof(UndoPageFlipY) ? flipYName :
				type == typeof(UndoPageRotateL) ? rotateLName :
				type == typeof(UndoPageRotateR) ? rotateRName :
				type == typeof(UndoPageCrop) ?
					((UndoPageCrop)do_).IsUncrop ? uncropName : cropName : 
				type == typeof(UndoStampAdd) ? stampAddedName :
				type == typeof(UndoStampEdit) ? stampEditedName :
				type == typeof(UndoStampRemove) ? stampRemovedName :
				null;

			return res;
		}

		private void ScrollListViewThumbnailsToPageSafeTread()
		{
			listViewThumbnails.SafeThreadInvoke(() => 
			{
				if (pageModelCurrent is not null && GetListViewItemSafeThread(pageModelCurrent) is ListViewItem lvi)
				{
					listViewThumbnails.EnsureVisible(lvi.Index);
				}
			});
		}

		private void StartRebuildThumbnailsAndComboboxPagesSafeThread(object o = null, EventArgs e = null)
		{
			this.SafeThreadInvoke(() =>
			{
				timerRebuildThumbnails?.Stop();
				timerRebuildThumbnails?.Start();
				panelView.Focus();
			});
		}

		private void RebuildThumbnailsAndComboboxPagesSafeThread(object _, EventArgs __)
		{
			timerRebuildThumbnails?.Stop();

			if (isDisposing)
			{
				return;
			}

			lastShift = shift;//чтобы потом записать в состояние отображения последней открытой страницы, а то shift успевает измениться

			this.SafeThreadInvoke(() =>
			{
				if (imageModelCurrent is not null && imageModelCurrent.GetSortedPages().ToList() is List<PageModel> pagesSorted && pagesSorted.Any())
				{
					var i = 0;

					foreach (var pm in pagesSorted)
					{
						if (i < listViewThumbnails.Items.Count)
						{
							if (listViewThumbnails.Items[i].Tag != pm)
							{
								listViewThumbnails.Items[i].Tag = pm;
							}
						}
						else
						{
							listViewThumbnails.Items.Add(new ListViewItem() { Tag = pm });
						}
						
						i++;
					}

					while (listViewThumbnails.Items.Count > pagesSorted.Count)
					{
						listViewThumbnails.Items.RemoveAt(listViewThumbnails.Items.Count - 1);
					}

					if (pageModelCurrent is null)
					{
						var pageModelSelected = pagesSorted.FirstOrDefault(x => x.IsSelectedSingle) ?? pagesSorted.First();
						OnBeforeChangeCurrentPageModel();
						pageModelCurrent = pageModelSelected;
						OnAfterChangeCurrentPageModel();
					}

					DrawThumbnails();
					ScrollListViewThumbnailsToPageSafeTread();
				}
				else
				{
					listViewThumbnails.Items.Clear();
					OnBeforeChangeCurrentPageModel();
					pageModelCurrent = null;
					OnAfterChangeCurrentPageModel();
					panelView.CreateGraphics().Clear(panelView.BackColor);
				}

				SetupComboboxPagesSafeThread();
			});
		}

		private void SetupComboboxPagesSafeThread()
		{
			if (isDisposing)
			{
				return;
			}

			this.SafeThreadInvoke(() =>
			{
				if (imageModelCurrent is not null && imageModelCurrent.GetSortedPages().ToArray() is PageModel[] pagesSorted && pagesSorted.Any())
				{
					var selectedItem = pagesSorted.FirstOrDefault(x => x.IsSelectedSingle);

					comboboxPages.Items.Clear();
					comboboxPages.Items.AddRange(pagesSorted);
					comboboxPages.DisplayMember = "PageNumberDisplayedSimple";
					comboboxPages.Enabled = true;
					comboboxPages.SelectedItem = selectedItem is null ? null : pagesSorted.First(x => x == selectedItem);
					comboboxPages.Width =
						pagesSorted
						.Select(x => TextRenderer.MeasureText(x.PageNumberDisplayedSimple, comboboxPages.Font).Width)
						.Max() + 20;

					var acc = new AutoCompleteStringCollection();
					acc.AddRange([.. pagesSorted.Select(x => x.PageNumberDisplayedSimple)]);
					comboboxPages.AutoCompleteCustomSource = acc;
					
					buttonPreviousPage.Enabled = comboboxPages.SelectedIndex > 0;
					buttonNextPage.Enabled = comboboxPages.SelectedIndex >= 0 && comboboxPages.SelectedIndex < comboboxPages.Items.Count - 1;
				}
				else
				{
					comboboxPages.DataSource = null;
					comboboxPages.Width = 20;
					comboboxPages.Enabled = false;
					buttonPreviousPage.Enabled = false;
					buttonNextPage.Enabled = false;
				}
			});
		}

		private void SetComboboxDrawSizeTypeSelectedItem(DrawSizeTypeScaleDisplay dst)
		{
			var newDstList = drawSizeTypes.ToList();

			if (dst.IsStandard)
			{
				var std = newDstList.First(x => x.Equals(dst));//равенство значений полей
				newDstList.Remove(std);
			}

			var dstCopy = new DrawSizeTypeScaleDisplay(dst);
			newDstList.Add(dstCopy);
			newDstList.Sort();

			comboboxDrawSizeType.Items.Clear();
			comboboxDrawSizeType.Items.AddRange(newDstList.ToArray());

			canDrawPage = false;
			comboboxDrawSizeType.SelectedItem = dstCopy;
			canDrawPage = true;
		}

		private void SetStampsUIs() => comboboxStampSaveType.Enabled = pageModelCurrent is not null && pageModelCurrent.HasStamps;

		private void SetTiffAnnotationUIsSafeThread(PageModel pm) =>
			this.SafeThreadInvoke(() => comboboxTiffAnnotationSaveType.Enabled = pm is not null && pm.HasTiffAnnotations);

		private void ResetMovingAndSelection()
		{
			pageModelCurrent?.ClearSelection();
			shift = new Point();
			isFrafmentSelecting = false;
			isPageMoving = false;
			isStampMoving = false;
			isTiffAnnotationMoving = false;
			timerFragmentSelection.Stop();
			pointStart = new Point();
			pointEnd = new Point();
			locationTiffAnnotationOrStamp = new Point();
			IsButtonSelectFragmentOn = false;
		}

		private void ReleaseAllExtraObjectsSelections(object o, EventArgs e)
		{
			Cursor = Cursors.Default;
			pageModelCurrent?.DeselectAllTiffAnnotations();
			pageModelCurrent?.DeselectAllStamps();
			PaintPageModelSafeThread();
		}

		private void SetupButtonSetColorizeAndComboboxesSaveType()
		{
			if (this.InvokeRequired)
			{
				this.Invoke(SetupButtonSetColorizeAndComboboxesSaveType);
				return;
			}

			if (isDisposing || pageModelCurrent is null)
			{
				return;
			}

			comboboxColorizeType.Enabled = !pageModelCurrent.IsBWColorOrigin;
			ColorizeType colorizeType = pageModelCurrent.ColorizeTypeChosen;

			comboboxColorizeType.SelectedItem = colorizeType switch
			{
				ColorizeType.BW => colorizeTypes.FirstOrDefault(x => x.Type == ColorizeType.BW),
				ColorizeType.Gray => colorizeTypes.FirstOrDefault(x => x.Type == ColorizeType.Gray),
				_ => pageModelCurrent.IsBWColorOrigin ?
					colorizeTypes.FirstOrDefault(x => x.Type == ColorizeType.Gray) :
					colorizeTypes.FirstOrDefault(x => x.Type == ColorizeType.Colorize),
			};

			comboboxTiffAnnotationSaveType.Enabled = pageModelCurrent.HasTiffAnnotations;
			comboboxTiffAnnotationSaveType.SelectedItem = tiffAnnotationSaveTypes
				.FirstOrDefault(x => x.Type == pageModelCurrent.TiffAnnotationSaveTypeChosen);
			comboboxStampSaveType.Enabled = pageModelCurrent.HasStamps;
			comboboxStampSaveType.SelectedItem = stampSaveTypes
				.FirstOrDefault(x => x.Type == pageModelCurrent.StampSaveTypeChosen);
			shift = pageModelCurrent.ViewState.Shift;
		}

		protected void SetupButtonsUndoRedoSafeThread()
		{
			if (isDisposing)
			{
				return;
			}

			buttonUndo.SafeThreadInvoke(() => buttonUndo.Enabled = !(imageModelCurrent is null) && imageModelCurrent.Undos.Any());
			buttonRedo.SafeThreadInvoke(() => buttonRedo.Enabled = !(imageModelCurrent is null) && imageModelCurrent.Redos.Any());
		}

		private void CreateUndoRedoLine(ImageModel im, ContextMenuStrip cm, UndoAbstract undoRedo, bool isRedo, int index, string text)
		{
			var menuUndoRedo = new ToolStripMenuItem { Text = text };
			cm.Items.Add(menuUndoRedo);
			var undosRedos = isRedo ? im.Redos : im.Undos;
			var undosRedosR = isRedo ? im.Undos : im.Redos;
			var basicColor = menuUndoRedo.BackColor;
			var selectedColor = Color.FromArgb( 128, 144, 200, 246);

			if (index == 1)
			{
				menuUndoRedo.BackColor = selectedColor; 
			}

			menuUndoRedo.Click += (_, __) =>
			{
				if (!isFreezing)
				{
					while (undosRedos.Contains(undoRedo))
					{
						if (undosRedos.Peek() != undoRedo)
						{
							var doObject = undosRedos.Pop();
							var doRobject = doObject.MakeRedoObject();

							if (!(doRobject is null))
							{
								if (!(doRobject is UndoStop))
								{
									undosRedosR.Push(doRobject);
								}
								else
								{
									undosRedosR.Clear();
								}
							}

							doObject?.Undo();
						}
						else if (isRedo)
						{
							Redo();
						}
						else
						{
							Undo();
						}
					}
				}
			};

			menuUndoRedo.MouseEnter += (o, e) =>
			{
				for (var i = 2; i < cm.Items.Count; i++)
				{
					cm.Items[i].BackColor = (i == 2 || i <= index) ? selectedColor : basicColor;
				}
			};
		}

		private void BuildUndoRedoToolTip(object o, EventArgs _)
		{
			if (o is Button b && imageModelCurrent is ImageModel im)
			{
				var isRedo = b == buttonRedo;
				var isUndo = b == buttonUndo;
				var undosRedos = isUndo ? im.Undos : isRedo ? im.Redos : null;

				if (!(undosRedos is null) && undosRedos.Any())
				{
					var cm = new ContextMenuStrip() { ShowImageMargin = false, BackColor = SystemColors.Control };
					var title = isRedo ? redoName : undoName;
					CreateUndoRedoLine(im, cm, undosRedos.Peek(), isRedo, 0, title);
					cm.MouseLeave += (__, ___) => cm.Close();

					var i = 1;

					foreach (var undoRedo in undosRedos.ToList())
					{
						if (i == 1)
						{
							cm.Items.Add(new ToolStripSeparator());
						}

						var text = isRedo ? GetDoName(undoRedo.MakeRedoObject()) : GetDoName(undoRedo);
						CreateUndoRedoLine(im, cm, undoRedo, isRedo, i++, text);
					}

					b.Click += (_, __) => cm.Close();

					cm.Show(b, new Point(b.Width, b.Height));
				}
			}
		}

		private void BuildThumbnailsSafeThread()
		{
			if (isDisposing)
			{
				return;
			}

			this.SafeThreadInvoke(() =>
			{
				panelView.Visible = false;
				listViewThumbnails.Items.Clear();
				comboboxPages.DataSource = null;

				if (!(imageModelCurrent?.PagesChosen is null))
				{
					var pages = imageModelCurrent.GetSortedPages().ToList();

					foreach (var pm in pages)
					{
						pm.SelectedSingleChanged -= OnPageSelectedSingleChangedSafeThread;
						pm.SelectedMultipleChanged -= OnPageSelectedMultipleChangedSafeThread;
					}

					listViewThumbnails.Items.AddRange([.. pages.Select(x => new ListViewItem() { Tag = x })]);

					foreach (var pm in pages)
					{
						pm.SelectedSingleChanged += OnPageSelectedSingleChangedSafeThread;
						pm.SelectedMultipleChanged += OnPageSelectedMultipleChangedSafeThread;
					}
				}
			});
		}

		private void OnPageSelectedSingleChangedSafeThread(object o, EventArgs e)
		{
			if (isDisposing)
			{
				return;
			}

			if (o is PageModel pm && GetListViewItemSafeThread(pm) is ListViewItem lvi)
			{
				if (pm.IsDisposing)
				{
					return;
				}

				this.SafeThreadInvoke(() =>
				{
					if (pm.IsSelectedSingle)
					{
						if (pageModelCurrent is PageModel pmLast && pm != pmLast)
						{
							SetPageViewStateSafeThread(pmLast);
						}

						comboboxPages.SelectedItem = pm;
						OnBeforeChangeCurrentPageModel();
						pageModelCurrent = pm;
						OnAfterChangeCurrentPageModel();

						SetupButtonSetColorizeAndComboboxesSaveType();
						ResetMovingAndSelection();
						ApplyPageViewState();
						CenteringPageIfFitToWidthOrFitToWindowSafeThread();
						ScrollListViewThumbnailsToPageSafeTread();
						PaintPageModelSafeThread();
					}
					else
					{
						RedrawThumbnail(pm);
					}
				});
			}
		}

		private void OnPageSelectedMultipleChangedSafeThread(object o, EventArgs e)
		{
			if (o is PageModel pm)
			{
				RedrawThumbnail(pm);
			}
		}
		#endregion

		#region context menu
		private void CreateSelectPageMultipleMenu(PageModel pm, ContextMenuStrip cm)
		{
			var text = pm.IsSelectedMultiple ? removeFromSelectionMultipleName : addToSelectionMultipleName;
			var menuSelectPageMultiple = new ToolStripMenuItem { Text = text };
			cm.Items.Add(menuSelectPageMultiple);

			menuSelectPageMultiple.Click += (_, __) =>
			{
				if (!isFreezing)
				{
					pm.IsSelectedMultiple = !pm.IsSelectedMultiple;
				}
			};
		}

		private void CreateCropMenuItem(PageModel pm, ContextMenuStrip cm)
		{
			var menuCrop = new ToolStripMenuItem { Text = cropName };
			cm.Items.Add(menuCrop);

			menuCrop.Click += (_, __) =>
			{
				if (!isFreezing)
				{
					var lastCrop = pm.RectangleCrop;
					pm.SetCropRectangle();
					var currentCrop = pm.RectangleCrop;
					RegisterUndoObject(new UndoPageCrop(pm, lastCrop, currentCrop));
					pm?.ClearSelection();
					isFrafmentSelecting = false;
					IsButtonSelectFragmentOn = false;
					PaintPageModelSafeThread();
				}
			};
		}

		private void CreateUncropMenuItem(PageModel pm, ContextMenuStrip cm)
		{
			var menuUncrop = new ToolStripMenuItem { Text = uncropName };
			cm.Items.Add(menuUncrop);

			menuUncrop.Click += (_, __) =>
			{
				if (!isFreezing)
				{
					var lastCrop = pm.RectangleCrop;
					pm?.ClearSelection();
					pm?.ClearCrop();
					RegisterUndoObject(new UndoPageCrop(pm, lastCrop, new Rectangle(0, 0, pm.WidthPXLOrigin, pm.HeightPXLOrigin)));
					PaintPageModelSafeThread();
				}
			};
		}

		private void CreateFitToSelectionMenuItem(ContextMenuStrip cm)
		{
			var menuFitToSelection = new ToolStripMenuItem { Text = fitToSelectionName };
			cm.Items.Add(menuFitToSelection);
			menuFitToSelection.Click += FitToSelection;
		}

		private void CreateRotateRMenu(ContextMenuStrip cm)
		{
			var menuRotateR = new ToolStripMenuItem { Text = rotateRName };
			cm.Items.Add(menuRotateR);
			menuRotateR.Click += RotateR;
		}

		private void CreateRotateLMenu(ContextMenuStrip cm)
		{
			var menuRotateL = new ToolStripMenuItem { Text = rotateLName };
			cm.Items.Add(menuRotateL);
			menuRotateL.Click += RotateL;
		}

		private void CreateFlipXMenu(ContextMenuStrip cm)
		{
			var menuFlipX = new ToolStripMenuItem { Text = flipXName };
			cm.Items.Add(menuFlipX);
			menuFlipX.Click += FlipX;
		}

		private void CreateFlipYMenu(ContextMenuStrip cm)
		{
			var menuFlipY = new ToolStripMenuItem { Text = flipYName };
			cm.Items.Add(menuFlipY);
			menuFlipY.Click += FlipY;
		}

		private void CreateDeletePageMenu(PageModel pm, ContextMenuStrip cm)
		{
			var menuDeletePage = new ToolStripMenuItem { Text = deletePageName };
			cm.Items.Add(menuDeletePage);

			menuDeletePage.Click += (_, __) =>
			{
				if (!isFreezing)
				{
					DeleteSelectedPages([pm]);
				}
			};
		}

		private void CreateShiftPageMenu(PageModel pm, ContextMenuStrip cm, bool up)
		{
			var nextPm = pm.ImageModelParent.GetNextPageModel(pm, up);

			if (!(nextPm is null) && pm != nextPm)
			{
				var menuSwapPageWithNext = new ToolStripMenuItem { Text = up ? shiftPageUpName : shiftPageDownName };
				cm.Items.Add(menuSwapPageWithNext);

				menuSwapPageWithNext.Click += (_, __) =>
				{
					if (!isFreezing)
					{
						pm.SwapWithNextPageModel(nextPm);
						RegisterUndoObject(new UndoPageShift(pm, nextPm));
						pm.ImageModelParent.ChosenPagesChanged?.Invoke(this, null);
					}
				};
			}
		}

		private void CreateAddExtraFileBeforeThisPage(PageModel pm, ContextMenuStrip cm)
		{
			var menuAddExtraFileBeforeThisPage = new ToolStripMenuItem { Text = addExtraFileBeforeThisPageName };
			cm.Items.Add(menuAddExtraFileBeforeThisPage);

			menuAddExtraFileBeforeThisPage.Click += (_, __) =>
				OnAddExtraFileBeforePage(pm);
		}

		private void CreateSetMarkerTiffAnnotationMenu(PageModel pm, ContextMenuStrip cm, Point location)
		{
			var menuSetMarkerTiffAnnotation = new ToolStripMenuItem { Text = setMarkerAnnotationName };
			cm.Items.Add(menuSetMarkerTiffAnnotation);
			menuSetMarkerTiffAnnotation.Click += (_, __) => SetMarkerTiffAnnotation(pm, location);
		}

		private void CreateSetFrameTiffAnnotationMenu(PageModel pm, ContextMenuStrip cm, Point location)
		{
			var menuSetFrameTiffAnnotation = new ToolStripMenuItem { Text = setFrameAnnotationName };
			cm.Items.Add(menuSetFrameTiffAnnotation);
			menuSetFrameTiffAnnotation.Click += (_, __) => SetFrameTiffAnnotation(pm, location);
		}

		private void CreateSetSimpleTextTiffAnnotationMenu(PageModel pm, ContextMenuStrip cm, Point location)
		{
			var menuSetSimpleTextTiffAnnotation = new ToolStripMenuItem { Text = setSimpleTextAnnotationName };
			cm.Items.Add(menuSetSimpleTextTiffAnnotation);
			menuSetSimpleTextTiffAnnotation.Click += (_, __) => SetSimpleTextTiffAnnotation(pm, location);
		}

		private void CreateSetTextWithBackgroundTiffAnnotationMenu(PageModel pm, ContextMenuStrip cm, Point location)
		{
			var menuSetTextWithBackgroundTiffAnnotation = new ToolStripMenuItem { Text = setTextWithBackgroundAnnotationName };
			cm.Items.Add(menuSetTextWithBackgroundTiffAnnotation);
			menuSetTextWithBackgroundTiffAnnotation.Click += (_, __) => SetTextWithBackgroundTiffAnnotation(pm, location);
		}

		private void CreateEditTiffAnnotationMenu(PageModel pm, ContextMenuStrip cm, Point location)
		{
			if (pm.HasTiffAnnotations && pm.TiffAnnotationSelected is TiffAnnotationModel am)
			{
				var menuEditTiffAnnotation = new ToolStripMenuItem { Text = editAnnotationName };
				cm.Items.Add(menuEditTiffAnnotation);
				menuEditTiffAnnotation.Click += (_, __) => EditTiffAnnotation(am, location);
			}
		}

		private void CreateRemoveTiffAnnotationMenu(PageModel pm, ContextMenuStrip cm)
		{
			if (pm.HasTiffAnnotations && pm.TiffAnnotationSelected is TiffAnnotationModel am)
			{
				var menuRemoveTiffAnnotation = new ToolStripMenuItem { Text = removeAnnotationName };
				cm.Items.Add(menuRemoveTiffAnnotation);
				menuRemoveTiffAnnotation.Click += (_, __) => RemoveTiffAnnotation(pm, am);
			}
		}

		private void CreateSetStampMenu(PageModel pm, ContextMenuStrip cm, SetStampType type, Point location)
		{
			var text =
				type == SetStampType.OnLocation ? setStampOnLocationName :
				type == SetStampType.FullImage ? setStampFullImageName :
				type == SetStampType.FitToImage ? setStampFitToImageName :
				null;

			var menuSetStamp = new ToolStripMenuItem { Text = text };
			cm.Items.Add(menuSetStamp);

			menuSetStamp.Click += (_, __) =>
			{
				if (!isFreezing)
				{
					var newLocation = type == SetStampType.OnLocation ? location : shift;//для больших штампов -- всегда левый верхний угол
					var p = GetPointOnPageModel(pm, newLocation);
					var sc0 = pm.Stamps.Count;
					OnSetStamp(pm, p, type);

					if (pm.Stamps.Count > sc0)//штамп был поставлен
					{
						var lastStamp = pm.Stamps.Last();
						RegisterUndoObject(new UndoStampAdd(pm, lastStamp));
					}

					comboboxStampSaveType.Enabled = pm.HasStamps;
					PaintPageModelSafeThread();
				}
			};
		}

		private void CreateRemoveStampMenu(PageModel pm, ContextMenuStrip cm)
		{
			if (pm is not null && pm.StampSelected is StampModel sm)
			{
				var menuRemoveStamp = new ToolStripMenuItem { Text = removeStampName };
				cm.Items.Add(menuRemoveStamp);
				menuRemoveStamp.Click += (_, __) => RemoveStamp(pm, sm);
			}
		}

		private void CreateCopyPageTextToClipboardMenu(PageModel pm, ContextMenuStrip cm)
		{
			if (pm.PageTextHasBeenExtracted)
			{
				if (!string.IsNullOrEmpty(pm.ExtractPageText()))
				{
					var menuCopyPageTextToClipboard = new ToolStripMenuItem { Text = copyPageTextName };
					cm.Items.Add(menuCopyPageTextToClipboard);
					menuCopyPageTextToClipboard.Click += (_, __) => Clipboard.SetText(pm.ExtractPageText());
				}
			}
			else
			{
				var menuCopyPdfTextToClipboard = new ToolStripMenuItem { Text = copyPageTextName };
				cm.Items.Add(menuCopyPdfTextToClipboard);

				menuCopyPdfTextToClipboard.Click += (_, __) =>
				{
					var location = cm.PointToScreen(new Point());
					var dialog = new ExtractPageTextDialog(this, location, pm);
					dialog.ShowDialog();
				};
			}
		}

		private void BuildThumbnailContextMenu(object o, MouseEventArgs e)
		{
			if (o is ListView lv && lv.SelectedItems.Count > 0 && lv.SelectedItems[0] is ListViewItem lvi)
			{
				if (e.Button == MouseButtons.Right && lvi.Tag is PageModel pm)
				{
					var cm = new ContextMenuStrip() { ShowImageMargin = false, BackColor = SystemColors.Control, AutoClose = true };

					if (canEdit && canSelectPagesMultiple)
					{
						CreateSelectPageMultipleMenu(pm, cm);
					}

					if (canEdit && canDeletePages)
					{
						if (imageModelCurrent.PagesChosenCount > 1)
						{
							CreateDeletePageMenu(pm, cm);
						}

						if (pm.IsSelectedMultiple)
						{
							if (pm.ImageModelParent.PagesSelectedMultiple.Count > 1 && pm.ImageModelParent.PagesNOTSelectedMultiple.Count > 0)
							{
								panelSelectionMultiple.CreateDeleteSelectedMuliplePagesMenu(cm);
							}

							if (pm.ImageModelParent.PagesNOTSelectedMultiple.Count > 0)
							{
								panelSelectionMultiple.CreateDeleteNOTSelectedMuliplePagesMenu(cm);
							}
						}
					}

					if (canEdit && canShiftPages)
					{
						CreateShiftPageMenu(pm, cm, true);
						CreateShiftPageMenu(pm, cm, false);
					}

					if (canEdit && canAddExtraFiles)
					{
						CreateAddExtraFileBeforeThisPage(pm, cm);
					}

					if (!PreventExtractPageText && imageModelCurrent is not null && 
						imageModelCurrent.ImageFileFormatOrigin == ImageFileFormat.Pdf)
					{
						CreateCopyPageTextToClipboardMenu(pm, cm);
					}

					if (cm.Items.Count > 0)
					{
						cm.Show(lv, new Point(e.X, e.Y));
					}
				}
			}
		}

		private void BuildPagePanelContextMenu(object _, MouseEventArgs e)
		{
			if (e.Button == MouseButtons.Right && pageModelCurrent is PageModel pm)
			{
				var cm = new ContextMenuStrip() { ShowImageMargin = false, BackColor = SystemColors.Control, AutoClose = true };
				var screenLocation = panelView.PointToScreen(e.Location);
				pm.ImageModelParent.UndoObjectCurrent = null;

				if (isFrafmentSelecting && pm.RectangleSelectionInner.Width > 0 && pm.RectangleSelectionInner.Height > 0)
				{
					CreateFitToSelectionMenuItem(cm);

					if (canEdit && canCrop)
					{
						CreateCropMenuItem(pm, cm);
					}

					if (canEdit && canSetTiffAnnotations && !restrictSetTiffAnnotations)
					{
						CreateSetMarkerTiffAnnotationMenu(pm, cm,screenLocation);
						CreateSetFrameTiffAnnotationMenu(pm, cm, screenLocation);
						CreateSetSimpleTextTiffAnnotationMenu(pm, cm, screenLocation);
						CreateSetTextWithBackgroundTiffAnnotationMenu(pm, cm, screenLocation);
					}
				}
				else if (IsStampSelecting && pm.StampSelected is StampModel sm && sm.SetStampType == SetStampType.OnLocation)
				{
					if (canEdit && canSetStamps)
					{
						CreateRemoveStampMenu(pm, cm);
					}
				}
				else if (IsTiffAnnotationSelecting)
				{
					if (canEdit && canSetTiffAnnotations && !restrictSetTiffAnnotations && !(pm.TiffAnnotationSelected is null))
					{
						CreateEditTiffAnnotationMenu(pm, cm, screenLocation);
						CreateRemoveTiffAnnotationMenu(pm, cm);
					}

					if (canEdit && canSetStamps)
					{
						CreateSetStampMenu(pm, cm, SetStampType.OnLocation, e.Location);
						CreateSetStampMenu(pm, cm, SetStampType.FitToImage, e.Location);
						CreateSetStampMenu(pm, cm, SetStampType.FullImage, e.Location);
					}
				}
				else
				{
					if (useViewTools)
					{
						CreateRotateRMenu(cm);
						CreateRotateLMenu(cm);
					}

					if (canEdit && canFlipPage)
					{
						CreateFlipXMenu(cm);
						CreateFlipYMenu(cm);
					}

					if (canEdit && canCrop && pm.HasBeenCroped)
					{
						CreateUncropMenuItem(pm, cm);
					}

					if (canEdit && canSetStamps)
					{
						CreateSetStampMenu(pm, cm, SetStampType.OnLocation, e.Location);
						CreateSetStampMenu(pm, cm, SetStampType.FitToImage, e.Location);
						CreateSetStampMenu(pm, cm, SetStampType.FullImage, e.Location);

						if (IsStampSelecting)
						{
							CreateRemoveStampMenu(pm, cm);
						}
					}
				}

				if (!PreventExtractPageText && imageModelCurrent is not null && 
					imageModelCurrent.ImageFileFormatOrigin == ImageFileFormat.Pdf)
				{
					CreateCopyPageTextToClipboardMenu(pm, cm);
				}

				isPageMoving = false;
				isStampMoving = false;
				isTiffAnnotationMoving = false;

				if (cm.Items.Count > 0)
				{
					cm.Show(panelView, e.Location);
				}
			}
		}
		#endregion

		#region controlling
		#region hotkeys
		private void RegisterHotKeysStandard()
		{
			RegisterHotKey(Keys.PageDown, ActionType.PageForward);
			RegisterHotKey(Keys.N | Keys.Control, ActionType.PageForward);
			RegisterHotKey(Keys.PageUp, ActionType.PageBack);
			RegisterHotKey(Keys.B | Keys.Control, ActionType.PageBack);
			RegisterHotKey(Keys.L, ActionType.RotateL);
			RegisterHotKey(Keys.L | Keys.Control, ActionType.RotateL);
			RegisterHotKey(Keys.R, ActionType.RotateR);
			RegisterHotKey(Keys.R | Keys.Control, ActionType.RotateR);
			RegisterHotKey(Keys.Add, ActionType.ZoomIn);
			RegisterHotKey(Keys.Oemplus, ActionType.ZoomIn);
			RegisterHotKey(Keys.Oemplus | Keys.Shift, ActionType.ZoomIn);
			RegisterHotKey(Keys.Subtract, ActionType.ZoomOut);
			RegisterHotKey(Keys.OemMinus, ActionType.ZoomOut);
			RegisterHotKey(Keys.Z | Keys.Control, ActionType.Undo);
			RegisterHotKey(Keys.Y | Keys.Control, ActionType.Redo);
			RegisterHotKey(Keys.Delete, ActionType.RemoveExtraObjects);
			RegisterHotKey(Keys.Escape, ActionType.Unselect);
		}

		private void ProcessHotKeys(object _, PreviewKeyDownEventArgs e)
		{
			if (isDisposing)
			{
				return;
			}

			if (actionByKeys.ContainsKey(e.KeyData))
			{
				switch (actionByKeys[e.KeyData])
				{
					case ActionType.PageForward:
						PageForward();
						break;
					case ActionType.PageBack:
						PageBack();
						break;
					case ActionType.RotateL:
						RotateL();
						break;
					case ActionType.RotateR:
						RotateR();
						break;
					case ActionType.ZoomIn:
						ZoomIn();
						break;
					case ActionType.ZoomOut:
						ZoomOut();
						break;
					case ActionType.Undo:
						Undo();
						break;
					case ActionType.Redo:
						Redo();
						break;
					case ActionType.RemoveExtraObjects:
						RemoveStamp(pageModelCurrent, pageModelCurrent?.StampSelected);
						RemoveTiffAnnotation(pageModelCurrent, pageModelCurrent?.TiffAnnotationSelected);
						break;
					case ActionType.Unselect:
						if (isFrafmentSelecting)
						{
							isFrafmentSelecting = false;
							PaintPageModelSafeThread();

							if (isButtonSelectFragmentOn)
							{
								isFrafmentSelecting = true;
							}
						}
						break;
					default:
						OnRaiseHotKeyEvent(e);
						break;
				}
			}
		}
		#endregion

		#region undo/redo
		private void Undo(object o = null, EventArgs e = null)
		{
			if (isDisposing)
			{
				return;
			}

			if (imageModelCurrent is ImageModel im && im.Undos.Any())
			{
				var undoObject = im.Undos.Pop();
				var redoObject = undoObject.MakeRedoObject();

				if (!(redoObject is UndoStop))
				{
					im.Redos.Push(redoObject);
				}
				else
				{
					im.Redos.Clear();
				}

				undoObject.Undo();

				if (undoObject.NeedToRedrawPagePreview)
				{
					DrawThumbnails();
					CenteringPageIfFitToWidthOrFitToWindowSafeThread();
				}

				if (undoObject is UndoTiffAnnotationAdd uaa)
				{
					tiffAnnotationOiGroupsFull = [.. imageModelCurrent.GetTiffAnnotationOiGroups().Where(x => !string.IsNullOrEmpty(x))];
					OnTiffAnnotationEvent(uaa.Am, ModificationType.Remove);
				}
				else if (undoObject is UndoTiffAnnotationRemove uar)
				{
					tiffAnnotationOiGroupsFull.Add(uar.Am.TiffAnnotationItem.OiGroup);
					OnTiffAnnotationEvent(uar.Am, ModificationType.Add);
				}
				else if (undoObject is UndoTiffAnnotationEdit uae)
				{
					OnTiffAnnotationEvent(uae.Am, ModificationType.Edit);
				}

				SetTiffAnnotationUIsSafeThread(pageModelCurrent);
				SetStampsUIs();
				buttonRedo.Enabled = im.Redos.Any();
				buttonUndo.Enabled = im.Undos.Any();

				PaintPageModelSafeThread();
			}
		}

		private void Redo(object o = null, EventArgs e = null)
		{
			if (isDisposing)
			{
				return;
			}

			if (imageModelCurrent is ImageModel im && im.Redos.Any())
			{
				var redoObject = im.Redos.Pop();
				im.Undos.Push(redoObject.MakeRedoObject());

				redoObject.Undo();

				if (redoObject is UndoTiffAnnotationAdd uaa)
				{
					tiffAnnotationOiGroupsFull = [.. imageModelCurrent.GetTiffAnnotationOiGroups().Where(x => !string.IsNullOrEmpty(x))];
					OnTiffAnnotationEvent(uaa.Am, ModificationType.Remove);
				}
				else if (redoObject is UndoTiffAnnotationRemove uar)
				{
					tiffAnnotationOiGroupsFull.Add(uar.Am.TiffAnnotationItem.OiGroup);
					OnTiffAnnotationEvent(uar.Am, ModificationType.Add);
				}
				else if (redoObject is UndoTiffAnnotationEdit uae)
				{
					OnTiffAnnotationEvent(uae.Am, ModificationType.Edit);
				}

				if (redoObject.NeedToRedrawPagePreview)
				{
					DrawThumbnails();
					CenteringPageIfFitToWidthOrFitToWindowSafeThread();
				}

				SetTiffAnnotationUIsSafeThread(pageModelCurrent);
				SetStampsUIs();
				buttonUndo.Enabled = true;
				buttonRedo.Enabled = im.Redos.Any();

				PaintPageModelSafeThread();
			}
		}

		protected void RegisterUndoObject(UndoAbstract undoObject)
		{
			if (isDisposing)
			{
				return;
			}

			if (imageModelCurrent is ImageModel im)
			{
				im.Undos.Push(undoObject);
				im.Redos.Clear();
				buttonUndo.SafeThreadInvoke(() => buttonUndo.Enabled = true);
				buttonRedo.SafeThreadInvoke(() => buttonRedo.Enabled = false);
				OnRegisterNewUndoObject(im, undoObject);
			}
		}
		#endregion

		#region pages
		#region selection single
		protected void PageBack(object o = null, EventArgs e = null)
		{
			if (comboboxPages.SelectedIndex > 0)
			{
				comboboxPages.SelectedIndex--;
			}
		}

		private void SelectPageOnCombobox(object _, EventArgs __)
		{
			if (isDisposing)
			{
				return;
			}

			if (comboboxPages.SelectedItem is PageModel pm)
			{
				pm.IsSelectedSingle = true;
				buttonPreviousPage.Enabled = comboboxPages.SelectedIndex > 0;
				buttonNextPage.Enabled = comboboxPages.SelectedIndex >= 0 && comboboxPages.SelectedIndex < comboboxPages.Items.Count - 1;
				RedrawThumbnail(pm);
			}
		}

		protected void PageForward(object o = null, EventArgs e = null)
		{
			if (comboboxPages.SelectedIndex >= 0 && comboboxPages.SelectedIndex < comboboxPages.Items.Count - 1)
			{
				comboboxPages.SelectedIndex++;
			}
		}

		private void EnterPageNumber(object _, KeyEventArgs __)
		{
			comboboxPages.DroppedDown = false;

			if (enterOnComboboxPages)
			{
				enterOnComboboxPages = false;
				comboboxPages.SelectionLength = 0;
				panelView.Focus();
			}
		}

		private void SelectPageOnThumbnailClick(object o, MouseEventArgs e)
		{
			if (isDisposing)
			{
				return;
			}

			listViewThumbnails.SafeThreadInvoke(() =>
			{
				if (o is ListView lv && lv.GetItemAt(e.X, e.Y) is ListViewItem lvi && lvi.Tag is PageModel pm)
				{
					if (canSelectPagesMultiple && e.Button == MouseButtons.Left && ModifierKeys == Keys.Control)
					{
						pm.IsSelectedMultiple = !pm.IsSelectedMultiple;
						lastSelectedMultiplePage = pm.IsSelectedMultiple ? pm : null;
					}
					else if (canSelectPagesMultiple && e.Button == MouseButtons.Left && ModifierKeys == Keys.Shift)
					{
						if (lastSelectedMultiplePage is null)
						{
							lastSelectedMultiplePage = pm;
							pm.IsSelectedMultiple = !pm.IsSelectedMultiple;
						}
						else
						{
							var pageNumberStart = Math.Min(lastSelectedMultiplePage.PageNumberCurrent, pm.PageNumberCurrent);
							var pageNumberEnd = Math.Max(lastSelectedMultiplePage.PageNumberCurrent, pm.PageNumberCurrent);

							var pagesChosen = pm.ImageModelParent.PagesChosen.ToList();

							foreach (var p in pagesChosen)
							{
								p.IsSelectedMultiple = p.PageNumberCurrent >= pageNumberStart && p.PageNumberCurrent <= pageNumberEnd;
							}
						}
					}
					else if (e.Button == MouseButtons.Left)
					{
						pm.ImageModelParent.DeselectMultipleAllPages();
						lastSelectedMultiplePage = null;
					}

					pm.IsSelectedSingle = true;
				}
			});
		}
		#endregion

		protected void DeleteSelectedPages(List<PageModel> selected)
		{
			bool pageModelHasBeenChanged = false;

			if (pageModelCurrent is null || (selected.Any() && selected.Contains(pageModelCurrent)))//если текущая страница среди удаляемых
			{
				var newPm = //либо сразу после последней выделенной, либо последняя из невыделенных
					imageModelCurrent.GetNextPageModel(selected.Last(), false) ??
					imageModelCurrent.GetNextPageModel(selected.Last(), true);

				while (newPm is not null && selected.Contains(newPm))
				{
					newPm = imageModelCurrent.GetNextPageModel(newPm, true);
				}

				OnBeforeChangeCurrentPageModel();
				pageModelHasBeenChanged = newPm != pageModelCurrent;
				pageModelCurrent = newPm;
				OnAfterChangeCurrentPageModel();
			}

			foreach (var pm in selected)
			{
				pm.ImageModelParent.DeletePage(pm);
			}

			RegisterUndoObject(new UndoPageDelete(selected));

			if (pageModelHasBeenChanged)
			{
				if (pageModelCurrent is null)
				{
					buttonDocumentName.Enabled = false;
					comboboxImageFileFormatType.Enabled = false;
					comboboxColorizeType.Enabled = false;
					comboboxDrawSizeType.Enabled = false;
					comboboxTiffAnnotationSaveType.Enabled = false;
					comboboxStampSaveType.Enabled = false;
					buttonApplyTo.Enabled = false;
				}
				else
				{
					SetupButtonSetColorizeAndComboboxesSaveType();
					SetupButtonsUndoRedoSafeThread();
					StartGetApplyStateAndCheckButtonApplyToSafeThread();

					pageModelCurrent.IsSelectedSingle = true;
				}
			}
		}

		protected void DeleteSelectedPages(object o, DeleteSelectedPagesEventArgs e) => 
			DeleteSelectedPages(e.PagesToDelete);
		#endregion

		#region rotate/flip
		protected void RotateL(object o = null, EventArgs e = null)
		{
			if (pageModelCurrent is not null && !isFreezing)
			{
				isFrafmentSelecting = isButtonSelectFragmentOn || false;
				RegisterUndoObject(new UndoPageRotateL(pageModelCurrent));
				pageModelCurrent.RotateL();
				CenteringPageIfFitToWidthOrFitToWindowSafeThread();
				RedrawThumbnail(pageModelCurrent);
				PaintPageModelSafeThread();
			}
		}

		protected void RotateR(object o = null, EventArgs e = null)
		{
			if (pageModelCurrent is not null && !isFreezing)
			{
				isFrafmentSelecting = IsButtonSelectFragmentOn || false;
				RegisterUndoObject(new UndoPageRotateR(pageModelCurrent));
				pageModelCurrent.RotateR();
				CenteringPageIfFitToWidthOrFitToWindowSafeThread();
				RedrawThumbnail(pageModelCurrent);
				PaintPageModelSafeThread();
			}
		}

		protected void FlipX(object o = null, EventArgs e = null)
		{
			if (pageModelCurrent is PageModel pm && !isFreezing)
			{
				isFrafmentSelecting = IsButtonSelectFragmentOn || false;
				RegisterUndoObject(new UndoPageFlipX(pm));
				pm.FlipX();
				RedrawThumbnail(pageModelCurrent);
				PaintPageModelSafeThread();
			}
		}

		protected void FlipY(object o = null, EventArgs e = null)
		{
			if (pageModelCurrent is PageModel pm && !isFreezing)
			{
				isFrafmentSelecting = IsButtonSelectFragmentOn || false;
				RegisterUndoObject(new UndoPageFlipY(pm));
				pm.FlipY();
				RedrawThumbnail(pageModelCurrent);
				PaintPageModelSafeThread();
			}
		}
		#endregion

		#region view size
		protected void CenteringPageIfFitToWidthOrFitToWindowSafeThread()
		{
			comboboxDrawSizeType.SafeThreadInvoke(() =>
			{
				if (
					!(pageModelCurrent is null) && 
					(DrawSizeTypeScaleDisplayChosen.Type == DrawSizeType.FitToWidth || DrawSizeTypeScaleDisplayChosen.Type == DrawSizeType.FitToWindow))
				{
					var drawSize = pageModelCurrent
						.GetDrawSizeForPage(panelView.Size, DrawSizeTypeScaleDisplayChosen.Type, scale);//посчитали размер, в который рисуем
					shift.X = (panelView.Width - drawSize.Width) / 2;
				}
			});
		}

		private void AfterDrawSizeTypeChanged(object _, EventArgs __)
		{
			if (isDisposing || !(pageModelCurrent is PageModel pm))
			{
				return;
			}

			isFrafmentSelecting = IsButtonSelectFragmentOn || false;

			switch (DrawSizeTypeScaleDisplayChosen.Type)
			{
				case DrawSizeType.FitToHeight:
				case DrawSizeType.FitToWidth:
				case DrawSizeType.FitToWindow:
				case DrawSizeType.PhysicalSize:
					shift = new Point();
					break;
				default:
					scale = DrawSizeTypeScaleDisplayChosen.Scale;
					break;
			}

			CenteringPageIfFitToWidthOrFitToWindowSafeThread();

			if (canDrawPage)
			{
				PaintPageModelSafeThread();
			}
		}

		protected void ZoomIn(object o = null, EventArgs e = null)
		{
			isFrafmentSelecting = IsButtonSelectFragmentOn || false;
			scale *= 1.1;
			scale = scale > scaleMaximum ? scaleMaximum : scale;
			SetComboboxDrawSizeTypeSelectedItem(new DrawSizeTypeScaleDisplay(DrawSizeType.Custom, scale));
			var drawsize = pageModelCurrent.GetDrawSizeForPage(panelView.Size, DrawSizeTypeScaleDisplayChosen.Type, scale);
			shift = shift.Minus(new Point(drawsize.Width / 2, drawsize.Height / 2).Mult(0.1));//масштабируем относительно центра документа
			AdjustShiftOnDrawSizeType(panelView.Size, drawsize, DrawSizeTypeScaleDisplayChosen.Type);//выравниваем края
			PaintPageModelSafeThread(false);
		}

		protected void ZoomOut(object o = null, EventArgs e = null)
		{
			isFrafmentSelecting = IsButtonSelectFragmentOn || false;
			scale /= 1.1;
			SetComboboxDrawSizeTypeSelectedItem(new DrawSizeTypeScaleDisplay(DrawSizeType.Custom, scale));
			var drawSize = pageModelCurrent.GetDrawSizeForPage(panelView.Size, DrawSizeTypeScaleDisplayChosen.Type, scale);
			shift = shift.Plus(new Point(drawSize.Width / 2, drawSize.Height / 2).Mult(1 - 1 / 1.1));//масштабируем относительно центра документа
			AdjustShiftOnDrawSizeType(panelView.Size, drawSize, DrawSizeTypeScaleDisplayChosen.Type);//выравниваем края
			PaintPageModelSafeThread(false);
		}

		protected void FitToSelection(object _ = null, EventArgs __ = null)
		{
			if (!isFreezing && pageModelCurrent is PageModel pm)
			{
				var selection = pm.RectangleSelectionInner;

				var sw = pm.IsRotated ? selection.Height : selection.Width;
				var sh = pm.IsRotated ? selection.Width : selection.Height;

				if (sw > 0 && sh > 0)
				{
					var oldScale = scale;
					var kw = panelView.Width / (double)sw;
					var kh = panelView.Height / (double)sh;
					scale = Math.Min(kw, kh);
					scale = scale > scaleMaximum ? scaleMaximum : scale;

					if (scale != oldScale && oldScale > 0)
					{
						var k = scale / oldScale;
						var s = selection.Location;

						switch (pageModelCurrent.RotateFlipType)
						{
							case RotateFlipType.Rotate90FlipNone:
								s = new Point(pm.HeightPXLOrigin - selection.Bottom, selection.Left);
								break;
							case RotateFlipType.Rotate180FlipNone:
								s = new Point(pm.WidthPXLOrigin - selection.Right, pm.HeightPXLOrigin - selection.Bottom);
								break;
							case RotateFlipType.Rotate270FlipNone:
								s = new Point(selection.Top, pm.WidthPXLOrigin - selection.Right);
								break;
							case RotateFlipType.RotateNoneFlipX:
								s = new Point(pm.WidthPXLOrigin - selection.Right, selection.Top);
								break;
							case RotateFlipType.Rotate90FlipX:
								s = new Point(selection.Top, selection.Left);
								break;
							case RotateFlipType.Rotate180FlipX:
								s = new Point(selection.Left, pm.HeightPXLOrigin - selection.Bottom);
								break;
							case RotateFlipType.Rotate270FlipX:
								s = new Point(pm.HeightPXLOrigin - selection.Bottom, pm.WidthPXLOrigin - selection.Right);
								break;
						}

						shift = s.Mult(-scale);
						SetComboboxDrawSizeTypeSelectedItem(new DrawSizeTypeScaleDisplay(DrawSizeType.Custom, scale));
					}
				}

				isFrafmentSelecting = false;
				IsButtonSelectFragmentOn = false;
				PaintPageModelSafeThread();
			}
		}

		private void ScaleOrMoveByWheel(object _, MouseEventArgs e)
		{
			if (isDisposing)
			{
				return;
			}

			isFrafmentSelecting = IsButtonSelectFragmentOn || false;

			var delta = e.Delta;

			if (ModifierKeys.HasFlag(Keys.Control) && canScale)
			{
				var oldScale = scale;

				if (delta > 0)
				{
					scale *= 1.1;
					scale = scale > scaleMaximum ? scaleMaximum : scale;

					if (scale > oldScale)
					{
						SetComboboxDrawSizeTypeSelectedItem(new DrawSizeTypeScaleDisplay(DrawSizeType.Custom, scale));
						shift = shift.Minus(e.Location.Minus(shift).Mult(0.1));
					}
				}
				else if (delta < 0)
				{
					scale /= 1.1;

					if (scale < oldScale)
					{
						SetComboboxDrawSizeTypeSelectedItem(new DrawSizeTypeScaleDisplay(DrawSizeType.Custom, scale));
						shift = shift.Plus(e.Location.Minus(shift).Mult(1 - 1 / 1.1));
					}
				}
			}
			else//смещаем страницу на 3% высоты панели
			{
				var sign = delta > 0 ? 1 : delta < 0 ? -1 : 0;
				var dy = (int)Math.Round(sign * panelView.Width / 33.0);
				shift = new Point(shift.X, shift.Y + dy);
			}

			PaintPageModelSafeThread();
		}

		private void EnterNewScale(object _, KeyEventArgs e)
		{
			if (e.KeyData == Keys.Enter)
			{
				var text = comboboxDrawSizeType.Text.Trim();
				text = text.Trim([' ', '%']);

				if (double.TryParse(text, out double res))
				{
					scale = res / 100;
					scale = scale > scaleMaximum ? scaleMaximum : scale;

					SetComboboxDrawSizeTypeSelectedItem(new DrawSizeTypeScaleDisplay(DrawSizeType.Custom, scale));
					PaintPageModelSafeThread();
				}

				panelView.Focus();
			}
		}

		private void FitAndCenteringPage(object _, EventArgs __)
		{
			comboboxDrawSizeType.SelectedItem = drawSizeTypes.FirstOrDefault(x => x.Type == DrawSizeType.FitToWidth);
			CenteringPageIfFitToWidthOrFitToWindowSafeThread();
			PaintPageModelSafeThread();
		}

		private void StartResizing(object _, EventArgs __)
		{
			if (isDisposing)
			{
				return;
			}

			if (pageModelCurrent is PageModel pm)
			{
				isResizing = true;

				if (pm.IsBig)
				{
					timerResize.Start();
				}
				else
				{
					ResizePage();
				}
			}
		}

		private void ResizePage(object o = null, EventArgs e = null)
		{
			if (isDisposing)
			{
				return;
			}

			isFrafmentSelecting = IsButtonSelectFragmentOn || false;
			timerResize.Stop();
			isResizing = false;
			CenteringPageIfFitToWidthOrFitToWindowSafeThread();
			PaintPageModelSafeThread();
		}
		#endregion

		#region scrolls
		private void ShowScroll(object o, EventArgs e)
		{
			if (
				o is Panel &&
				e is MouseEventArgs mea &&
				!(isStampMoving || isTiffAnnotationMoving || isPageMoving))
			{
				if (hScrollBar.Visible)
				{
					if (mea.Y > panelView.Height - scrollSize * 2)
					{
						if (hScrollBar.Height != scrollSize)
						{
							hScrollBar.Height = scrollSize;
							hScrollBar.Location = new Point(0, panelView.Height - scrollSize - 5);
						}
					}
					else if (hScrollBar.Height == scrollSize)
					{
						hScrollBar.Height = 5;
					}
				}

				if (vScrollBar.Visible)
				{
					if (mea.X > panelView.Width - scrollSize * 2)
					{
						if (vScrollBar.Width != scrollSize)
						{
							vScrollBar.Width = scrollSize;
							vScrollBar.Location = new Point(panelView.Width - scrollSize - 5, 0);
						}
					}
					else if (vScrollBar.Width != 5)
					{
						vScrollBar.Width = 5;
					}
				}
			}
		}

		private void ScrollToShift(object o, EventArgs _)
		{
			if (notManualScrollAdjusting)
			{
				return;
			}

			bool isHorizont = false;

			if (o is HScrollBar)
			{
				isHorizont = true;
			}
			else if (!(o is VScrollBar))
			{
				return;
			}

			var scrollBar = o as ScrollBar;
			var sValue = scrollBar.Value;

			var dist = isHorizont ? panelView.Width : panelView.Height;

			var kd = scrollBar.Maximum / (double)scrollBar.LargeChange;
			var d = (int)(kd * dist);
			var s = (int)((dist - d) * sValue / (double)(scrollBar.Maximum - scrollBar.LargeChange));

			shift = isHorizont ? new Point(s, shift.Y) : new Point(shift.X, s);

			PaintPageModelSafeThread();
		}

		private void AdjustScrollBars(PageModel pm)
		{
			var field = new Rectangle(shift, pm.GetDrawSizeForPage(panelView.Size, DrawSizeTypeScaleDisplayChosen.Type, scale));

			var w = Math.Max(panelView.Width, field.Right) - Math.Min(field.Left, 0);
			var kw = panelView.Width / (double)w;

			var h = Math.Max(panelView.Height, field.Bottom) - Math.Min(field.Top, 0);
			var kh = panelView.Height / (double)h;

			hScrollBar.Visible = kw < 1;
			vScrollBar.Visible = kh < 1;

			if (kw < 1)
			{
				hScrollBar.Location = new Point(0, panelView.Height - hScrollBar.Height);
				hScrollBar.Width = panelView.Width;
				hScrollBar.LargeChange = (int)(kw * hScrollBar.Maximum);
				notManualScrollAdjusting = true;
				hScrollBar.Value = shift.X > 0 ? 0 : (int)(-shift.X * (hScrollBar.Maximum / (double)w));
				notManualScrollAdjusting = false;
			}

			if (kh < 1)
			{
				vScrollBar.Location = new Point(panelView.Width - vScrollBar.Width, 0);
				vScrollBar.Height = panelView.Height;
				vScrollBar.LargeChange = (int)(kh * vScrollBar.Maximum);
				notManualScrollAdjusting = true;
				vScrollBar.Value = shift.Y > 0 ? 0 : (int)(-shift.Y * (vScrollBar.Maximum / (double)h));
				notManualScrollAdjusting = false;
			}
		}
		#endregion

		#region stamps/tiffAnnotations
		private void ShowAndProcessCreateTiffAnnotationDialog(DocumentImageEditorControlDialogBase dialog, PageModel pm, TiffAnnotationModel am)
		{
			canCheckState = true;

			if (dialog.ShowDialog() == DialogResult.OK)
			{
				isFrafmentSelecting = false;
				PaintPageModelSafeThread();
				listViewThumbnails.SafeThreadInvoke(() => RedrawThumbnail(pm));
				tiffAnnotationOiGroupsFull.Add(am.TiffAnnotationItem.OiGroup);
				OnTiffAnnotationEvent(am, ModificationType.Add);
				RegisterUndoObject(new UndoTiffAnnotationAdd(pm, am));
			}
			else
			{
				pm.RemoveTiffAnnotation(am);
				PaintPageModelSafeThread();
			}

			SetTiffAnnotationUIsSafeThread(pm);
			panelView.SafeThreadInvoke(() => panelView.Focus());
			IsButtonSelectFragmentOn = false;
		}

		private void ShowAndProcesEditTiffAnnotationDialog(DocumentImageEditorControlDialogBase dialog, TiffAnnotationModel am, Func<UndoTiffAnnotationEdit> getUndo, Action cancelAction)
		{
			canCheckState = true;

			if (dialog.ShowDialog() == DialogResult.OK)
			{
				if (!string.IsNullOrEmpty(TiffAnnotationOiGroupCurrentUser))
				{
					am.TiffAnnotationItem.OiGroup = TiffAnnotationOiGroupCurrentUser;
				}

				RegisterUndoObject(getUndo());
				OnTiffAnnotationEvent(am, ModificationType.Edit);
			}
			else
			{
				cancelAction();
				PaintPageModelSafeThread();
			}

			panelView.SafeThreadInvoke(() => panelView.Focus());
		}

		protected void SetTiffAnnotation(PageModel pm, Point location, EditorAnnotationType annotationType)
		{
			switch (annotationType)
			{
				case EditorAnnotationType.Marker:
					SetMarkerTiffAnnotation(pm, location);
					break;
				case EditorAnnotationType.Frame:
					SetFrameTiffAnnotation(pm, location);
					break;
				case EditorAnnotationType.SimpleText:
					SetSimpleTextTiffAnnotation(pm, location);
					break;
				case EditorAnnotationType.TextWithBackground:
					SetTextWithBackgroundTiffAnnotation(pm, location);
					break;
			}
		}

		private void SetMarkerTiffAnnotation(PageModel pm, Point location)
		{
			if (!isFreezing)
			{
				canCheckState = false;
				var createTiffAnnotationMarkerDialog = new TiffAnnotationMarkerDialog(this, location);
				var bounds = pm.RectangleSelectionInner;

				var am = new TiffAnnotationModel(pm, new TiffAnnotationItem(TiffAnnotationMarkType.FilledRectangle)
				{
					LrBounds = bounds,
					RgbColor1 = createTiffAnnotationMarkerDialog.ChosenColor,
				});

				if (!string.IsNullOrEmpty(TiffAnnotationOiGroupCurrentUser))
				{
					am.TiffAnnotationItem.OiGroup = TiffAnnotationOiGroupCurrentUser;
				}

				pm.AddTiffAnnotation(am);
				pm.ClearSelection();
				PaintPageModelSafeThread();

				createTiffAnnotationMarkerDialog.ColorChanged += (o, e) =>
				{
					am.TiffAnnotationItem.RgbColor1 = createTiffAnnotationMarkerDialog.ChosenColor;
					PaintPageModelSafeThread();
				};

				ShowAndProcessCreateTiffAnnotationDialog(createTiffAnnotationMarkerDialog, pm, am);
			}
		}

		private void SetFrameTiffAnnotation(PageModel pm, Point location)
		{
			if (!isFreezing)
			{
				canCheckState = false;

				var createTiffAnnotationFrameDialog = new TiffAnnotationFrameDialog(this, location);
				var bounds = pm.RectangleSelectionInner;
				var baseLenth = Math.Min(bounds.Width, bounds.Height);
				var color = createTiffAnnotationFrameDialog.ChosenColor;
				var thickness = (uint)(createTiffAnnotationFrameDialog.RelativeThickness * baseLenth / 1000);

				var am = new TiffAnnotationModel(pm, new TiffAnnotationItem(TiffAnnotationMarkType.HollowRectangle)
				{
					LrBounds = bounds,
					RgbColor1 = color,
					ULineSize = thickness < 2 ? 2 : thickness,
				});

				if (!string.IsNullOrEmpty(TiffAnnotationOiGroupCurrentUser))
				{
					am.TiffAnnotationItem.OiGroup = TiffAnnotationOiGroupCurrentUser;
				}

				pm.AddTiffAnnotation(am);
				pm.ClearSelection();
				PaintPageModelSafeThread();

				createTiffAnnotationFrameDialog.FrameChanged += (o, e) =>
				{
					am.TiffAnnotationItem.RgbColor1 = createTiffAnnotationFrameDialog.ChosenColor;
					thickness = (uint)(createTiffAnnotationFrameDialog.RelativeThickness * baseLenth / 1000);
					am.TiffAnnotationItem.ULineSize = thickness < 2 ? 2 : thickness;
					PaintPageModelSafeThread();
				};

				ShowAndProcessCreateTiffAnnotationDialog(createTiffAnnotationFrameDialog, pm, am);
			}
		}

		private void SetSimpleTextTiffAnnotation(PageModel pm, Point location)
		{
			if (!isFreezing)
			{
				canCheckState = false;

				var bounds = pm.RectangleSelectionInner;
				var createTiffAnnotationTextDialog = new TiffAnnotationTextDialog(this, location);
				var color = createTiffAnnotationTextDialog.TextColor;
				var font = createTiffAnnotationTextDialog.ChosenFont;
				var text = createTiffAnnotationTextDialog.TypedText;

				var am = new TiffAnnotationModel(pm, new TiffAnnotationItem(TiffAnnotationMarkType.TypedText)
				{
					LrBounds = bounds,
					RgbColor2 = color,
					LfFont = new LOGFONTA(font),
					OiAnoDat_AN_NEW_ROTATE_STRUCT = new AN_NEW_ROTATE_STRUCT() { Rotation = (int)RotateFlipType.RotateNoneFlipNone.Substract(pm.RotateFlipType) + 1 },
				});

				if (!string.IsNullOrEmpty(TiffAnnotationOiGroupCurrentUser))
				{
					am.TiffAnnotationItem.OiGroup = TiffAnnotationOiGroupCurrentUser;
				}

				pm.AddTiffAnnotation(am);
				pm.ClearSelection();
				PaintPageModelSafeThread();

				createTiffAnnotationTextDialog.TypedTextChanged += (o, e) =>
				{
					color = createTiffAnnotationTextDialog.TextColor;
					font = createTiffAnnotationTextDialog.ChosenFont;
					text = createTiffAnnotationTextDialog.TypedText;

					am.TiffAnnotationItem.RgbColor2 = color;
					am.TiffAnnotationItem.LfFont = new LOGFONTA(font);
					am.TiffAnnotationItem.OiAnText_OIAN_TEXTPRIVDATA = new OIAN_TEXTPRIVDATA() { SzAnoText = text, UAnoTextLength = (uint)text.Length };

					PaintPageModelSafeThread();
				};

				ShowAndProcessCreateTiffAnnotationDialog(createTiffAnnotationTextDialog, pm, am);
			}
		}

		private void SetTextWithBackgroundTiffAnnotation(PageModel pm, Point location)
		{
			if (!isFreezing)
			{
				canCheckState = false;

				var bounds = pm.RectangleSelectionInner;
				var baseLenth = Math.Min(bounds.Width, bounds.Height);
				var createTiffAnnotationTextDialog = new TiffAnnotationTextDialog(this, location, true);
				var textColor = createTiffAnnotationTextDialog.TextColor;
				var font = createTiffAnnotationTextDialog.ChosenFont;
				var text = createTiffAnnotationTextDialog.TypedText;
				var backColor = createTiffAnnotationTextDialog.FrameBackColor;
				var thickness = (uint)(createTiffAnnotationTextDialog.RelativeThickness * baseLenth / 1000);

				var am = new TiffAnnotationModel(pm, new TiffAnnotationItem(TiffAnnotationMarkType.AttachNote)
				{
					LrBounds = bounds,
					RgbColor1 = backColor,
					RgbColor2 = textColor,
					LfFont = new LOGFONTA(font),
					ULineSize = thickness < 2 ? 2 : thickness,
					OiAnoDat_AN_NEW_ROTATE_STRUCT = new AN_NEW_ROTATE_STRUCT() { Rotation = (int)RotateFlipType.RotateNoneFlipNone.Substract(pm.RotateFlipType) + 1 },
				});

				if (!string.IsNullOrEmpty(TiffAnnotationOiGroupCurrentUser))
				{
					am.TiffAnnotationItem.OiGroup = TiffAnnotationOiGroupCurrentUser;
				}

				pm.AddTiffAnnotation(am);
				pm.ClearSelection();
				PaintPageModelSafeThread();

				createTiffAnnotationTextDialog.TypedTextChanged += (o, e) =>
				{
					textColor = createTiffAnnotationTextDialog.TextColor;
					font = createTiffAnnotationTextDialog.ChosenFont;
					text = createTiffAnnotationTextDialog.TypedText;
					backColor = createTiffAnnotationTextDialog.FrameBackColor;

					am.TiffAnnotationItem.RgbColor1 = backColor;
					am.TiffAnnotationItem.ULineSize = thickness < 2 ? 2 : thickness;
					am.TiffAnnotationItem.RgbColor2 = textColor;
					am.TiffAnnotationItem.LfFont = new LOGFONTA(font);
					am.TiffAnnotationItem.OiAnText_OIAN_TEXTPRIVDATA = new OIAN_TEXTPRIVDATA() { SzAnoText = text, UAnoTextLength = (uint)text.Length };

					PaintPageModelSafeThread();
				};

				ShowAndProcessCreateTiffAnnotationDialog(createTiffAnnotationTextDialog, pm, am);
			}
		}

		private void EditMarkerTiffAnnotation(TiffAnnotationModel am, Point location)
		{
			if (!isFreezing)
			{
				canCheckState = false;

				var initialGroup = am.TiffAnnotationItem.OiGroup;
				var initialColor = am.TiffAnnotationItem.RgbColor1;

				var editTiffAnnotationMarkerDialog = new TiffAnnotationMarkerDialog(this, location, initialColor);

				editTiffAnnotationMarkerDialog.ColorChanged += (o, e) =>
				{
					am.TiffAnnotationItem.RgbColor1 = editTiffAnnotationMarkerDialog.ChosenColor;
					PaintPageModelSafeThread();
				};

				ShowAndProcesEditTiffAnnotationDialog(
					editTiffAnnotationMarkerDialog, am,
					() => new UndoTiffAnnotationEdit(am, initialGroup, null, initialColor, null, null, null),
					() => am.TiffAnnotationItem.RgbColor1 = initialColor);
			}
		}

		private void EditFrameTiffAnnotation(TiffAnnotationModel am, Point location)
		{
			if (!isFreezing)
			{
				canCheckState = false;

				var initialGroup = am.TiffAnnotationItem.OiGroup;
				var initialColor = am.TiffAnnotationItem.RgbColor1;
				var baseLenth = Math.Min(am.TiffAnnotationItem.LrBounds.Width, am.TiffAnnotationItem.LrBounds.Height);
				var initialThikness = am.TiffAnnotationItem.ULineSize;
				var relativeThickness = (int)(initialThikness * 1000 / baseLenth);
				var editTiffAnnotationFrameDialog = new TiffAnnotationFrameDialog(this, location, initialColor, relativeThickness);

				editTiffAnnotationFrameDialog.FrameChanged += (o, e) =>
				{
					am.TiffAnnotationItem.RgbColor1 = editTiffAnnotationFrameDialog.ChosenColor;
					var newThickness = editTiffAnnotationFrameDialog.RelativeThickness * baseLenth / 1000;
					am.TiffAnnotationItem.ULineSize = (uint)(newThickness < 2 ? 2 : newThickness);

					PaintPageModelSafeThread();
				};

				ShowAndProcesEditTiffAnnotationDialog(
					editTiffAnnotationFrameDialog, am,
					() => new UndoTiffAnnotationEdit(am, initialGroup, null, initialColor, null, null, null),
					() => 
					{
						am.TiffAnnotationItem.RgbColor1 = initialColor;
						am.TiffAnnotationItem.ULineSize = initialThikness;
					});
			}
		}

		private void EditTextTiffAnnotation(TiffAnnotationModel am, Point location)
		{
			if (!isFreezing)
			{
				canCheckState = true;

				var initialGroup = am.TiffAnnotationItem.OiGroup;
				var initialBackColor = am.TiffAnnotationItem.RgbColor1;
				var initialTextColor = am.TiffAnnotationItem.RgbColor2;
				var initialTextData = am.TiffAnnotationItem.OiAnText_OIAN_TEXTPRIVDATA;
				var initialText = initialTextData?.SzAnoText;
				var initialFontData = am.TiffAnnotationItem.LfFont;
				var initialFont = initialFontData is null ? null : am.TiffAnnotationItem.LfFont.GetFont();

				var editTiffAnnotationTextDialog = new TiffAnnotationTextDialog(
					this,
					location,
					am.TiffAnnotationItem.UType == TiffAnnotationMarkType.AttachNote,
					initialText,
					initialFont,
					initialTextColor,
					initialBackColor);

				editTiffAnnotationTextDialog.TypedTextChanged += (o, e) =>
				{
					am.TiffAnnotationItem.RgbColor1 = editTiffAnnotationTextDialog.FrameBackColor;
					am.TiffAnnotationItem.RgbColor2 = editTiffAnnotationTextDialog.TextColor;

					if (am.TiffAnnotationItem.OiAnText_OIAN_TEXTPRIVDATA is null)
					{
						am.TiffAnnotationItem.OiAnText_OIAN_TEXTPRIVDATA = new OIAN_TEXTPRIVDATA();
					}

					am.TiffAnnotationItem.OiAnText_OIAN_TEXTPRIVDATA.SzAnoText = editTiffAnnotationTextDialog.TypedText;
					am.TiffAnnotationItem.OiAnText_OIAN_TEXTPRIVDATA.UAnoTextLength = (uint)editTiffAnnotationTextDialog.TypedText.Length;
					am.TiffAnnotationItem.LfFont = new LOGFONTA(editTiffAnnotationTextDialog.ChosenFont);

					PaintPageModelSafeThread();
				};

				ShowAndProcesEditTiffAnnotationDialog(
					editTiffAnnotationTextDialog, am,
					() => new UndoTiffAnnotationEdit(am, initialGroup, null, initialBackColor, initialTextColor, initialText, initialFont),
					() => 
					{
						am.TiffAnnotationItem.RgbColor1 = initialBackColor;
						am.TiffAnnotationItem.RgbColor2 = initialTextColor;
						am.TiffAnnotationItem.OiAnText_OIAN_TEXTPRIVDATA = initialTextData;
						am.TiffAnnotationItem.OiAnText_OIAN_TEXTPRIVDATA.SzAnoText = initialText;
						am.TiffAnnotationItem.OiAnText_OIAN_TEXTPRIVDATA.UAnoTextLength = (uint)initialText.Length;
						am.TiffAnnotationItem.LfFont = initialFontData;
					});
			}
		}

		private void EditTiffAnnotation(TiffAnnotationModel am, Point location)
		{
			if (!isFreezing && canSetTiffAnnotations && !restrictSetTiffAnnotations && am is not null)
			{
				if (am.TiffAnnotationItem.UType == TiffAnnotationMarkType.FilledRectangle)
				{
					EditMarkerTiffAnnotation(am, location);
				}
				else if (am.TiffAnnotationItem.UType == TiffAnnotationMarkType.HollowRectangle)
				{
					EditFrameTiffAnnotation(am, location);
				}
				else if (am.TiffAnnotationItem.UType == TiffAnnotationMarkType.TypedText || am.TiffAnnotationItem.UType == TiffAnnotationMarkType.AttachNote)
				{
					EditTextTiffAnnotation(am, location);
				}
			}
		}

		private void RemoveTiffAnnotation(PageModel pm, TiffAnnotationModel am)
		{
			if (!isFreezing && canSetTiffAnnotations && !restrictSetTiffAnnotations && pm is not null && am is not null)
			{
				pm.RemoveTiffAnnotation(am);
				RegisterUndoObject(new UndoTiffAnnotationRemove(pm, am));
				tiffAnnotationOiGroupsFull = [.. imageModelCurrent.GetTiffAnnotationOiGroups().Where(x => !string.IsNullOrEmpty(x))];
				OnTiffAnnotationEvent(am, ModificationType.Remove);
				pm.SetSelectedTiffAnnotation(null);
				RedrawThumbnail(pm);
				PaintPageModelSafeThread();
				SetTiffAnnotationUIsSafeThread(pm);
			}
		}

		private void RemoveStamp(PageModel pm, StampModel sm)
		{
			if (!isFreezing && canSetStamps && pm is not null && sm is not null)
			{
				pm.Stamps.Remove(sm);
				RegisterUndoObject(new UndoStampRemove(pm, sm));
				pm.SetSelectedStamp(null);
				comboboxStampSaveType.Enabled = pm.HasStamps;
				PaintPageModelSafeThread();
			}
		}
		#endregion

		#region save states
		private void ChangeDocumentName(object _, EventArgs __)
		{
			if (isDisposing)
			{
				return;
			}

			if (!isFreezing && imageModelCurrent is ImageModel im)
			{
				var location = buttonDocumentName.PointToScreen(new Point());
				var documentNameChosenInitial = im.DocumentNameChosen;

				var editDocumentNameDialog = new DocumentNameDialog(this, location, im);

				if (editDocumentNameDialog.ShowDialog() == DialogResult.OK)
				{
					im.DocumentNameChosen = documentNameChosenInitial;
				}
				else if (im.DocumentNameChosen != documentNameChosenInitial)
				{
					if (string.IsNullOrEmpty(im.DocumentNameChosen))
					{
						im.DocumentNameChosen = im.DocumentNameOrigin;
					}

					RegisterUndoObject(new UndoDocumentNameChanged(im, documentNameChosenInitial));
				}

				panelView.SafeThreadInvoke(() => panelView.Focus());
			}
		}

		private void ChangeImageFileFormat(object _, EventArgs __)
		{
			if (isDisposing)
			{
				return;
			}

			if (canChangeImageFileFormat && imageModelCurrent is ImageModel im && im.ImageFileFormatChosen != ImageFileFormatTypeChosen)
			{
				im.ImageFileFormatChosen = ImageFileFormatTypeChosen;
			}
		}

		private void ChangeColorize(object _, EventArgs __)
		{
			if (isDisposing)
			{
				return;
			}

			if (
				pageModelCurrent is not null && 
				!pageModelCurrent.IsBWColorOrigin && 
				pageModelCurrent.ColorizeTypeChosen != ColorizeTypeChosen)
			{
				pageModelCurrent.ColorizeTypeChosen = ColorizeTypeChosen;
				RedrawThumbnail(pageModelCurrent);
				PaintPageModelSafeThread();
			}
		}

		private void ChgangeTiffAnnotationSaveType(object _, EventArgs __)
		{
			if (isDisposing)
			{
				return;
			}

			if (pageModelCurrent is PageModel pm && pm.TiffAnnotationSaveTypeChosen != TiffAnnotationSaveTypeChosen)
			{
				pm.TiffAnnotationSaveTypeChosen = TiffAnnotationSaveTypeChosen;
				PaintPageModelSafeThread();
			}
		}

		private void ChgangeStampSaveType(object _, EventArgs __)
		{
			if (isDisposing)
			{
				return;
			}

			if (pageModelCurrent is PageModel pm && pm.StampSaveTypeChosen != StampSaveTypeChosen)
			{
				pm.StampSaveTypeChosen = StampSaveTypeChosen;
				PaintPageModelSafeThread();
			}
		}

		private void StartGetApplyStateAndCheckButtonApplyToSafeThread(object o = null, EventArgs e = null)
		{
			this.SafeThreadInvoke(() =>
			{
				timerGetApplyStateAndCheckButtonApplyTo?.Stop();
				timerGetApplyStateAndCheckButtonApplyTo?.Start();
			});
		}

		private void GetApplyStateAndCheckButtonApplyToSafeThread(object _, EventArgs __)
		{
			if (isDisposing || !canCheckState)
			{
				return;
			}

			this.SafeThreadInvoke(() =>
			{
				timerGetApplyStateAndCheckButtonApplyTo?.Stop();

				bool buttonApplyEnabledLast = buttonApplyTo.Enabled;

				bool canApplyFormat = false;
				bool canApplyColorizeType = false;
				bool canApplyTiffAnnotationSaveType = false;
				bool canApplyStampSaveType = false;

				canApplyFormat = ImageFileFormatTypeChosen == ImageFileFormat.Tiff || ImageFileFormatTypeChosen == ImageFileFormat.Pdf;
				canApplyColorizeType = comboboxColorizeType.Enabled;
				canApplyTiffAnnotationSaveType = comboboxTiffAnnotationSaveType.Enabled;
				canApplyStampSaveType = comboboxStampSaveType.Enabled;

				applyChangesState = new ApplyChangesState
				{
					CanApplyFormatToDocuments = canApplyFormat,
					CanApplyColorizeTypeToPages = canApplyColorizeType,
					CanApplyColorizeTypeToDocuments = canApplyColorizeType,
					CanApplyTiffAnnotationSaveTypeToPages = canApplyTiffAnnotationSaveType,
					CanApplyTiffAnnotationSaveTypeToDocuments = canApplyTiffAnnotationSaveType,
					CanApplyStampSaveTypeToPages = canApplyStampSaveType,
					CanApplyStampSaveTypeToDocuments = canApplyStampSaveType,
					HasManyPages = imageModelCurrent is not null && imageModelCurrent.PagesChosen.Count() > 1,
					HasManyDocuments = imageModelCurrent is not null && documentsCount > 1,
				};

				if (canApplyFormat)
				{
					applyChangesState.ImageFormatChosen = ImageFileFormatTypeChosen;
				}

				if (canApplyColorizeType)
				{
					applyChangesState.ColorizeTypeChosen = ColorizeTypeChosen;
				}

				if (canApplyTiffAnnotationSaveType)
				{
					applyChangesState.TiffAnnotationSaveTypeChosen = TiffAnnotationSaveTypeChosen;
				}

				if (canApplyStampSaveType)
				{
					applyChangesState.StampSaveTypeChosen = StampSaveTypeChosen;
				}

				buttonApplyTo.Visible = applyChangesState.CanApplyToSomething;
			});
		}

		private void ApplyChangedSaveParameters(object _, EventArgs __)
		{
			var location = buttonApplyTo.PointToScreen(new Point());
			var applyChangesDialog = new ApplyChangesDialog(this, location, applyChangesState);

			if (applyChangesDialog.ShowDialog() == DialogResult.OK)
			{
				var newState = applyChangesDialog.ResultState;

				if (newState.CanApplyToPages && imageModelCurrent is not null)
				{
					imageModelCurrent.ApplyChanges(newState, true);
					DrawThumbnails();
				}

				if (newState.CanApplyToDocuments)
				{
					OnApplyChanges(newState);
				}
			}

			panelView.SafeThreadInvoke(() => panelView.Focus());
		}
		#endregion

		#region page view states
		private void ApplyPageViewState()
		{
			if (pageModelCurrent is not null)
			{
				shift = pageModelCurrent.ViewState.Shift;

				if (pageModelCurrent.ViewState.InitialLoad && DrawSizeTypeScaleDisplayChosen.Type != DrawSizeType.FitToWidth)
				{
					pageModelCurrent.ViewState.DrawSizeTypeScale = new DrawSizeTypeScaleDisplay(DrawSizeTypeScaleDisplayChosen);
					pageModelCurrent.ViewState.InitialLoad = false;
				}

				if (savePageView)
				{
					SetComboboxDrawSizeTypeSelectedItem(pageModelCurrent.ViewState.DrawSizeTypeScale);
				}
			}
		}

		private void SetPageViewStateSafeThread(PageModel pm, bool ignore = false)
		{
			if (!(ignore || pm is null))
			{
				var shiftToSave = lastShift == new Point() ? shift : lastShift;//пишем lastShift при удалении страницы, так как к моменту записи shift асинхронно меняется при построении новых превьюшек

				comboboxDrawSizeType.SafeThreadInvoke(() =>
				{
					if (pm.ViewState.Shift != shiftToSave)
					{
						pm.ViewState.Shift = shiftToSave;
					}
					if (!(pm.ViewState.DrawSizeTypeScale.Equals(DrawSizeTypeScaleDisplayChosen)))
					{
						pm.ViewState.DrawSizeTypeScale = new DrawSizeTypeScaleDisplay(DrawSizeTypeScaleDisplayChosen);
					}

					lastShift = new Point();
				});
			}
		}
		#endregion

		#region moving/selecting
		private void CheckCursor(object _, EventArgs __) =>//устанавливаем корректный курсор при возвращении мыши на панель
			Cursor = isButtonSelectFragmentOn ? Cursors.Cross : canSelectFragment ? handCursor : Cursors.Default;

		private void StartSelectFragment(object o = null, EventArgs e = null)
		{
			if (isDisposing || !canSelectFragment)
			{
				return;
			}

			isPageMoving = false;
			isStampMoving = false;
			isTiffAnnotationMoving = false;
			isFrafmentSelecting = true;
			timerFragmentSelection.Stop();
			pageModelCurrent?.DeselectAllTiffAnnotations();
			pageModelCurrent?.DeselectAllStamps();
			
			if (!isButtonSelectFragmentOn)
			{
				Cursor = Cursors.Cross;
			}
		}

		private void StartMoveOrThenFragmentSelect(object _, MouseEventArgs e)
		{
			if (isDisposing)
			{
				return;
			}

			panelView.Focus();

			if (pageModelCurrent is PageModel pm && e.Button == MouseButtons.Left)
			{
				if (canSelectFragment)
				{
					pm.ClearSelection();

					if (!IsButtonSelectFragmentOn)
					{
						isFrafmentSelecting = false;

						if (IsStampSelecting)
						{
							if (canSetStamps)
							{
								isStampMoving = true;
								var stamp = pm.StampSelected;
								pm.ImageModelParent.UndoObjectCurrent = new UndoStampEdit(stamp, stamp.RectangleStamp);
							}
						}
						else if (IsTiffAnnotationSelecting) 
						{
							if (canSetTiffAnnotations && canEdit)//иначе при запрете редактирования и перетаскивании страницы за заметку происходит создание undo-объекта
							{
								isTiffAnnotationMoving = true;
								var tam = pm.TiffAnnotationSelected;
								pm.ImageModelParent.UndoObjectCurrent = new UndoTiffAnnotationEdit(tam, tam.TiffAnnotationItem.OiGroup, tam.TiffAnnotationItem.LrBounds, null, null, null, null);
							}
						}
						else
						{
							isPageMoving = true;
						}

						if (movingBorderType == MovingBorder.None)
						{
							Cursor = moveCursor;
						}

						timerFragmentSelection.Start();
					}
				}
				else
				{
					isPageMoving = true;
				}

				pointStart = e.Location;
				pointEnd = e.Location;
			}
		}

		private void TrySelectTiffAnnotationOrStamp(object _, EventArgs e)
		{
			if (isDisposing)
			{
				return;
			}

			if (pageModelCurrent is PageModel pm && !isButtonSelectFragmentOn)
			{
				var p = GetPointOnPageModel(pm, locationTiffAnnotationOrStamp);
				var asel = pm.TiffAnnotationSelected;
				var ssel = pm.StampSelected;

				if (pm.HasTiffAnnotations && canSetTiffAnnotations && !restrictSetTiffAnnotations && TiffAnnotationSaveTypeChosen != ExtraObjectsSaveType.Lose)//вначале проверяем заметки как более "верхние" объекты
				{
					for (var i = pm.TiffAnnotations.Count - 1; i >= 0; i--)
					{
						var tam = pm.TiffAnnotations[i];
						var bounds = tam.TiffAnnotationItem.LrBounds;
						var group = tam.TiffAnnotationItem?.OiGroup;
						var ignore =
							FilteringTiffAnnotations == FilteringTiffAnnotationsType.HideAll ||
							FilteringTiffAnnotations == FilteringTiffAnnotationsType.ShowCurrentUserOnly && 
								group != TiffAnnotationOiGroupCurrentUser ||
							FilteringTiffAnnotations == FilteringTiffAnnotationsType.ShowGroup && 
								!(TiffAnnotationOiGroupsForView is HashSet<String> ags && ags.Contains(group));

						if (bounds.Contains(p) && !ignore)
						{
							if (!tam.IsSelected)
							{
								tam.IsSelected = true;
							}

							pm.DeselectAllStamps();

							var d = Math.Min(bounds.Width, bounds.Height) / 100.0;
							d = d < 10 ? 10 : d;

							var closeL = p.X - bounds.Left;
							var closeR = bounds.Right - p.X;
							var closeT = p.Y - bounds.Top;
							var closeB = bounds.Bottom - p.Y;

							//проверка для изменения границ
							if (closeL <= d && closeL < closeR && closeL < closeT && closeL < closeB)
							{
								movingBorderType = MovingBorder.LeftBorder;
								Cursor = pm.IsRotated ? Cursors.HSplit : Cursors.VSplit;
							}
							else if (closeR <= d && closeR < closeT && closeR < closeB)
							{
								movingBorderType = MovingBorder.RightBorder;
								Cursor = pm.IsRotated ? Cursors.HSplit : Cursors.VSplit;
							}
							else if (closeT <= d && closeT < closeB)
							{
								movingBorderType = MovingBorder.TopBorder;
								Cursor = pm.IsRotated ? Cursors.VSplit : Cursors.HSplit;
							}
							else if (closeB <= d)
							{
								movingBorderType = MovingBorder.BottomBorder;
								Cursor = pm.IsRotated ? Cursors.VSplit : Cursors.HSplit;
							}
							else
							{
								movingBorderType = MovingBorder.None;
								CheckCursor(null, null);
							}

							PaintPageModelSafeThread();
							return;
						}
						else
						{
							CheckCursor(null, null);
						}
					}

					pm.DeselectAllTiffAnnotations();
				}

				if (pm.HasStamps && canSetStamps && StampSaveTypeChosen != ExtraObjectsSaveType.Lose)
				{
					for (var i = pm.Stamps.Count - 1; i >= 0; i--)
					{
						var stamp = pm.Stamps[i];

						if (stamp.IsPointOnRotatedStamp(p))
						{
							if (!stamp.IsSelected)
							{
								stamp.IsSelected = true;
							}

							pm.DeselectAllTiffAnnotations();
							PaintPageModelSafeThread();
							return;
						}
						else
						{
							CheckCursor(null, null);
						}
					}

					pm.DeselectAllStamps();
				}

				if (pm.StampSelected != ssel || pm.TiffAnnotationSelected != asel)//рисуем, если только что-то изменилось
				{
					PaintPageModelSafeThread();
				}

				pm.ImageModelParent.UndoObjectCurrent = null;
			}
		}

		private void AdjustShiftOnDrawSizeType(Size panelSize, Size drawSize, DrawSizeType dst)
		{
			var x = shift.X;
			var y = shift.Y;

			var paddingX = (int)(panelSize.Width * pagePaddingRate);

			if (drawSize.Width < panelSize.Width)
			{
				shift.X = x < 0 ? 0 : x + drawSize.Width > panelSize.Width ? panelSize.Width - drawSize.Width : x;
			}
			else
			{
				shift.X = x > paddingX ? paddingX : x + drawSize.Width - panelSize.Width < -paddingX ? panelSize.Width - drawSize.Width - paddingX : x;
			}

			var paddingY = (int)(panelSize.Height * pagePaddingRate);

			if (drawSize.Height < panelSize.Height)
			{
				shift.Y = y < 0 ? 0 : y + drawSize.Height > panelSize.Height ? panelSize.Height - drawSize.Height : y;
			}
			else
			{
				shift.Y = y > paddingY ? paddingY : y + drawSize.Height - panelSize.Height < -paddingY ? panelSize.Height - drawSize.Height - paddingY : y;
			}

			if (dst == DrawSizeType.FitToWidth || dst == DrawSizeType.FitToWindow)
			{
				shift.X =
					x < 0 ? 0 :
					x + drawSize.Width > panelSize.Width ? panelSize.Width - drawSize.Width :
					x;
			}

			if (dst == DrawSizeType.FitToHeight || dst == DrawSizeType.FitToWindow)
			{
				shift.Y =
					y < 0 ? 0 :
					y + drawSize.Height > panelSize.Height ? panelSize.Height - drawSize.Height :
					y;
			}
		}

		private void AdjustShiftOnMovingResizingExtraObjectOnEdges(PageModel pm, MouseEventArgs e)
		{
			var mouseDX = pointEnd.X - pointStart.X;
			var mouseDY = pointEnd.Y - pointStart.Y;

			var drawSize = pm.GetDrawSizeForPage(panelView.Size, DrawSizeTypeScaleDisplayChosen.Type, scale);

			//перемещаем страницу в обратную сторону, если доходим до краёв
			if (e.X > 0 && e.X < panelView.Width * 0.15 && shift.X < 0)//левый край
			{
				var kx = -shift.X / (double)e.X;
				shift.X -= (int)(mouseDX * kx);
			}
			else if (e.X < panelView.Width && e.X > panelView.Width * 0.85 && shift.X + drawSize.Width > panelView.Width)//правый край
			{
				var kx = (shift.X + drawSize.Width - panelView.Width) / (double)(panelView.Width - e.X);
				shift.X -= (int)(mouseDX * kx);
			}

			if (e.Y > 0 && e.Y < panelView.Height * 0.15 && shift.Y < 0)//верхний край
			{
				var ky = -shift.Y / (double)e.Y;
				shift.Y -= (int)(mouseDY * ky);
			}
			else if (e.Y < panelView.Height && e.Y > panelView.Height * 0.85 && shift.Y + drawSize.Height > panelView.Height)//нижний край
			{
				var ky = (shift.Y + drawSize.Height - panelView.Height) / (double)(panelView.Height - e.Y);
				shift.Y -= (int)(mouseDY * ky);
			}

			AdjustShiftOnDrawSizeType(panelView.Size, drawSize, DrawSizeTypeScaleDisplayChosen.Type);//уточняем сдвиг в зависимости от типа отображения
		}

		private void MoveOrRisizeExtraObject(PageModel pm, MouseEventArgs e, StampModel sm)
		{
			var oldShift = shift;

			AdjustShiftOnMovingResizingExtraObjectOnEdges(pm, e);

			//находим изменение положения точки в координатах страницы
			var p1 = pm.GetPointOnPageFromPointOnPanel(pointEnd, oldShift, panelView.ClientSize, DrawSizeTypeScaleDisplayChosen.Type, scale);
			var p2 = pm.GetPointOnPageFromPointOnPanel(e.Location, shift, panelView.ClientSize, DrawSizeTypeScaleDisplayChosen.Type, scale);
			var pageDX = p2.X - p1.X;
			var pageDY = p2.Y - p1.Y;

			if (isStampMoving)
			{
				sm?.ShiftBounds(pageDX, pageDY);
			}
			else if (isTiffAnnotationMoving && pm.TiffAnnotationSelected is TiffAnnotationModel am)
			{
				#region проверка границ
				if (movingBorderType != MovingBorder.RightBorder && pageDX + am.TiffAnnotationItem.LrBounds.Left < 0)
				{
					pageDX = -am.TiffAnnotationItem.LrBounds.Left;
				}

				if (movingBorderType != MovingBorder.LeftBorder && pageDX + am.TiffAnnotationItem.LrBounds.Right > pm.WidthPXLOrigin)
				{
					pageDX = pm.WidthPXLOrigin - am.TiffAnnotationItem.LrBounds.Right;
				}

				if (movingBorderType != MovingBorder.BottomBorder && pageDY + am.TiffAnnotationItem.LrBounds.Top < 0)
				{
					pageDY = -am.TiffAnnotationItem.LrBounds.Top;
				}

				if (movingBorderType != MovingBorder.TopBorder && pageDY + am.TiffAnnotationItem.LrBounds.Bottom > pm.HeightPXLOrigin)
				{
					pageDY = pm.HeightPXLOrigin - am.TiffAnnotationItem.LrBounds.Bottom;
				}
				#endregion

				if (movingBorderType == MovingBorder.None)
				{
					am.ShiftBounds(pageDX, pageDY);
				}
				else if (movingBorderType == MovingBorder.LeftBorder)
				{
					if (pageDX >= am.TiffAnnotationItem.LrBounds.Width)
					{
						pageDX = am.TiffAnnotationItem.LrBounds.Width - 1;
					}

					am.ShiftLeftBorder(pageDX);
				}
				else if (movingBorderType == MovingBorder.RightBorder)
				{
					if (pageDX <= -am.TiffAnnotationItem.LrBounds.Width)
					{
						pageDX = -am.TiffAnnotationItem.LrBounds.Width + 1;
					}

					am.ShiftRightBorder(pageDX);
				}
				else if (movingBorderType == MovingBorder.TopBorder)
				{
					if (pageDY >= am.TiffAnnotationItem.LrBounds.Height)
					{
						pageDY = am.TiffAnnotationItem.LrBounds.Height - 1;
					}

					am.ShiftTopBorder(pageDY);
				}
				else if (movingBorderType == MovingBorder.BottomBorder)
				{
					if (pageDY <= -am.TiffAnnotationItem.LrBounds.Height)
					{
						pageDY = -am.TiffAnnotationItem.LrBounds.Height + 1;
					}

					am.ShiftBottomBorder(pageDY);
				}
			}

			pointStart = pointEnd;
			PaintPageModelSafeThread();
		}

		private void MovingOrFragmentSelecting(object _, MouseEventArgs e)
		{
			if (isDisposing)
			{
				return;
			}

			if (pageModelCurrent is PageModel pm)
			{
				if (e.Button == MouseButtons.Left)
				{
					var sm = pm.StampSelected;

					if (timerFragmentSelection.Enabled)
					{
						timerFragmentSelection.Stop();
						isFrafmentSelecting = false;

						if (canEdit && IsStampSelecting)
						{
							isStampMoving = sm is not null && sm.SetStampType == SetStampType.OnLocation;
							isPageMoving = !isStampMoving;
						}
						else if (canEdit && IsTiffAnnotationSelecting)
						{
							isTiffAnnotationMoving = true;
						}
						else
						{
							isPageMoving = true;
						}
					}

					if (isFrafmentSelecting)
					{
						var selection = new Rectangle(pointStart, new Size(e.Location.X - pointStart.X, e.Location.Y - pointStart.Y));
						pm.SetInnerSelectionRectangle(panelView.ClientSize, DrawSizeTypeScaleDisplayChosen.Type, scale, shift, selection);
						PaintPageModelSafeThread();
					}

					var mouseDX = pointEnd.X - pointStart.X;
					var mouseDY = pointEnd.Y - pointStart.Y;

					if (canEdit && e.Location != pointEnd && (isStampMoving && IsStampSelecting || isTiffAnnotationMoving && IsTiffAnnotationSelecting))//если двигаем или ресайзим заметки или штампы
					{
						MoveOrRisizeExtraObject(pm, e, sm);
					}
					else if (isPageMoving)//если двигается страница
					{
						Cursor = moveCursor;
						shift.X += mouseDX;
						shift.Y += mouseDY;
						pointStart = pointEnd;
						PaintPageModelSafeThread();
					}

					pointEnd = e.Location;
				}
				else if (e.Button == MouseButtons.None)//просто двигаем мышкой по экрану
				{
					locationTiffAnnotationOrStamp = e.Location;
					TrySelectTiffAnnotationOrStamp(null, e);
				}
			}
		}

		private void FinishMovingOrFragmentSelecting(object _, MouseEventArgs e)
		{
			if (isDisposing)
			{
				return;
			}

			if (pageModelCurrent is PageModel pm)
			{
				if (e.Button == MouseButtons.Left)
				{
					CheckCursor(null, null);
					timerFragmentSelection.Stop();

					if (isTiffAnnotationMoving)
					{
						OnTiffAnnotationEvent(pm.TiffAnnotationSelected, ModificationType.Edit);
					}

					isPageMoving = false;
					isStampMoving = false;
					isTiffAnnotationMoving = false;

					if (pm.ImageModelParent.UndoObjectCurrent is UndoAbstract undoObject && (pointEnd.X != pointStart.X || pointEnd.Y != pointStart.Y))
					{
						RegisterUndoObject(undoObject);
						pm.ImageModelParent.UndoObjectCurrent = null;
					}
				}
			}

			PaintPageModelSafeThread();
		}
		#endregion
		#endregion

		#region load
		private void SetNewImageModelAsImageModelCurrent(ImageModel newImageModel)
		{
			if (newImageModel.FileError && newImageModel.SourceType == SourceType.FileSource)
			{
				OnBeforeChangeCurrentImageModel(ChangeType.New);
				imageModelCurrent = null;
				OnAfterChangeCurrentImageModel(ChangeType.New);
			}
			else//для всех моделей, даже если не имидж
			{
				OnBeforeChangeCurrentImageModel(ChangeType.New);
				imageModelCurrent = newImageModel;
				OnAfterChangeCurrentImageModel(ChangeType.New);

				if (cacheSettings == ImageCacheSettings.InternalCache)
				{
					imageModels[newImageModel.FileNameFull] = imageModelCurrent;
				}

				newImageModel.DocumentNameChanged += SetupInfoLabelSafeThread;

				if (!newImageModel.ImageFailed)//если модель с имиджем
				{
					newImageModel.ChosenPagesChanged += StartGetApplyStateAndCheckButtonApplyToSafeThread;
					newImageModel.ChosenPagesChanged += StartRebuildThumbnailsAndComboboxPagesSafeThread;
					newImageModel.ChosenPagesChanged += panelSelectionMultiple.SetTextBoxPagesMulipleSelectedTextSafeThread;
					newImageModel.SelectedMultiplePagesChanged += panelSelectionMultiple.SetTextBoxPagesMulipleSelectedTextSafeThread;
				}
			}
		}

		private void UpdateCurrentImageModel(string filename, bool reset)
		{
			var imOld = imageModelCurrent;

			if (string.IsNullOrEmpty(filename))
			{
				OnBeforeChangeCurrentImageModel(ChangeType.New);
				imageModelCurrent = null;
				OnAfterChangeCurrentImageModel(ChangeType.New);
			}
			else if (imageModels.ContainsKey(filename))
			{
				if (reset)
				{
					this.ProvideActionWithWaitCursor(() => imageModels[filename].Reset());
				}

				OnBeforeChangeCurrentImageModel(ChangeType.New);
				imageModelCurrent = imageModels[filename];//проверка на существование модели
				OnAfterChangeCurrentImageModel(ChangeType.New);
			}
			else
			{
				var newImageModel = new ImageModel(filename, logger);
				SetNewImageModelAsImageModelCurrent(newImageModel);
			}

			if (imOld is not null && imOld != imageModelCurrent && !imOld.IsDisposing && 
				(cacheSettings == ImageCacheSettings.NoCache || imOld.SourceType == SourceType.ImagesSource))
			{
				imOld.Dispose(true);
			}
		}

		private void UpdateCurrentImageModel(ImageModel outImageModel, bool reset)
		{
			var imOld = imageModelCurrent;

			if (outImageModel is null)
			{
				OnBeforeChangeCurrentImageModel(ChangeType.New);
				imageModelCurrent = null;
				OnAfterChangeCurrentImageModel(ChangeType.New);
			}
			else if (imageModels.ContainsValue(outImageModel))
			{
				if (reset)
				{
					this.ProvideActionWithWaitCursor(() => outImageModel.Reset());
				}

				OnBeforeChangeCurrentImageModel(ChangeType.New);
				imageModelCurrent = outImageModel;
				OnAfterChangeCurrentImageModel(ChangeType.New);
			}
			else
			{
				SetNewImageModelAsImageModelCurrent(outImageModel);
			}

			if (imOld is not null && imOld != imageModelCurrent && !imOld.IsDisposing &&
				(cacheSettings == ImageCacheSettings.NoCache || imOld.SourceType == SourceType.ImagesSource))
			{
				UnsubscribeFromEvents(imOld);
				imOld.Dispose(true);
			}

			tiffAnnotationOiGroupsFull =
				imageModelCurrent is null ?
				new HashSet<string>() :
				[.. imageModelCurrent.GetTiffAnnotationOiGroups().Where(x => !string.IsNullOrEmpty(x))];

			TiffAnnotationOiGroupsForView = [.. tiffAnnotationOiGroupsFull];

			OnTiffAnnotationEvent(null, ModificationType.JustNotify);
		}
		#endregion

		#region paint
		private void PaintPageModel(object o, PaintEventArgs e)
		{
			if (!isDisposing && !isResizing)
			{
				PaintPageModelSafeThread();
			}
		}

		protected void PaintPageModelSafeThread(bool adjustShift = true)
		{
			if (isDisposing || isResizing)
			{
				return;
			}

			this.SafeThreadInvoke(() =>
			{
				if (pageModelCurrent is PageModel pm)
				{
					var dst = DrawSizeTypeScaleDisplayChosen.Type;

					if (adjustShift)
					{
						var drawSize = pm.GetDrawSizeForPage(panelView.Size, dst, scale);//посчитали размер, в который рисуем
						AdjustShiftOnDrawSizeType(panelView.Size, drawSize, dst);
					}

					AdjustScrollBars(pm);

					var e = new PaintEventArgs(panelView.CreateGraphics(), new Rectangle(new Point(), panelView.Size));
					e.Graphics.InterpolationMode = InterpolationMode;
					var newScale = e.DrawPageModel(panelView, pm, dst, scale, shift, isFrafmentSelecting, tiffAnnotationViewCurrent, true, GetBitmapForPrint);

					if (newScale != scale)
					{
						scale = newScale;
						scale = scale > scaleMaximum ? scaleMaximum : scale;
					}
				}
			});

			GC.Collect();
		}

		private ListViewItem GetListViewItemSafeThread(PageModel pm)
		{
			ListViewItem lvi = null;

			this.SafeThreadInvoke(() => 
			{
				ListViewItem[] lvis = new ListViewItem[listViewThumbnails.Items.Count];
				listViewThumbnails.Items.CopyTo(lvis, 0);
				lvi = lvis.FirstOrDefault(x => x.Tag == pm);
			});

			return lvi;
		}

		private void StartDrawThumbnails(object o = null, EventArgs e = null)
		{
			canDrawThumbnails = false;
			timerDrawThumbnails.Stop();
			timerDrawThumbnails.Start();
		}

		private void DrawThumbnails(object o = null, EventArgs e = null)
		{
			timerDrawThumbnails.Stop();
			canDrawThumbnails = true;
			listViewThumbnails.Refresh();
		}

		private void RedrawThumbnail(PageModel pm)
		{
			if (!pm.IsDisposing && GetListViewItemSafeThread(pm) is ListViewItem lvi)
			{
				listViewThumbnails.RedrawItems(lvi.Index, lvi.Index, false);
			}
		}

		private void DrawThumbnailListViewItem(object _, DrawListViewItemEventArgs e)
		{
			if (
				canDrawThumbnails && 
				listViewThumbnails.Items[e.ItemIndex] is ListViewItem item && 
				item.Tag is PageModel pm &&
				!pm.IsDisposing)
			{
				if (!pm.ThumbnailHasBeenCreated)//если миниатюра ещё не была создана, запускаем создание и отрисовку асинхронно
				{
					new Task(() =>
					{
						UseWaitCursor = true;
						var __ = pm.BitmapThumbnail;
						listViewThumbnails.SafeThreadInvoke(() => RedrawThumbnail(pm));
						StartBreakingWaitCursorSafeThread();
					}).Start();

					return;
				}

				var pg = e.Graphics;

				using var bitmapToFill = new Bitmap(pm.BitmapThumbnail.Width, pm.BitmapThumbnail.Height);
				var bounds = item.Bounds;
				var margin = ImageModel.ThumbnailMargin;

				var graphicsToFill = Graphics.FromImage(bitmapToFill);
				graphicsToFill.DrawImage(pm.BitmapThumbnail, 0, 0, new Rectangle(0, 0, pm.BitmapThumbnail.Width, pm.BitmapThumbnail.Height), GraphicsUnit.Pixel);
				bitmapToFill.RotateFlip(pm.RotateFlipType);//повернули/отразили
				var x = margin + (bounds.Width - margin * 2 - bitmapToFill.Width) / 2;
				var y = margin + (bounds.Height - margin * 4 - bitmapToFill.Height) / 2;
				var drawRectangle = new Rectangle(new Point(bounds.X + x, bounds.Y + y), bitmapToFill.Size);

				var textSize = new Size(bounds.Width - margin * 2, margin * 2);
				var textLocation = new Point(bounds.X + margin, bounds.Bottom - textSize.Height);
				var textRectangle = new Rectangle(textLocation, textSize);
				var text = $"{pm.PageNumberDisplayedSimple}{(pm.HasTiffAnnotations ? $", {hasNotesName}" : "")}";
				var backColor = pm.IsSelectedMultiple ? SystemColors.Control : Color.Transparent;

				pg.FillRectangle(new SolidBrush(backColor), bounds);
				pg.DrawImage(bitmapToFill, drawRectangle);
				pg.DrawString(text, buttonFont, new SolidBrush(SystemColors.ControlText), textRectangle);

				if (pm.IsSelectedMultiple)//галка в лву
				{
					var imageMultySelect = Resources.ImageMultySelect;
					var imageLocation = new Point(bounds.X, bounds.Y);
					pg.DrawImage(imageMultySelect, imageLocation);
				}

				if (pm.IsSelectedSingle)//рамка
				{
					var borderRectangle = new Rectangle(bounds.X + 1, bounds.Y + 1, bounds.Width - 2, bounds.Height - 2);
					pg.DrawRectangle(new Pen(SystemColors.ControlDark, 2), borderRectangle);
				}
			}
		}
		#endregion

		#region save
		private static string CheckExtensionAndBuildRightFileName(string fileName, ImageFileFormat format)
		{
			var fi = new FileInfo(fileName);
			var ext = fi.Extension.ToLower();

			if (format == ImageFileFormat.Pdf && ext != ".pdf")
			{
				return $"{fileName}.pdf";
			}
			else if (format == ImageFileFormat.Tiff && ext != ".tif" && ext != ".tiff")
			{
				return $"{fileName}.tif";
			}
			else if (format == ImageFileFormat.Bmp && ext != ".bmp")
			{
				return $"{fileName}.bmp";
			}
			else if (format == ImageFileFormat.Gif && ext != ".gif")
			{
				return $"{fileName}.gif";
			}
			else if (format == ImageFileFormat.Jpg && ext != ".jpg" && ext != ".jpeg")
			{
				return $"{fileName}.jpg";
			}
			else if (format == ImageFileFormat.Png && ext != ".png")
			{
				return $"{fileName}.png";
			}

			return fileName;
		}

		private bool IsDirectoryWritable(string dirPath)//проверка, что в папку можно писать
		{
			var myCompFolder = $"{Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData)}\\Microsoft\\Windows\\Network Shortcuts";

			if (dirPath == myCompFolder)
			{
				return false;
			}

			try
			{
				var testPath = Path.Combine(dirPath, Path.GetRandomFileName());
				using FileStream fs = File.Create(testPath, 1, FileOptions.DeleteOnClose);
				return true;
			}
			catch
			{
				return false;
			}
		}

		private bool CopyPlainImageSafeThread(string newFileName)
		{
			var success = false;

			this.SafeThreadInvoke(() =>
			{
				if (MessageBox.Show(this, savePlainImageName, attentionName, MessageBoxButtons.YesNo) == DialogResult.Yes)
				{
					if (IsDirectoryWritable(Path.GetDirectoryName(newFileName)))
					{
						if (File.Exists(newFileName))
						{
							if (MessageBox.Show(this, fileExistsName, attentionName, MessageBoxButtons.YesNo) == DialogResult.Yes)
							{
								success = imageModelCurrent.CopyFile(newFileName, true);
							}
							else
							{
								success = false;
							}
						}
						else
						{
							success = imageModelCurrent.CopyFile(newFileName, false);
						}
					}
					else
					{
						MessageBox.Show(this, cannotWriteToDirectoryName, attentionName, MessageBoxButtons.OK);
					}
				}
				else
				{
					success = false;
				}
			});

			return success;
		}

		private bool CopyNotImageSafeThread(ref string newFileName)
		{
			var success = false;

			var newFileInfo = new FileInfo(newFileName);

			if (newFileInfo.Extension.ToLower().Trim('.') != imageModelCurrent.GetExtension().ToLower())
			{
				newFileName = $"{newFileName}.{imageModelCurrent.GetExtension()}";
			}

			var nfn = newFileName;

			this.SafeThreadInvoke(() =>
			{
				if (IsDirectoryWritable(Path.GetDirectoryName(nfn)))
				{
					if (File.Exists(nfn))
					{
						if (MessageBox.Show(this, fileExistsName, attentionName, MessageBoxButtons.YesNo) == DialogResult.Yes)
						{
							success = imageModelCurrent.CopyFile(nfn, true);
						}
						else
						{
							success = false;
						}
					}
					else
					{
						success = imageModelCurrent.CopyFile(nfn, false);
					}
				}
				else
				{
					MessageBox.Show(this, cannotWriteToDirectoryName, attentionName, MessageBoxButtons.OK);
				}
			});

			return success;
		}

		private bool SaveImageSafeThread(string newFileName, bool useMark, string mark, TiffAnnotationView tav, bool testTiffTags = false)
		{
			var success = false;

			this.SafeThreadInvoke(() =>
			{
				if (IsDirectoryWritable(Path.GetDirectoryName(newFileName)))
				{
					if (File.Exists(newFileName))
					{
						if (MessageBox.Show(this, fileExistsName, attentionName, MessageBoxButtons.YesNo) == DialogResult.Yes)
						{
							success = 
								!(imageModelCurrent is null) && 
								imageModelCurrent.SaveFile(newFileName, useMark, mark, tav, testTiffTags);
						}
						else
						{
							success = false;
						}
					}
					else
					{
						success = 
							!(imageModelCurrent is null) && 
							imageModelCurrent.SaveFile(newFileName, useMark, mark, tav, testTiffTags);
					}
				}
				else
				{
					MessageBox.Show(this, cannotWriteToDirectoryName, attentionName, MessageBoxButtons.OK);
				}
			});

			return success;
		}
		#endregion

		private enum MovingBorder
		{
			None,
			LeftBorder,
			RightBorder,
			TopBorder,
			BottomBorder,
		}

		public enum EditorAnnotationType
		{
			Marker,
			Frame,
			SimpleText,
			TextWithBackground,
		}
	}
}