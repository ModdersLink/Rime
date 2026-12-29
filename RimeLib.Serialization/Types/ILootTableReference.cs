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
	/// LootTableReference, declared in DAI.
	/// </summary>
	/// <remarks>
	/// Flags: Class in DAI.<br/>
	/// </remarks>
	public interface ILootTableReference :
		IDataContainer
	{
		/// <remarks>
		/// Weight: 'Float32' in DAI.<br/>
		/// Flags: Blittable | LayoutImmutable in DAI.<br/>
		/// Default: 0.0 in DAI.<br/>
		/// </remarks>
		float Weight
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LootTable: 'LootTableObject' in DAI.<br/>
		/// Flags: none in DAI.<br/>
		/// </remarks>
		ILootTableObject? LootTable
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// WeightMultiplier: 'Float32' in DAI.<br/>
		/// Flags: Blittable | LayoutImmutable in DAI.<br/>
		/// Default: -1.0 in DAI.<br/>
		/// </remarks>
		float WeightMultiplier
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
