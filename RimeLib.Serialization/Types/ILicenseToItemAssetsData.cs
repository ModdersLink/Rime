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
	/// LicenseToItemAssetsData, declared in Genesis.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Genesis.<br/>
	/// </remarks>
	public interface ILicenseToItemAssetsData :
		IDataContainerPolicyAsset
	{
		/// <remarks>
		/// LicenseName: 'CString' in Genesis.<br/>
		/// Flags: LayoutImmutable in Genesis.<br/>
		/// Default: "" in Genesis.<br/>
		/// </remarks>
		string LicenseName
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LicenseItems: 'LicenseItemsData[]' in Genesis.<br/>
		/// Flags: none in Genesis.<br/>
		/// </remarks>
		IList<ILicenseItemsData?> LicenseItems
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
