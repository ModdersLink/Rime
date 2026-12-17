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

/// <summary>WeaponSocketObjectData, in Havana, Venice, Warsaw.</summary>
public interface IWeaponSocketObjectData : ISocketObjectDataBase
{
	/// <summary>In Venice.</summary>
	CtrRef<IAsset> Asset1p { get; set; }
	/// <summary>In Venice.</summary>
	CtrRef<IAsset> Asset1pzoom { get; set; }
	/// <summary>In Venice.</summary>
	CtrRef<IAsset> Asset3p { get; set; }
	/// <summary>In Venice.</summary>
	List<uint> ReferencedAssetHashes { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	CtrRef<IAsset> Used1p { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	CtrRef<IAsset> Used1pZoom { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	CtrRef<IAsset> Used3p { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	CtrRef<IAsset> Used3pZoom { get; set; }
}
