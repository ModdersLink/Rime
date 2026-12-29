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
	/// AmmoPouch, declared in Casablanca, Glacier.
	/// </summary>
	/// <remarks>
	/// Flags: Blittable | Homogeneous | ValueType in Casablanca, ValueType in Glacier.<br/>
	/// </remarks>
	public interface IAmmoPouch
	{
		/// <summary>
		/// The type of AmmoPouch.AmmoType, which differs between games.
		/// </summary>
		/// <remarks>
		/// SharedAmmoType: 'SharedAmmoType' from Casablanca.<br/>
		/// IPackedEnumerationInt: 'PackedEnumerationInt' from Glacier.<br/>
		/// </remarks>
		public union AmmoTypeUnion(SharedAmmoType, IPackedEnumerationInt);

		/// <remarks>
		/// AmmoType: 'SharedAmmoType' in Casablanca, 'PackedEnumerationInt' in Glacier.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, none in Glacier.<br/>
		/// Default: 0 in Casablanca, { Item: null } in Glacier.<br/>
		/// </remarks>
		AmmoTypeUnion AmmoType
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CurrentAmount: 'Int32' in Casablanca, Glacier.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Blittable in Glacier.<br/>
		/// Default: 0 in Casablanca, Glacier.<br/>
		/// </remarks>
		int CurrentAmount
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaxAmount: 'Int32' in Casablanca, Glacier.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Blittable in Glacier.<br/>
		/// Default: 100 in Casablanca, Glacier.<br/>
		/// </remarks>
		int MaxAmount
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AmmoWeight: 'Float32' in Casablanca, Glacier.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Blittable in Glacier.<br/>
		/// Default: 1.0 in Casablanca, Glacier.<br/>
		/// </remarks>
		float AmmoWeight
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LootItem: 'PackedEnumerationInt' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// Default: { Item: null } in Glacier.<br/>
		/// </remarks>
		IPackedEnumerationInt LootItem
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DropSize: 'Int32' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: 30 in Glacier.<br/>
		/// </remarks>
		int DropSize
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ShouldAppearInSharedAmmoPouch: 'Boolean' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: true in Glacier.<br/>
		/// </remarks>
		bool ShouldAppearInSharedAmmoPouch
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
