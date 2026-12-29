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
	/// BT_AddDataToContext, declared in Contact, Morrison, PVZGW2, PVZGW3.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Contact, Morrison, PVZGW2, PVZGW3.<br/>
	/// </remarks>
	public interface IBT_AddDataToContext :
		IBTTaskFunc
	{
		/// <remarks>
		/// DataContainerType: 'CString' in Contact, Morrison, PVZGW2, PVZGW3.<br/>
		/// Flags: LayoutImmutable in Contact, Morrison, PVZGW2, PVZGW3.<br/>
		/// Default: "" in Contact, Morrison, PVZGW2, PVZGW3.<br/>
		/// </remarks>
		string DataContainerType
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Condition: 'BoolProvider' in Contact, Morrison, PVZGW3.<br/>
		/// Flags: none in Contact, Morrison, PVZGW3.<br/>
		/// </remarks>
		IBoolProvider? Condition
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
