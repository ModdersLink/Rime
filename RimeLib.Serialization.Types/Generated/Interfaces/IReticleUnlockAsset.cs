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

/// <summary>ReticleUnlockAsset, in Havana.</summary>
public interface IReticleUnlockAsset : IGatedUnlock
{
	/// <summary>In Havana.</summary>
	Vec4 Color { get; set; }
	/// <summary>In Havana.</summary>
	CtrRef<IDataContainer> ReticleTexture { get; set; }
}
