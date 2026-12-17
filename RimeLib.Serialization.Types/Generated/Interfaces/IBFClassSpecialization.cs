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

/// <summary>BFClassSpecialization, in Warsaw.</summary>
public interface IBFClassSpecialization : IUnlockAssetBase, IDataContainerPolicyAsset
{
	/// <summary>In Warsaw.</summary>
	RefArray<IUnlockAssetBase> FieldSpecUnlocks { get; set; }
}
