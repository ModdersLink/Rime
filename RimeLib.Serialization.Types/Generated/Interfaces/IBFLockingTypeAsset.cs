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

/// <summary>BFLockingTypeAsset, in Havana, Warsaw.</summary>
public interface IBFLockingTypeAsset : ILockingTypeAsset
{
	/// <summary>In Havana, Warsaw.</summary>
	string ChevronIconName { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	string LockedGuidingText { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	uint LockedQuadSpacing { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	string LockedText { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float LockingBlinkInterval { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	string LockingIconName { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	uint LockingQuadSpacingStart { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	string NotLockedGuidingText { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	string TargetIconName { get; set; }
}
