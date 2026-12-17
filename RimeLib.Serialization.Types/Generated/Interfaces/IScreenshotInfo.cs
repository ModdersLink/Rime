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

/// <summary>ScreenshotInfo, in Venice, Warsaw.</summary>
public interface IScreenshotInfo : IEbxSerializable
{
	/// <summary>In Venice, Warsaw.</summary>
	bool CropImage { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	uint CropImageX1 { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	uint CropImageX2 { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	uint CropImageY1 { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	uint CropImageY2 { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	string Name { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool ResizeOutputImage { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	uint ResizeOutputImageHeight { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	uint ResizeOutputImageWidth { get; set; }
}
