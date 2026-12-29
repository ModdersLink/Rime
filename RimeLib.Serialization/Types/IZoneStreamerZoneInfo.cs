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
	/// ZoneStreamerZoneInfo, declared in Beyond, Casablanca, Contact, DAI, Dingo, Dingo_1.0.32.5, Excalibur, Genesis, Glacier, Incom, Kingston, Morrison, PVZGW2, Pamplona, Roboto, Talladega, Tunguska, Walrus.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Beyond, Casablanca, Contact, DAI, Dingo, Dingo_1.0.32.5, Excalibur, Genesis, Glacier, Incom, Kingston, Morrison, PVZGW2, Pamplona, Roboto, Talladega, Tunguska, Walrus.<br/>
	/// </remarks>
	public interface IZoneStreamerZoneInfo
	{
		/// <remarks>
		/// Neighbours: 'Int16[]' in Beyond, Casablanca, Contact, DAI, Dingo_1.0.32.5, Excalibur, Genesis, Glacier, Incom, Kingston, Morrison, PVZGW2, Pamplona, Roboto, Talladega, Tunguska, Walrus.<br/>
		/// Flags: none in Beyond, Casablanca, Contact, DAI, Dingo_1.0.32.5, Excalibur, Genesis, Glacier, Incom, Kingston, Morrison, PVZGW2, Pamplona, Roboto, Talladega, Tunguska, Walrus.<br/>
		/// </remarks>
		IList<short> Neighbours
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HasBundle: 'Boolean' in Casablanca, Pamplona, Tunguska.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Pamplona, Tunguska.<br/>
		/// Default: true in Casablanca, Pamplona, Tunguska.<br/>
		/// </remarks>
		bool HasBundle
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x301b9018: 'Int16[]' in Dingo.<br/>
		/// Flags: none in Dingo.<br/>
		/// </remarks>
		IList<short> _field_0x301b9018
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x47719cbb: 'Int16[]' in Dingo.<br/>
		/// Flags: none in Dingo.<br/>
		/// </remarks>
		IList<short> _field_0x47719cbb
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// NeighbourSetEndIndices: 'Int16[]' in Dingo_1.0.32.5, Glacier.<br/>
		/// Flags: none in Dingo_1.0.32.5, Glacier.<br/>
		/// </remarks>
		IList<short> NeighbourSetEndIndices
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ShouldLoadProvider: 'DataProviderAsset' in Morrison.<br/>
		/// Flags: none in Morrison.<br/>
		/// </remarks>
		IDataProviderAsset? ShouldLoadProvider
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
