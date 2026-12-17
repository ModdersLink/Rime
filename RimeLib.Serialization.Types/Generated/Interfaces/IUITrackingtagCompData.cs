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

/// <summary>UITrackingtagCompData, in Venice.</summary>
public interface IUITrackingtagCompData : IUI3dIconCompData
{
	/// <summary>In Venice.</summary>
	bool ShowUnlockedLockAlways { get; set; }
	/// <summary>In Venice.</summary>
	bool ShowUnlockedLockOnHeat { get; set; }
	/// <summary>In Venice.</summary>
	bool ShowUnlockedLockOnLaserPainted { get; set; }
	/// <summary>In Venice.</summary>
	bool ShowUnlockedLockOnRadar { get; set; }
}
