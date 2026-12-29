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
	/// FloatProvider_ConstPercent, declared in Beyond, Contact, FC25, FC26, Glacier, Madden25, Madden26, Morrison, PVZGW2, PVZGW3.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, Contact, FC25, FC26, Glacier, Madden25, Madden26, Morrison, PVZGW2, PVZGW3.<br/>
	/// </remarks>
	public interface IFloatProvider_ConstPercent :
		IFloatProvider
	{
		/// <remarks>
		/// Percent: 'Float32' in Beyond, Contact, FC25, FC26, Madden25, Madden26, Morrison, PVZGW2, PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Contact, FC25, Madden25, Morrison, PVZGW2, PVZGW3, Blittable in FC26, Madden26.<br/>
		/// Default: 0.0 in Beyond, Contact, FC26, Madden25, Madden26, Morrison, PVZGW2, PVZGW3.<br/>
		/// </remarks>
		float Percent
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// percent: 'Float32' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: 0.0 in Glacier.<br/>
		/// </remarks>
		float percent
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
