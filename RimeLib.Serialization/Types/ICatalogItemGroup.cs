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
	/// CatalogItemGroup, declared in Casablanca.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Casablanca.<br/>
	/// </remarks>
	public interface ICatalogItemGroup :
		IAsset
	{
		/// <remarks>
		/// GameType: 'CatalogGameType' in Casablanca.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca.<br/>
		/// Default: 0 in Casablanca.<br/>
		/// </remarks>
		CatalogGameType GameType
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
