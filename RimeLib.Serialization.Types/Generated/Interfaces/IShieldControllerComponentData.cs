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

/// <summary>ShieldControllerComponentData, in Warsaw.</summary>
public interface IShieldControllerComponentData : IGameComponentData
{
	/// <summary>In Warsaw.</summary>
	bool Enabled { get; set; }
	/// <summary>In Warsaw.</summary>
	CtrRef<IObjectBlueprint> Shield { get; set; }
	/// <summary>In Warsaw.</summary>
	TeamId Team { get; set; }
}
