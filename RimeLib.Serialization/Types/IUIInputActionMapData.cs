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
	/// UIInputActionMapData, declared in Beyond, Casablanca, Contact, DAI, Excalibur, FC25, FC26, Genesis, Incom, Kingston, Morrison, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus, Whiteshark.
	/// </summary>
	/// <remarks>
	/// Flags: Blittable | ValueType in Beyond, Casablanca, Contact, DAI, Excalibur, FC25, FC26, Genesis, Incom, Kingston, Morrison, PVZGW2, Pamplona, Talladega, Tunguska, Walrus, Whiteshark, Blittable | Homogeneous | ValueType in PVZGW3, Roboto.<br/>
	/// </remarks>
	public interface IUIInputActionMapData
	{
		/// <summary>
		/// The type of UIInputActionMapData.ConceptIdentifier, which differs between games.
		/// </summary>
		/// <remarks>
		/// InputConceptIdentifier: 'InputConceptIdentifier' from Beyond, Excalibur, FC25, FC26, Kingston, Morrison, PVZGW3, Roboto, Talladega.<br/>
		/// InputConceptIdentifiers: 'InputConceptIdentifiers' from Casablanca, DAI, Genesis, PVZGW2, Pamplona, Tunguska, Whiteshark.<br/>
		/// int: 'Int32' from Contact, Incom, Walrus.<br/>
		/// </remarks>
		public union ConceptIdentifierUnion(InputConceptIdentifier, InputConceptIdentifiers, int);

		/// <remarks>
		/// OverrideRepeatSpeedSec: 'Float32' in Beyond, Casablanca, Contact, DAI, Excalibur, FC25, FC26, Genesis, Incom, Kingston, Morrison, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Casablanca, Contact, DAI, Excalibur, FC25, Genesis, Incom, Kingston, Morrison, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus, Whiteshark, Blittable in FC26.<br/>
		/// Default: -1.0 in Beyond, Casablanca, Contact, DAI, Excalibur, FC25, FC26, Genesis, Incom, Kingston, Morrison, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus, Whiteshark.<br/>
		/// </remarks>
		float OverrideRepeatSpeedSec
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OverrideRepeatDelaySec: 'Float32' in Beyond, Casablanca, Contact, DAI, Excalibur, FC25, FC26, Genesis, Incom, Kingston, Morrison, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Casablanca, Contact, DAI, Excalibur, FC25, Genesis, Incom, Kingston, Morrison, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus, Whiteshark, Blittable in FC26.<br/>
		/// Default: -1.0 in Beyond, Casablanca, Contact, DAI, Excalibur, FC25, FC26, Genesis, Incom, Kingston, Morrison, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus, Whiteshark.<br/>
		/// </remarks>
		float OverrideRepeatDelaySec
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// InputAction: 'UIInputAction' in Beyond, Casablanca, Contact, DAI, Excalibur, FC25, FC26, Genesis, Incom, Kingston, Morrison, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Casablanca, Contact, DAI, Excalibur, FC25, Genesis, Incom, Kingston, Morrison, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus, Whiteshark, Blittable in FC26.<br/>
		/// Default: 102 in Beyond, Excalibur, FC25, FC26, Kingston, 119 in Casablanca, 81 in Contact, Genesis, PVZGW3, Roboto, Walrus, Whiteshark, 90 in DAI, 96 in Incom, 111 in Morrison, 80 in PVZGW2, 83 in Pamplona, 106 in Talladega, 112 in Tunguska.<br/>
		/// </remarks>
		UIInputAction InputAction
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ConceptIdentifier: 'InputConceptIdentifier' in Beyond, Excalibur, FC25, FC26, Kingston, Morrison, PVZGW3, Roboto, Talladega, 'InputConceptIdentifiers' in Casablanca, DAI, Genesis, PVZGW2, Pamplona, Tunguska, Whiteshark, 'Int32' in Contact, Incom, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Casablanca, Contact, DAI, Excalibur, FC25, Genesis, Incom, Kingston, Morrison, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus, Whiteshark, Blittable in FC26.<br/>
		/// Default: 2009811455 in Beyond, Contact, Excalibur, FC25, FC26, Incom, Kingston, Morrison, PVZGW3, Roboto, Talladega, Walrus, 347 in Casablanca, 238 in DAI, 222 in Genesis, Whiteshark, 223 in PVZGW2, 241 in Pamplona, 278 in Tunguska.<br/>
		/// </remarks>
		ConceptIdentifierUnion ConceptIdentifier
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AllowRepeat: 'Boolean' in Beyond, Casablanca, Contact, DAI, Excalibur, FC25, FC26, Genesis, Incom, Kingston, Morrison, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Casablanca, Contact, DAI, Excalibur, FC25, Genesis, Incom, Kingston, Morrison, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus, Whiteshark, Blittable in FC26.<br/>
		/// Default: false in Beyond, Casablanca, Contact, DAI, Excalibur, FC25, FC26, Genesis, Incom, Kingston, Morrison, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus, Whiteshark.<br/>
		/// </remarks>
		bool AllowRepeat
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
