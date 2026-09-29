using System.Drawing;
using System.Windows.Forms;
using Kesco.Lib.Win.DocumentImageEditor.Models;
using Kesco.Lib.Win.DocumentImageEditor.States;
using static Kesco.Lib.Win.DocumentImageEditor.DocumentImageEditorControl;

namespace Kesco.Lib.Win.DocumentImageEditor.Dialogs
{
	/// <summary>
	/// диалог изменения названия документа
	/// </summary>
	public class ApplyChangesDialog : DocumentImageEditorControlDialogBase
	{
		private readonly static string applyChangesToName = resources.GetString("applyChangesToName");
		private readonly static string pagesName = resources.GetString("pagesName");
		private readonly static string documentsName = resources.GetString("documentsName");

		private readonly Label labelToPages = new Label
		{
			AutoSize = true,
			Margin = new Padding(5),
			Text = pagesName,
		};

		private readonly CheckBox checkBoxCanApplyColorizeTypeToPages = new CheckBox 
		{ 
			AutoSize = true, 
			Margin = new Padding(5, 0, 0, 0),
			Checked = true,
		};
		
		private readonly CheckBox checkBoxCanApplyTiffAnnotationSaveTypeToPages = new CheckBox 
		{ 
			AutoSize = true, 
			Margin = new Padding(5, 0, 0, 0),
			Checked = true,
		};

		private readonly CheckBox checkBoxCanApplyStampSaveTypeToPages = new CheckBox 
		{
			AutoSize = true, 
			Margin = new Padding(5, 0, 0, 0),
			Checked = true,
		};

		private readonly Label labelToDocuments = new Label
		{
			AutoSize = true,
			Margin = new Padding(5, 10, 5, 5),
			Text = documentsName,
		};

		private readonly CheckBox checkBoxCanApplyFormatTypeToDocuments = new CheckBox
		{ 
			AutoSize = true, 
			Margin = new Padding(5, 0, 0, 0),
			Checked = false,
		};

		private readonly CheckBox checkBoxCanApplyColorizeTypeToDocuments = new CheckBox
		{ 
			AutoSize = true, 
			Margin = new Padding(5, 0, 0, 0),
			Checked = false,
		};

		private readonly CheckBox checkBoxCanApplyTiffAnnotationSaveTypeToDocuments = new CheckBox
		{ 
			AutoSize = true, 
			Margin = new Padding(5, 0, 0, 0),
			Checked = false,
		};

		private readonly CheckBox checkBoxCanApplyStampSaveTypeToDocuments = new CheckBox
		{ 
			AutoSize = true, 
			Margin = new Padding(5, 0, 0, 0),
			Checked = false,
		};

		public ApplyChangesState ResultState = new ApplyChangesState();

