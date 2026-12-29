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
	/// SyncedFloatEntityData, declared in Beyond, Casablanca, Contact, DAI, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Genesis, Glacier, Havana, Incom, Jupiter, Kingston, MOHW, Madden25, Madden26, Morrison, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Venice, Walrus, Warsaw, Whiteshark.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, Casablanca, Contact, DAI, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Genesis, Glacier, Havana, Incom, Jupiter, Kingston, MOHW, Madden25, Madden26, Morrison, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
	/// </remarks>
	public interface ISyncedFloatEntityData :
		IEntityData
	{
		/// <remarks>
		/// Max: 'Float32' in Casablanca, Tunguska, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Tunguska, Whiteshark.<br/>
		/// Default: 0.0 in Casablanca, Tunguska, Whiteshark.<br/>
		/// </remarks>
		float Max
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Precision: 'SyncedFloatPrecision' in Casablanca, Tunguska, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Tunguska, Whiteshark.<br/>
		/// Default: 32 in Casablanca, Tunguska, Whiteshark.<br/>
		/// </remarks>
		SyncedFloatPrecision Precision
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// In: 'Float32' in DAI, Havana, Jupiter, MOHW, PVZGW1, Venice, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in DAI, Havana, Jupiter, MOHW, PVZGW1, Venice, Warsaw.<br/>
		/// Default: 0.0 in DAI, Havana, Jupiter, PVZGW1, Venice, Warsaw.<br/>
		/// </remarks>
		float In
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
