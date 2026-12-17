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

/// <summary>UnlockComponentData, in Havana, Venice, Warsaw.</summary>
public interface IUnlockComponentData : IComponentData
{
	/// <summary>In Havana, Warsaw.</summary>
	bool DeactivateCheckOnEnteringEntry { get; set; }
	bool InvertUnlockTest { get; set; }
	CtrRef<IUnlockAssetBase> UnlockAsset { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	GUID UnlockAssetGuid { get; set; }
	uint UnlockDataKey { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	uint UnlockIdentifier { get; set; }
	bool UnlockableFromAllEntries { get; set; }
}
