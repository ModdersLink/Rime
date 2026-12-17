///////////////////////////////////////////////////////////////
//                                                           //
// This is an automatically generated file.                  //
// Do *NOT* modify unless you really know what you're doing. //
//                                                           //
///////////////////////////////////////////////////////////////

using System.Collections.Generic;
using RimeLib.Frostbite.Core;
using RimeLib.Serialization;

namespace RimeLib.Serialization.Types;

/// <summary>UIScreenshotCompData, in Venice.</summary>
public interface IUIScreenshotCompData : IUIComponentData
{
	/// <summary>In Venice.</summary>
	bool AutoResizeImage { get; set; }
	/// <summary>In Venice.</summary>
	uint ResizeImageHeight { get; set; }
	/// <summary>In Venice.</summary>
	uint ResizeImageWidth { get; set; }
	/// <summary>In Venice.</summary>
	List<IScreenshotInfo> ScreenshotInfos { get; set; }
}
