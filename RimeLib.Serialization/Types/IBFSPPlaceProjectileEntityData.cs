///////////////////////////////////////////////////////////////
//                                                           //
// This is an automatically generated file.                  //
// Do *NOT* modify unless you really know what you're doing. //
//                                                           //
///////////////////////////////////////////////////////////////

using System;
using System.Collections.Generic;
using RimeLib.Frostbite.Core;

namespace Rime.Serialization.Types
{
	/// <summary>
	/// BFSPPlaceProjectileEntityData, declared in Glacier.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Glacier.<br/>
	/// </remarks>
	public interface IBFSPPlaceProjectileEntityData :
		IEntityData
	{
		/// <remarks>
		/// ShootSpace: 'LinearTransform' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: { Right: { X: 1.0, Y: 0.0, Z: 0.0 }, Up: { X: 0.0, Y: 1.0, Z: 0.0 }, Forward: { X: 0.0, Y: 0.0, Z: 1.0 }, Trans: { X: 0.0, Y: 0.0, Z: 0.0 } } in Glacier.<br/>
		/// </remarks>
		ILinearTransform ShootSpace
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PlaceProjectileData: '_type_0x10fd315f' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// Default: { ProjectileBlueprint: null, UnlockAssetGuid: "00000000-0000-0000-0000-000000000000", HasUnlockAssetGuid: false } in Glacier.<br/>
		/// </remarks>
		I_type_0x10fd315f PlaceProjectileData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Realm: 'Realm' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: 1 in Glacier.<br/>
		/// </remarks>
		Realm Realm
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
