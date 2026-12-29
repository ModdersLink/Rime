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
	/// OtherSoldierWeaponUnlockMappingData, declared in Casablanca.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Casablanca.<br/>
	/// </remarks>
	public interface IOtherSoldierWeaponUnlockMappingData
	{
		/// <remarks>
		/// Unlock: 'Guid' in Casablanca.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca.<br/>
		/// Default: "00000000-0000-0000-0000-000000000000" in Casablanca.<br/>
		/// </remarks>
		Guid Unlock
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OtherWeapons: 'Guid[]' in Casablanca.<br/>
		/// Flags: none in Casablanca.<br/>
		/// </remarks>
		IList<Guid> OtherWeapons
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AdditionalUnlocks: 'UnlockAssetBase[]' in Casablanca.<br/>
		/// Flags: none in Casablanca.<br/>
		/// </remarks>
		IList<IUnlockAssetBase?> AdditionalUnlocks
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
