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
	/// BoolProvider_EntityCompare, declared in Beyond, Contact, DAI, FC25, FC26, Glacier, Madden25, Madden26, Morrison, PVZGW2, PVZGW3.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, Contact, DAI, FC25, FC26, Glacier, Madden25, Madden26, Morrison, PVZGW2, PVZGW3.<br/>
	/// </remarks>
	public interface IBoolProvider_EntityCompare :
		IBoolProvider
	{
		/// <remarks>
		/// FirstEntityProvider: 'EntityProvider' in Beyond, Contact, DAI, FC25, FC26, Glacier, Madden25, Madden26, Morrison, PVZGW2, PVZGW3.<br/>
		/// Flags: none in Beyond, Contact, DAI, FC25, FC26, Glacier, Madden25, Madden26, Morrison, PVZGW2, PVZGW3.<br/>
		/// </remarks>
		IEntityProvider? FirstEntityProvider
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SecondEntityProvider: 'EntityProvider' in Beyond, Contact, DAI, FC25, FC26, Glacier, Madden25, Madden26, Morrison, PVZGW2, PVZGW3.<br/>
		/// Flags: none in Beyond, Contact, DAI, FC25, FC26, Glacier, Madden25, Madden26, Morrison, PVZGW2, PVZGW3.<br/>
		/// </remarks>
		IEntityProvider? SecondEntityProvider
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ComparisonType: 'EntityCompareEnum' in Beyond, Contact, DAI, FC25, FC26, Glacier, Madden25, Madden26, Morrison, PVZGW2, PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Contact, DAI, FC25, Madden25, Morrison, PVZGW2, PVZGW3, Blittable in FC26, Glacier, Madden26.<br/>
		/// Default: 0 in Beyond, Contact, DAI, FC25, FC26, Glacier, Madden25, Madden26, Morrison, PVZGW2, PVZGW3.<br/>
		/// </remarks>
		EntityCompareEnum ComparisonType
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
