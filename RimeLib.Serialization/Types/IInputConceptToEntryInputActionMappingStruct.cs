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
	/// InputConceptToEntryInputActionMappingStruct, declared in Beyond, Contact, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Incom, Kingston, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega, Walrus.
	/// </summary>
	/// <remarks>
	/// Flags: Blittable | ValueType in Beyond, Contact, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Incom, Kingston, Madden25, Madden26, Morrison, Talladega, Walrus, Blittable | Homogeneous | ValueType in PVZGW3, Roboto.<br/>
	/// </remarks>
	public interface IInputConceptToEntryInputActionMappingStruct
	{
		/// <summary>
		/// The type of InputConceptToEntryInputActionMappingStruct.ConceptIdentifier, which differs between games.
		/// </summary>
		/// <remarks>
		/// InputConceptIdentifier: 'InputConceptIdentifier' from Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega.<br/>
		/// int: 'Int32' from Contact, Incom, Walrus.<br/>
		/// </remarks>
		public union ConceptIdentifierUnion(InputConceptIdentifier, int);

		/// <summary>
		/// The type of InputConceptToEntryInputActionMappingStruct.ActionIdentifier, which differs between games.
		/// </summary>
		/// <remarks>
		/// EntryInputAction: 'EntryInputAction' from Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega.<br/>
		/// int: 'Int32' from Contact, Incom, Walrus.<br/>
		/// </remarks>
		public union ActionIdentifierUnion(EntryInputAction, int);

		/// <remarks>
		/// ConceptIdentifier: 'InputConceptIdentifier' in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega, 'Int32' in Contact, Incom, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Contact, Excalibur, FC25, Incom, Kingston, Madden25, Morrison, PVZGW3, Roboto, Talladega, Walrus, Blittable in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: 2009811455 in Beyond, Contact, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Incom, Kingston, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega, Walrus.<br/>
		/// </remarks>
		ConceptIdentifierUnion ConceptIdentifier
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ActionIdentifier: 'EntryInputAction' in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega, 'Int32' in Contact, Incom, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Contact, Excalibur, FC25, Incom, Kingston, Madden25, Morrison, PVZGW3, Roboto, Talladega, Walrus, Blittable in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: 899534898 in Beyond, Contact, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Incom, Kingston, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega, Walrus.<br/>
		/// </remarks>
		ActionIdentifierUnion ActionIdentifier
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
