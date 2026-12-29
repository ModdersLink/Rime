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
	/// UIAnalogInputMapData, declared in Beyond, Casablanca, Contact, DAI, Excalibur, FC25, FC26, Genesis, Incom, Kingston, Morrison, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus, Whiteshark.
	/// </summary>
	/// <remarks>
	/// Flags: Blittable | ValueType in Beyond, Casablanca, Contact, DAI, Excalibur, FC25, FC26, Genesis, Incom, Kingston, Morrison, PVZGW2, Pamplona, Talladega, Tunguska, Walrus, Whiteshark, Blittable | Homogeneous | ValueType in PVZGW3, Roboto.<br/>
	/// </remarks>
	public interface IUIAnalogInputMapData
	{
		/// <summary>
		/// The type of UIAnalogInputMapData.XAxisConceptIdentifier, which differs between games.
		/// </summary>
		/// <remarks>
		/// InputConceptIdentifier: 'InputConceptIdentifier' from Beyond, Excalibur, FC25, FC26, Kingston, Morrison, PVZGW3, Roboto, Talladega.<br/>
		/// InputConceptIdentifiers: 'InputConceptIdentifiers' from Casablanca, DAI, Genesis, PVZGW2, Pamplona, Tunguska, Whiteshark.<br/>
		/// int: 'Int32' from Contact, Incom, Walrus.<br/>
		/// </remarks>
		public union XAxisConceptIdentifierUnion(InputConceptIdentifier, InputConceptIdentifiers, int);

		/// <summary>
		/// The type of UIAnalogInputMapData.YAxisConceptIdentifier, which differs between games.
		/// </summary>
		/// <remarks>
		/// InputConceptIdentifier: 'InputConceptIdentifier' from Beyond, Excalibur, FC25, FC26, Kingston, Morrison, PVZGW3, Roboto, Talladega.<br/>
		/// InputConceptIdentifiers: 'InputConceptIdentifiers' from Casablanca, DAI, Genesis, PVZGW2, Pamplona, Tunguska, Whiteshark.<br/>
		/// int: 'Int32' from Contact, Incom, Walrus.<br/>
		/// </remarks>
		public union YAxisConceptIdentifierUnion(InputConceptIdentifier, InputConceptIdentifiers, int);

		/// <remarks>
		/// OverrideDeadZone: 'Float32' in Beyond, Casablanca, Contact, DAI, Excalibur, FC25, FC26, Genesis, Incom, Kingston, Morrison, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Casablanca, Contact, DAI, Excalibur, FC25, Genesis, Incom, Kingston, Morrison, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus, Whiteshark, Blittable in FC26.<br/>
		/// Default: -1.0 in Beyond, Casablanca, Contact, DAI, Excalibur, FC25, FC26, Genesis, Incom, Kingston, Morrison, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus, Whiteshark.<br/>
		/// </remarks>
		float OverrideDeadZone
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AnalogInput: 'UIAnalogInput' in Beyond, Casablanca, Contact, DAI, Excalibur, FC25, FC26, Genesis, Incom, Kingston, Morrison, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Casablanca, Contact, DAI, Excalibur, FC25, Genesis, Incom, Kingston, Morrison, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus, Whiteshark, Blittable in FC26.<br/>
		/// Default: 1 in Beyond, Casablanca, Contact, Excalibur, FC25, FC26, Genesis, Incom, Kingston, Morrison, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus, Whiteshark, 5 in DAI.<br/>
		/// </remarks>
		UIAnalogInput AnalogInput
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// XAxisConceptIdentifier: 'InputConceptIdentifier' in Beyond, Excalibur, FC25, FC26, Kingston, Morrison, PVZGW3, Roboto, Talladega, 'InputConceptIdentifiers' in Casablanca, DAI, Genesis, PVZGW2, Pamplona, Tunguska, Whiteshark, 'Int32' in Contact, Incom, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Casablanca, Contact, DAI, Excalibur, FC25, Genesis, Incom, Kingston, Morrison, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus, Whiteshark, Blittable in FC26.<br/>
		/// Default: 2009811455 in Beyond, Contact, Excalibur, FC25, FC26, Incom, Kingston, Morrison, PVZGW3, Roboto, Talladega, Walrus, 347 in Casablanca, 238 in DAI, 222 in Genesis, Whiteshark, 223 in PVZGW2, 241 in Pamplona, 278 in Tunguska.<br/>
		/// </remarks>
		XAxisConceptIdentifierUnion XAxisConceptIdentifier
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// YAxisConceptIdentifier: 'InputConceptIdentifier' in Beyond, Excalibur, FC25, FC26, Kingston, Morrison, PVZGW3, Roboto, Talladega, 'InputConceptIdentifiers' in Casablanca, DAI, Genesis, PVZGW2, Pamplona, Tunguska, Whiteshark, 'Int32' in Contact, Incom, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Casablanca, Contact, DAI, Excalibur, FC25, Genesis, Incom, Kingston, Morrison, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus, Whiteshark, Blittable in FC26.<br/>
		/// Default: 2009811455 in Beyond, Contact, Excalibur, FC25, FC26, Incom, Kingston, Morrison, PVZGW3, Roboto, Talladega, Walrus, 347 in Casablanca, 238 in DAI, 222 in Genesis, Whiteshark, 223 in PVZGW2, 241 in Pamplona, 278 in Tunguska.<br/>
		/// </remarks>
		YAxisConceptIdentifierUnion YAxisConceptIdentifier
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
