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
	/// NationalItemListQueryData, declared in Talladega.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Talladega.<br/>
	/// </remarks>
	public interface INationalItemListQueryData :
		IEntityData
	{
		/// <remarks>
		/// DefaultCountryIsoCode: 'CString' in Talladega.<br/>
		/// Flags: LayoutImmutable in Talladega.<br/>
		/// Default: "" in Talladega.<br/>
		/// </remarks>
		string DefaultCountryIsoCode
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Countries: 'NationalityInfoAsset' in Talladega.<br/>
		/// Flags: none in Talladega.<br/>
		/// </remarks>
		INationalityInfoAsset? Countries
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Filter: 'NationalityItemListFilter' in Talladega.<br/>
		/// Flags: none in Talladega.<br/>
		/// </remarks>
		INationalityItemListFilter? Filter
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FilterType: 'NationalityFilter' in Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Talladega.<br/>
		/// Default: 2 in Talladega.<br/>
		/// </remarks>
		NationalityFilter FilterType
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
