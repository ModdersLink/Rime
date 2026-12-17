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

/// <summary>UIInteractionCompData, in Venice.</summary>
public interface IUIInteractionCompData : IUI3dIconCompData
{
	/// <summary>In Venice.</summary>
	bool PickupShrinkSnap { get; set; }
	/// <summary>In Venice.</summary>
	bool RepairSnapCircle { get; set; }
	/// <summary>In Venice.</summary>
	float RepairSnapDistance { get; set; }
}
