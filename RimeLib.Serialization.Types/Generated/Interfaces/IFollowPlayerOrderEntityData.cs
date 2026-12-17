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

/// <summary>FollowPlayerOrderEntityData, in Venice.</summary>
public interface IFollowPlayerOrderEntityData : IBFOrderEntityData
{
	/// <summary>In Venice.</summary>
	bool CombatForbidden { get; set; }
	/// <summary>In Venice.</summary>
	CtrRef<IFormationData> Formation { get; set; }
}
