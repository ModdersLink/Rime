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
	/// MEWeaponAugmentationBase, declared in Contact.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Contact.<br/>
	/// </remarks>
	public interface IMEWeaponAugmentationBase :
		IMEAugmentationBase
	{
		/// <remarks>
		/// HeldBaseStats: 'BWStatElement[]' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// </remarks>
		IList<IBWStatElement> HeldBaseStats
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HeldStats: 'BWStatAggragationElement[]' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// </remarks>
		IList<IBWStatAggragationElement> HeldStats
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SupportedTypes: 'WeaponTypeSelector' in Contact.<br/>
		/// Flags: Blittable in Contact.<br/>
		/// Default: { Pistols: true, AssaultRifles: true, Shotguns: true, SniperRifles: true, MeleeWeapons: false } in Contact.<br/>
		/// </remarks>
		IWeaponTypeSelector SupportedTypes
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
