using System;
using Kesco.Lib.Win.DocumentImageEditor.Models;

namespace Kesco.Lib.Win.DocumentImageEditor.Tools
{
	public interface ILogger
	{
		void Log(Exception ex, string text, ImageModel im);
	}
}
