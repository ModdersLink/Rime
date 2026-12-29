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
	/// FloatProvider_TimeDilation, declared in Beyond, Contact, DAI, FC25, FC26, Glacier, Madden25, Madden26, Morrison, PVZGW3.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, Contact, DAI, FC25, FC26, Glacier, Madden25, Madden26, Morrison, PVZGW3.<br/>
	/// </remarks>
	public interface IFloatProvider_TimeDilation :
		IFloatProvider
	{
		/// <remarks>
		/// TimeDeltaType: 'TimeDeltaType' in Beyond, Contact, DAI, FC25, FC26, Glacier, Madden25, Madden26, Morrison, PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Contact, DAI, FC25, Madden25, Morrison, PVZGW3, Blittable in FC26, Glacier, Madden26.<br/>
		/// Default: 2 in Beyond, Contact, DAI, FC26, Glacier, Madden25, Madden26, Morrison, PVZGW3.<br/>
		/// </remarks>
		TimeDeltaType TimeDeltaType
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Owner: 'EntityProvider' in Glacier, Morrison.<br/>
		/// Flags: none in Glacier, Morrison.<br/>
		/// </remarks>
		IEntityProvider? Owner
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
