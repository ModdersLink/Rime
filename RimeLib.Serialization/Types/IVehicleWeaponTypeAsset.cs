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
	/// VehicleWeaponTypeAsset, declared in Genesis, Jupiter.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Genesis, Jupiter.<br/>
	/// </remarks>
	public interface IVehicleWeaponTypeAsset :
		IDataContainerPolicyAsset
	{
		/// <remarks>
		/// Material: 'MaterialDecl' in Genesis, Jupiter.<br/>
		/// Flags: Blittable in Genesis, Jupiter.<br/>
		/// Default: { Packed: 0 } in Genesis, Jupiter.<br/>
		/// </remarks>
		IMaterialDecl Material
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// WeaponId: 'UInt32' in Genesis, Jupiter.<br/>
		/// Flags: Blittable | LayoutImmutable in Genesis, Jupiter.<br/>
		/// Default: 0 in Genesis, Jupiter.<br/>
		/// </remarks>
		uint WeaponId
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
