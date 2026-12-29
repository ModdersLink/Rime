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
	/// StatItemAsset, declared in DAI.
	/// </summary>
	/// <remarks>
	/// Flags: Class in DAI.<br/>
	/// </remarks>
	public interface IStatItemAsset :
		IBaseItemAsset
	{
		/// <remarks>
		/// Quality: 'ItemQuality' in DAI.<br/>
		/// Flags: Blittable | LayoutImmutable in DAI.<br/>
		/// Default: 0 in DAI.<br/>
		/// </remarks>
		ItemQuality Quality
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Level: 'UInt32' in DAI.<br/>
		/// Flags: Blittable | LayoutImmutable in DAI.<br/>
		/// Default: 0 in DAI.<br/>
		/// </remarks>
		uint Level
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PrimaryStat: 'BWStat' in DAI.<br/>
		/// Flags: none in DAI.<br/>
		/// </remarks>
		IBWStat? PrimaryStat
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Stats: 'ItemStats[]' in DAI.<br/>
		/// Flags: none in DAI.<br/>
		/// </remarks>
		IList<IItemStats?> Stats
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Abilities: 'BWAbility[]' in DAI.<br/>
		/// Flags: none in DAI.<br/>
		/// </remarks>
		IList<IBWAbility?> Abilities
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DefaultClothTint: 'BaseMaterial' in DAI.<br/>
		/// Flags: none in DAI.<br/>
		/// </remarks>
		IBaseMaterial? DefaultClothTint
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DefaultSecondClothTint: 'BaseMaterial' in DAI.<br/>
		/// Flags: none in DAI.<br/>
		/// </remarks>
		IBaseMaterial? DefaultSecondClothTint
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DefaultLeatherTint: 'BaseMaterial' in DAI.<br/>
		/// Flags: none in DAI.<br/>
		/// </remarks>
		IBaseMaterial? DefaultLeatherTint
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DefaultMetalTint: 'BaseMaterial' in DAI.<br/>
		/// Flags: none in DAI.<br/>
		/// </remarks>
		IBaseMaterial? DefaultMetalTint
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DamageType: 'Int32' in DAI.<br/>
		/// Flags: Blittable | LayoutImmutable in DAI.<br/>
		/// Default: -1 in DAI.<br/>
		/// </remarks>
		int DamageType
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ApplyPrimaryStatToCharacterOnEquip: 'Boolean' in DAI.<br/>
		/// Flags: Blittable | LayoutImmutable in DAI.<br/>
		/// Default: false in DAI.<br/>
		/// </remarks>
		bool ApplyPrimaryStatToCharacterOnEquip
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
