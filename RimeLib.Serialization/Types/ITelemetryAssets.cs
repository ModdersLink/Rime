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
	/// TelemetryAssets, declared in Contact.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Contact.<br/>
	/// </remarks>
	public interface ITelemetryAssets
	{
		/// <remarks>
		/// currencies: 'TelemetryCurrencies' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// Default: { real: null, premium: null, grind: null } in Contact.<br/>
		/// </remarks>
		ITelemetryCurrencies currencies
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// items: 'TelemetryInventoryItems' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// Default: { durable: null, consumable: null, pack: null } in Contact.<br/>
		/// </remarks>
		ITelemetryInventoryItems items
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
