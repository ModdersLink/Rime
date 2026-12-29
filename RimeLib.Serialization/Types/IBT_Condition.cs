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
	/// BT_Condition, declared in Beyond, Contact, Morrison, PVZGW2, PVZGW3.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, Contact, Morrison, PVZGW2, PVZGW3.<br/>
	/// </remarks>
	public interface IBT_Condition :
		IBTEvalFunc
	{
		/// <remarks>
		/// Condition: 'BoolProvider' in Beyond, Contact, Morrison, PVZGW2, PVZGW3.<br/>
		/// Flags: none in Beyond, Contact, Morrison, PVZGW2, PVZGW3.<br/>
		/// </remarks>
		IBoolProvider? Condition
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
