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
	/// MEWeaponProjectileAugmentation, declared in Contact.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Contact.<br/>
	/// Default of MEAugmentation.IsExclusive: true in Contact.<br/>
	/// </remarks>
	public interface IMEWeaponProjectileAugmentation :
		IMEWeaponAugmentationBase
	{
		/// <remarks>
		/// TargetOverride: 'EntityProvider' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// </remarks>
		IEntityProvider? TargetOverride
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PelletSpreadData: 'PelletSpreadData' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// </remarks>
		IPelletSpreadData? PelletSpreadData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RemovePelletSpread: 'Boolean' in Contact.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact.<br/>
		/// Default: false in Contact.<br/>
		/// </remarks>
		bool RemovePelletSpread
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
