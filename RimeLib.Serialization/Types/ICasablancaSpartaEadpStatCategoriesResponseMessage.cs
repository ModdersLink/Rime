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
	/// CasablancaSpartaEadpStatCategoriesResponseMessage, declared in Casablanca.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Casablanca.<br/>
	/// </remarks>
	public interface ICasablancaSpartaEadpStatCategoriesResponseMessage :
		ISpartaPayload
	{
		/// <remarks>
		/// EadpCategories: 'CasablancaSpartaEadpStatCategoriesData' in Casablanca.<br/>
		/// Flags: none in Casablanca.<br/>
		/// Default: { MpCategory: "", CoopCategory: "", SpCategory: "", RoyaleCategory: "", CommonCategory: "" } in Casablanca.<br/>
		/// </remarks>
		ICasablancaSpartaEadpStatCategoriesData EadpCategories
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DataReady: 'Boolean' in Casablanca.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca.<br/>
		/// Default: false in Casablanca.<br/>
		/// </remarks>
		bool DataReady
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
