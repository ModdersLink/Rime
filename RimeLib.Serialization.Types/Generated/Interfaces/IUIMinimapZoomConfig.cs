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

/// <summary>UIMinimapZoomConfig, in Venice.</summary>
public interface IUIMinimapZoomConfig : IEbxSerializable
{
	/// <summary>In Venice.</summary>
	IMinimapData Data { get; set; }
	/// <summary>In Venice.</summary>
	UIMinimapZoomState State { get; set; }
}
