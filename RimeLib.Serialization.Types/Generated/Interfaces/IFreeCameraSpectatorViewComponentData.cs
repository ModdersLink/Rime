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

/// <summary>FreeCameraSpectatorViewComponentData, in Havana, Warsaw.</summary>
public interface IFreeCameraSpectatorViewComponentData : ISpectatorViewComponentData
{
	/// <summary>In Havana, Warsaw.</summary>
	bool CheckCombatAreas { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool CheckSpectatorAreas { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	CtrRef<ICollidableFreeCameraData> FreeCameraData { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool Scannable { get; set; }
}
