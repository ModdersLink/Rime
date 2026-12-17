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

/// <summary>LinkDebugEntityData, in Warsaw.</summary>
public interface ILinkDebugEntityData : IEntityData, IDataBusPeer
{
	/// <summary>In Warsaw.</summary>
	bool ExpectAllTargetsToBeDynamic { get; set; }
	/// <summary>In Warsaw.</summary>
	bool ExpectAllTargetsToBeImmutable { get; set; }
	/// <summary>In Warsaw.</summary>
	bool ExpectAllTargetsToBeInSameSubLevel { get; set; }
	/// <summary>In Warsaw.</summary>
	bool ExpectAllTargetsToBeResolvableFromSource { get; set; }
	/// <summary>In Warsaw.</summary>
	uint ExpectedTargetDataCountInRuntime { get; set; }
	/// <summary>In Warsaw.</summary>
	uint ExpectedTargetInstanceCountInRuntime { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	/// <summary>Inherited from two bases; this one name reaches both.</summary>
	new uint Flags { get; set; }
	/// <summary>In Warsaw.</summary>
	Realm Realm { get; set; }
}
