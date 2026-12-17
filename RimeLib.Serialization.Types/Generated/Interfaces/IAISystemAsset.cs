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

/// <summary>AISystemAsset, in Venice.</summary>
public interface IAISystemAsset : IGameAISystem
{
	/// <summary>In Venice.</summary>
	CtrRef<IAIVehicleTypes> Behaviours { get; set; }
	/// <summary>In Venice.</summary>
	CtrRef<IOrderSettings> Orders { get; set; }
	/// <summary>In Venice.</summary>
	CtrRef<IAISettingsData> Settings { get; set; }
}
