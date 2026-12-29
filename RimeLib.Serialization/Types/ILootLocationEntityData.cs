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
	/// LootLocationEntityData, declared in Casablanca, Glacier.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Casablanca, Glacier.<br/>
	/// Default of LocalLocatorEntityData.Realm: 1 in Casablanca, Glacier.<br/>
	/// </remarks>
	public interface ILootLocationEntityData :
		ILocalLocatorEntityData
	{
		/// <remarks>
		/// LocationProbability: 'Int32' in Casablanca.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca.<br/>
		/// Default: 100 in Casablanca.<br/>
		/// </remarks>
		int LocationProbability
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ChanceModifiers: 'LootChanceModifier[]' in Casablanca.<br/>
		/// Flags: none in Casablanca.<br/>
		/// </remarks>
		IList<ILootChanceModifier?> ChanceModifiers
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LootBucket: 'PackedEnumerationInt' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// Default: { Item: null } in Glacier.<br/>
		/// </remarks>
		IPackedEnumerationInt LootBucket
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
