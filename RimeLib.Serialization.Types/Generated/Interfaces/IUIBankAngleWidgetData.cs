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

/// <summary>UIBankAngleWidgetData, in Havana, Warsaw.</summary>
public interface IUIBankAngleWidgetData : IBFUIWidgetEntityData
{
	/// <summary>In Havana, Warsaw.</summary>
	int LinesOffsetY { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	string LinesTexture { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	int MarkerOffsetY { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	string MarkerTexture { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	int MaxAngle { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	int MinAngle { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool Mirrored { get; set; }
}
