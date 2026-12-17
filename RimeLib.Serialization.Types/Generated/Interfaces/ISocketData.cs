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

/// <summary>SocketData, in Havana, Venice, Warsaw.</summary>
public interface ISocketData : IDataContainer
{
	RefArray<ISocketObjectDataBase> AvailableObjects { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	GUID BelongsToUnlockAssetGuid { get; set; }
	int BoneId { get; set; }
	string BoneName { get; set; }
	LinearTransform BoneRigidTransform { get; set; }
	bool DefaultEnableSocketEntities { get; set; }
	bool Excluded { get; set; }
	bool ForceSocketEntitiesEnabled { get; set; }
	GearSlot GearSlot { get; set; }
	bool HideByLightToggle { get; set; }
	bool HideByZoomTransition { get; set; }
	SocketType SocketType { get; set; }
	LinearTransform Transform { get; set; }
	/// <summary>In Venice.</summary>
	CtrRef<IUnlockAssetBase> UnlockAsset { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	GUID UnlockAssetGuid { get; set; }
	bool UsesDefaultObject { get; set; }
}
