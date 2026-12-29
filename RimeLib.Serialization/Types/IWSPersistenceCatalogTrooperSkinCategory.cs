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
	/// WSPersistenceCatalogTrooperSkinCategory, declared in Walrus.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Walrus.<br/>
	/// </remarks>
	public interface IWSPersistenceCatalogTrooperSkinCategory :
		IWSPersistenceCatalogAbilityCategoryBase
	{
		/// <remarks>
		/// Unlocks: 'WSPersistenceTrooperSkinUnlockData[]' in Walrus.<br/>
		/// Flags: none in Walrus.<br/>
		/// </remarks>
		IList<IWSPersistenceTrooperSkinUnlockData> Unlocks
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Prefix: 'CString' in Walrus.<br/>
		/// Flags: LayoutImmutable in Walrus.<br/>
		/// Default: "" in Walrus.<br/>
		/// </remarks>
		string Prefix
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
