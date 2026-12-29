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
	/// CharacterWeaponComponentData, declared in NFS12, Venice.
	/// </summary>
	/// <remarks>
	/// Flags: Class in NFS12, Venice.<br/>
	/// </remarks>
	public interface ICharacterWeaponComponentData :
		IComponentData
	{
		/// <remarks>
		/// DefaultWeaponBlueprint: 'SoldierWeaponBlueprint' in NFS12, Venice.<br/>
		/// Flags: none in NFS12, Venice.<br/>
		/// </remarks>
		ISoldierWeaponBlueprint? DefaultWeaponBlueprint
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AimBoneName: 'CString' in NFS12, Venice.<br/>
		/// Flags: LayoutImmutable in NFS12, Venice.<br/>
		/// Default: "" in NFS12, Venice.<br/>
		/// </remarks>
		string AimBoneName
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// WeaponSkeleton: 'SkeletonAsset' in NFS12, Venice.<br/>
		/// Flags: none in NFS12, Venice.<br/>
		/// </remarks>
		ISkeletonAsset? WeaponSkeleton
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
