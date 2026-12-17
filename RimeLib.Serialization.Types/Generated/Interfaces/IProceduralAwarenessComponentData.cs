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

/// <summary>ProceduralAwarenessComponentData, in Warsaw.</summary>
public interface IProceduralAwarenessComponentData : IGameComponentData
{
	/// <summary>In Warsaw.</summary>
	IProceduralAwarenessComponentBinding Binding { get; set; }
	/// <summary>In Warsaw.</summary>
	bool DisableRandomForcedLooksAtPlayer { get; set; }
	/// <summary>In Warsaw.</summary>
	bool Enabled { get; set; }
	/// <summary>In Warsaw.</summary>
	bool ForceLookAtPlayer { get; set; }
	/// <summary>In Warsaw.</summary>
	Vec3 TargetOverride { get; set; }
	/// <summary>In Warsaw.</summary>
	bool UseTargetOverride { get; set; }
}
