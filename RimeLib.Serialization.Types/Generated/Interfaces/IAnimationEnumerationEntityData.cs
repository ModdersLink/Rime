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

/// <summary>AnimationEnumerationEntityData, in Havana, Venice, Warsaw.</summary>
public interface IAnimationEnumerationEntityData : IEntityData
{
	CtrRef<IAntEnumeration> AntEnum { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool DetectChangesFromStart { get; set; }
	Realm Realm { get; set; }
}
