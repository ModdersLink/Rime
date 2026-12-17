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

/// <summary>AimingConstraintEntityData, in Venice, Warsaw.</summary>
public interface IAimingConstraintEntityData : IEntityData
{
	/// <summary>In Venice, Warsaw.</summary>
	CtrRef<IAimingConstraintEntityCommonData> CommonData { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool EnabledInProne { get; set; }
}
