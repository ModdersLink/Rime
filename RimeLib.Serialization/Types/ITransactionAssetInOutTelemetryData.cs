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
	/// TransactionAssetInOutTelemetryData, declared in Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Morrison.<br/>
	/// </remarks>
	public interface ITransactionAssetInOutTelemetryData
	{
		/// <remarks>
		/// Items: 'TransactionItemSet' in Morrison.<br/>
		/// Flags: none in Morrison.<br/>
		/// Default: { Consumable: null, Entitlement: null, Pack: null, Durable: null } in Morrison.<br/>
		/// </remarks>
		ITransactionItemSet Items
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Currencies: 'TransactionCurrencySet' in Morrison.<br/>
		/// Flags: none in Morrison.<br/>
		/// Default: { Grind: null, Premium: null } in Morrison.<br/>
		/// </remarks>
		ITransactionCurrencySet Currencies
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
