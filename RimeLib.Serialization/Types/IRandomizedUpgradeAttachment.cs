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
	/// RandomizedUpgradeAttachment, declared in DAI.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in DAI.<br/>
	/// </remarks>
	public interface IRandomizedUpgradeAttachment
	{
		/// <remarks>
		/// UpgradeProbabiltyOverride: 'LootItemProbability' in DAI.<br/>
		/// Flags: Blittable | LayoutImmutable in DAI.<br/>
		/// Default: 7 in DAI.<br/>
		/// </remarks>
		LootItemProbability UpgradeProbabiltyOverride
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LootUpgradeSlot1: 'LootTableObject' in DAI.<br/>
		/// Flags: none in DAI.<br/>
		/// </remarks>
		ILootTableObject? LootUpgradeSlot1
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LootUpgradeSlot2: 'LootTableObject' in DAI.<br/>
		/// Flags: none in DAI.<br/>
		/// </remarks>
		ILootTableObject? LootUpgradeSlot2
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
