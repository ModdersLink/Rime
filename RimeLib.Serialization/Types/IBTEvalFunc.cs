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
	/// BTEvalFunc, declared in Beyond, Contact, DAI, Morrison, NFS12, PVZGW1, PVZGW2, PVZGW3.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, Contact, DAI, Morrison, NFS12, PVZGW1, PVZGW2, PVZGW3.<br/>
	/// Default of BTFunc.FuncType: 1 in DAI, NFS12, PVZGW1, PVZGW2.<br/>
	/// </remarks>
	public interface IBTEvalFunc :
		IBTFunc
	{
		/// <remarks>
		/// Inverted: 'Boolean' in Beyond, Contact, DAI, Morrison, NFS12, PVZGW1, PVZGW2, PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Contact, DAI, Morrison, NFS12, PVZGW1, PVZGW2, PVZGW3.<br/>
		/// Default: false in Beyond, Contact, DAI, Morrison, NFS12, PVZGW1, PVZGW2, PVZGW3.<br/>
		/// </remarks>
		bool Inverted
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
