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
	/// MPOffer, declared in DAI.
	/// </summary>
	/// <remarks>
	/// Flags: Class in DAI.<br/>
	/// </remarks>
	public interface IMPOffer :
		IMPBaseType
	{
		/// <remarks>
		/// AvailableQuantityConsumable: 'MPConsumable' in DAI.<br/>
		/// Flags: none in DAI.<br/>
		/// </remarks>
		IMPConsumable? AvailableQuantityConsumable
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Expression: 'CString' in DAI.<br/>
		/// Flags: LayoutImmutable in DAI.<br/>
		/// Default: "" in DAI.<br/>
		/// </remarks>
		string Expression
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FirstPartyID: 'Int32' in DAI.<br/>
		/// Flags: Blittable | LayoutImmutable in DAI.<br/>
		/// Default: 0 in DAI.<br/>
		/// </remarks>
		int FirstPartyID
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LootTable: 'MPLootTableObject' in DAI.<br/>
		/// Flags: none in DAI.<br/>
		/// </remarks>
		IMPLootTableObject? LootTable
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CostList: 'MPCost[]' in DAI.<br/>
		/// Flags: none in DAI.<br/>
		/// </remarks>
		IList<IMPCost?> CostList
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UserProperties: 'MPUserProperties' in DAI.<br/>
		/// Flags: none in DAI.<br/>
		/// </remarks>
		IMPUserProperties? UserProperties
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