		/// <summary>
		/// диалог применения изменений
		/// </summary>
		/// <param name="editor">контрол, из которого открывается диалог</param>
		/// <param name="state">состояние выбора параметров изменения</param>
		public ApplyChangesDialog(DocumentImageEditorControl editor, Point location, ApplyChangesState state) : base(editor, location)
		{
			mainPanel.FlowDirection = FlowDirection.TopDown;

			if (state.CanApplyToPages)
			{
				mainPanel.Controls.Add(labelToPages);

				if (state.CanApplyColorizeTypeToPages)
				{
					checkBoxCanApplyColorizeTypeToPages.Text = 
						GetColorizeTypeName((ColorizeType)state.ColorizeTypeChosen);

					mainPanel.Controls.Add(checkBoxCanApplyColorizeTypeToPages);

					checkBoxCanApplyColorizeTypeToPages.CheckedChanged += (o, e) =>
					{
						if (!checkBoxCanApplyColorizeTypeToPages.Checked)
						{
							checkBoxCanApplyColorizeTypeToDocuments.Checked = false;
						}
					};
				}

				if (state.CanApplyTiffAnnotationSaveTypeToPages)
				{
					checkBoxCanApplyTiffAnnotationSaveTypeToPages.Text = 
						GetAnotationTypeName((ExtraObjectsSaveType)state.TiffAnnotationSaveTypeChosen);

					mainPanel.Controls.Add(checkBoxCanApplyTiffAnnotationSaveTypeToPages);

					checkBoxCanApplyTiffAnnotationSaveTypeToPages.CheckedChanged += (o, e) =>
					{
						if (!checkBoxCanApplyTiffAnnotationSaveTypeToPages.Checked)
						{
							checkBoxCanApplyTiffAnnotationSaveTypeToDocuments.Checked = false;
						}
					};
				}

				if (state.CanApplyStampSaveTypeToPages)
				{
					checkBoxCanApplyStampSaveTypeToPages.Text = 
						GetStampTypeName((ExtraObjectsSaveType)state.StampSaveTypeChosen);
					
					mainPanel.Controls.Add(checkBoxCanApplyStampSaveTypeToPages);

					checkBoxCanApplyStampSaveTypeToPages.CheckedChanged += (o, e) =>
					{
						if (!checkBoxCanApplyStampSaveTypeToPages.Checked)
						{
							checkBoxCanApplyStampSaveTypeToDocuments.Checked = false;
						}
					};
				}
			}

			if (state.CanApplyToDocuments)
			{
				mainPanel.Controls.Add(labelToDocuments);

				if (state.CanApplyFormatToDocuments)
				{
					checkBoxCanApplyFormatTypeToDocuments.Text =
						GetImageFileFormatName((ImageFileFormat)state.ImageFormatChosen);

					mainPanel.Controls.Add(checkBoxCanApplyFormatTypeToDocuments);
				}

				if (state.CanApplyColorizeTypeToDocuments)
				{
					checkBoxCanApplyColorizeTypeToDocuments.Text =
						GetColorizeTypeName((ColorizeType)state.ColorizeTypeChosen);

					mainPanel.Controls.Add(checkBoxCanApplyColorizeTypeToDocuments);

					checkBoxCanApplyColorizeTypeToDocuments.CheckedChanged += (o, e) =>
					{
						if (checkBoxCanApplyColorizeTypeToDocuments.Checked)
						{
							checkBoxCanApplyColorizeTypeToPages.Checked = true;
						}
					};
				}

				if (state.CanApplyTiffAnnotationSaveTypeToDocuments)
				{
					checkBoxCanApplyTiffAnnotationSaveTypeToDocuments.Text = 
						GetAnotationTypeName((ExtraObjectsSaveType)state.TiffAnnotationSaveTypeChosen);

					mainPanel.Controls.Add(checkBoxCanApplyTiffAnnotationSaveTypeToDocuments);

					checkBoxCanApplyTiffAnnotationSaveTypeToDocuments.CheckedChanged += (o, e) =>
					{
						if (checkBoxCanApplyTiffAnnotationSaveTypeToDocuments.Checked)
						{
							checkBoxCanApplyTiffAnnotationSaveTypeToPages.Checked = true;
						}
					};
				}

				if (state.CanApplyStampSaveTypeToDocuments)
				{
					checkBoxCanApplyStampSaveTypeToDocuments.Text = 
						GetStampTypeName((ExtraObjectsSaveType)state.StampSaveTypeChosen);

					mainPanel.Controls.Add(checkBoxCanApplyStampSaveTypeToDocuments);

					checkBoxCanApplyStampSaveTypeToDocuments.CheckedChanged += (o, e) =>
					{
						if (checkBoxCanApplyStampSaveTypeToDocuments.Checked)
						{
							checkBoxCanApplyStampSaveTypeToPages.Checked = true;
						}
					};
				}
			}

			flowLayoutPanelButtons.Controls.Add(buttonCancel);
			flowLayoutPanelButtons.Controls.Add(buttonOK);
			mainPanel.Controls.Add(flowLayoutPanelButtons);

			this.Controls.Add(mainPanel);

			buttonOK.Click += (o, e) => 
			{
				ResultState = new ApplyChangesState 
				{
					HasManyPages = state.HasManyPages,
					HasManyDocuments = state.HasManyDocuments,
					CanApplyColorizeTypeToPages = state.CanApplyColorizeTypeToPages && checkBoxCanApplyColorizeTypeToPages.Checked,
					CanApplyTiffAnnotationSaveTypeToPages = state.CanApplyTiffAnnotationSaveTypeToPages && checkBoxCanApplyTiffAnnotationSaveTypeToPages.Checked,
					CanApplyStampSaveTypeToPages = state.CanApplyStampSaveTypeToPages && checkBoxCanApplyStampSaveTypeToPages.Checked,
					CanApplyFormatToDocuments = state.CanApplyFormatToDocuments && checkBoxCanApplyFormatTypeToDocuments.Checked,
					CanApplyColorizeTypeToDocuments = state.CanApplyColorizeTypeToDocuments && checkBoxCanApplyColorizeTypeToDocuments.Checked,
					CanApplyTiffAnnotationSaveTypeToDocuments = state.CanApplyTiffAnnotationSaveTypeToDocuments && checkBoxCanApplyTiffAnnotationSaveTypeToDocuments.Checked,
					CanApplyStampSaveTypeToDocuments = state.CanApplyStampSaveTypeToDocuments && checkBoxCanApplyStampSaveTypeToDocuments.Checked,
					ImageFormatChosen = state.ImageFormatChosen,
					ColorizeTypeChosen = state.ColorizeTypeChosen,
					TiffAnnotationSaveTypeChosen = state.TiffAnnotationSaveTypeChosen,
					StampSaveTypeChosen = state.StampSaveTypeChosen,
				};

				this.DialogResult = DialogResult.OK;
				this.Close();
			};

			buttonCancel.Click += (o, e) => this.Close();

			this.AutoSize = true;
			this.AutoSizeMode = AutoSizeMode.GrowAndShrink;
			this.Text = applyChangesToName;

			AdjustLocation();
		}
	}
}