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
	/// BFUIWeaponClassObjectEntityData, declared in Casablanca.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Casablanca.<br/>
	/// </remarks>
	public interface IBFUIWeaponClassObjectEntityData :
		IEntityData
	{
		/// <remarks>
		/// StaticWeaponClass: 'BFUIWeaponClassStruct' in Casablanca.<br/>
		/// Flags: Blittable | Homogeneous in Casablanca.<br/>
		/// Default: { WeaponClassGuid: "00000000-0000-0000-0000-000000000000" } in Casablanca.<br/>
		/// </remarks>
		IBFUIWeaponClassStruct StaticWeaponClass
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
