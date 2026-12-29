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
	/// BTFunc, declared in Beyond, Contact, DAI, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, NFS12, PVZGW1, PVZGW2, PVZGW3.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, Contact, DAI, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, NFS12, PVZGW1, PVZGW2, PVZGW3.<br/>
	/// </remarks>
	public interface IBTFunc :
		IDataContainer
	{
		/// <remarks>
		/// FuncType: 'EFuncType' in Beyond, Contact, DAI, Morrison, NFS12, PVZGW1, PVZGW2, PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Contact, DAI, Morrison, PVZGW1, PVZGW2, PVZGW3, none in NFS12.<br/>
		/// Default: 0 in DAI, NFS12, PVZGW1, PVZGW2.<br/>
		/// </remarks>
		EFuncType FuncType
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
