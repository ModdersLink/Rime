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
	/// MarketplaceInfoMetaDef, declared in Madden25, Madden26, Talladega.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Madden25, Madden26, Talladega.<br/>
	/// </remarks>
	public interface IMarketplaceInfoMetaDef :
		IMarketplaceItemData
	{
		/// <remarks>
		/// NextStoreRefreshDate: 'CString' in Madden25, Madden26, Talladega.<br/>
		/// Flags: LayoutImmutable in Madden25, Talladega, none in Madden26.<br/>
		/// </remarks>
		string NextStoreRefreshDate
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FiltersVersion: 'Int32' in Madden25, Madden26, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Madden25, Talladega, Blittable in Madden26.<br/>
		/// </remarks>
		int FiltersVersion
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Version: 'Int32' in Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Talladega.<br/>
		/// </remarks>
		new int Version
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
