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

/// <summary>LockingAndHomingData, in Havana, Warsaw.</summary>
public interface ILockingAndHomingData : IEbxSerializable
{
	/// <summary>In Havana, Warsaw.</summary>
	bool FireOnlyWhenLockedOn { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool IsGuided { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool IsGuidedHoming { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool IsGuidedWhenZoomed { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool IsHoming { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	WarnTarget WarnLock { get; set; }
}
