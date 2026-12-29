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
	/// WSPersistenceCatalogData, declared in Walrus.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Walrus.<br/>
	/// </remarks>
	public interface IWSPersistenceCatalogData :
		IAsset
	{
		/// <remarks>
		/// ConsolationCurrency: 'ConsolationCurrency' in Walrus.<br/>
		/// Flags: none in Walrus.<br/>
		/// Default: { CurrencyName: "credits", Count: 50 } in Walrus.<br/>
		/// </remarks>
		IConsolationCurrency ConsolationCurrency
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AbilityMetaData: 'WSPersistenceCatalogAbilityMetaData[]' in Walrus.<br/>
		/// Flags: none in Walrus.<br/>
		/// </remarks>
		IList<IWSPersistenceCatalogAbilityMetaData> AbilityMetaData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
