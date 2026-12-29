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
	/// AutomaticContextProviderEntityData, declared in Beyond, FC25, FC26, Glacier, Madden25, Madden26, Morrison, PVZGW3.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, FC25, FC26, Glacier, Madden25, Madden26, Morrison, PVZGW3.<br/>
	/// </remarks>
	public interface IAutomaticContextProviderEntityData :
		IContextProviderData
	{
		/// <remarks>
		/// Properties: 'AutomaticContextProviderEntity_Property[]' in Beyond, FC25, FC26, Glacier, Madden25, Madden26, Morrison, PVZGW3.<br/>
		/// Flags: none in Beyond, FC25, FC26, Glacier, Madden25, Madden26, Morrison, PVZGW3.<br/>
		/// </remarks>
		IList<IAutomaticContextProviderEntity_Property> Properties
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Links: 'AutomaticContextProviderEntity_Link[]' in Beyond, FC25, FC26, Glacier, Madden25, Madden26, Morrison, PVZGW3.<br/>
		/// Flags: none in Beyond, FC25, FC26, Glacier, Madden25, Madden26, Morrison, PVZGW3.<br/>
		/// </remarks>
		IList<IAutomaticContextProviderEntity_Link> Links
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RandomSeed: 'UInt32' in Beyond, Glacier, Madden25, Madden26, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Madden25, Morrison, Blittable in Glacier, Madden26.<br/>
		/// Default: 0 in Beyond, Glacier, Madden25, Madden26, Morrison.<br/>
		/// </remarks>
		uint RandomSeed
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Realm: 'Realm' in Beyond, FC25, FC26, Glacier, Madden25, Madden26, Morrison, PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, FC25, Madden25, Morrison, PVZGW3, Blittable in FC26, Glacier, Madden26.<br/>
		/// Default: 2 in Beyond, FC25, FC26, Glacier, Madden25, Madden26, Morrison, PVZGW3.<br/>
		/// </remarks>
		Realm Realm
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UpdateOnUse: 'Boolean' in Beyond, FC25, FC26, Glacier, Madden25, Madden26, Morrison, PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, FC25, Madden25, Morrison, PVZGW3, Blittable in FC26, Glacier, Madden26.<br/>
		/// Default: true in Beyond, FC25, FC26, Glacier, Madden25, Madden26, Morrison, PVZGW3.<br/>
		/// </remarks>
		bool UpdateOnUse
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UpdateOnInit: 'Boolean' in Beyond, FC25, FC26, Glacier, Madden25, Madden26, Morrison, PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, FC25, Madden25, Morrison, PVZGW3, Blittable in FC26, Glacier, Madden26.<br/>
		/// Default: false in Beyond, FC25, FC26, Glacier, Madden25, Madden26, Morrison, PVZGW3.<br/>
		/// </remarks>
		bool UpdateOnInit
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
