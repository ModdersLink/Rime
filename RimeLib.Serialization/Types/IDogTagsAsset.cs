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
	/// DogTagsAsset, declared in Havana, PVZGW1, Tunguska, Venice, Warsaw.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Havana, PVZGW1, Tunguska, Venice, Warsaw.<br/>
	/// </remarks>
	public interface IDogTagsAsset :
		IAsset
	{
		/// <remarks>
		/// MeleeKillWeapon: 'StatsCategoryWeaponData' in Havana, PVZGW1, Tunguska, Venice, Warsaw.<br/>
		/// Flags: none in Havana, PVZGW1, Tunguska, Venice, Warsaw.<br/>
		/// </remarks>
		IStatsCategoryWeaponData? MeleeKillWeapon
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BasicDogTags: 'BasicDogTagData[]' in Havana, PVZGW1, Tunguska, Venice, Warsaw.<br/>
		/// Flags: none in Havana, PVZGW1, Tunguska, Venice, Warsaw.<br/>
		/// </remarks>
		IList<IBasicDogTagData?> BasicDogTags
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AdvancedDogTags: 'AdvancedDogTagData[]' in Havana, PVZGW1, Tunguska, Venice, Warsaw.<br/>
		/// Flags: none in Havana, PVZGW1, Tunguska, Venice, Warsaw.<br/>
		/// </remarks>
		IList<IAdvancedDogTagData?> AdvancedDogTags
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
