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

/// <summary>UITurretRotationWidgetData, in Havana, Warsaw.</summary>
public interface IUITurretRotationWidgetData : IBFUIWidgetEntityData
{
	/// <summary>In Havana, Warsaw.</summary>
	string GunnerModeProperty { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	string MachineGunTexture { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	int MachineGunYOffset { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	string MainGunTexture { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	int MainGunYOffset { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	string TankBodyTexture { get; set; }
}
