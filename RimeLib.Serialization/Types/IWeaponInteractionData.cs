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
	/// WeaponInteractionData, declared in Casablanca, Havana, Tunguska, Warsaw.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Casablanca, Havana, Tunguska, Warsaw.<br/>
	/// </remarks>
	public interface IWeaponInteractionData
	{
		/// <remarks>
		/// WeaponToInteractWith: 'SoldierWeaponUnlockAsset' in Casablanca, Havana, Tunguska, Warsaw.<br/>
		/// Flags: none in Casablanca, Havana, Tunguska, Warsaw.<br/>
		/// </remarks>
		ISoldierWeaponUnlockAsset? WeaponToInteractWith
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OnlyManDownTargets: 'Boolean' in Casablanca, Havana, Tunguska, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Havana, Tunguska, Warsaw.<br/>
		/// Default: false in Casablanca, Havana, Tunguska, Warsaw.<br/>
		/// </remarks>
		bool OnlyManDownTargets
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
