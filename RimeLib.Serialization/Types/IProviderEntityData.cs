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
	/// ProviderEntityData, declared in Beyond, Contact, DAI, FC25, FC26, Glacier, Madden25, Madden26, Morrison, PVZGW2, PVZGW3.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, Contact, DAI, FC25, FC26, Glacier, Madden25, Madden26, Morrison, PVZGW2, PVZGW3.<br/>
	/// </remarks>
	public interface IProviderEntityData :
		IEntityData
	{
		/// <remarks>
		/// UpdatePass: 'UpdatePass' in Beyond, Contact, FC25, FC26, Glacier, Madden25, Madden26, Morrison, PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Contact, FC25, Madden25, Morrison, PVZGW3, Blittable in FC26, Glacier, Madden26.<br/>
		/// </remarks>
		UpdatePass UpdatePass
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Realm: 'Realm' in Beyond, Contact, DAI, FC25, FC26, Glacier, Madden25, Madden26, Morrison, PVZGW2, PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Contact, DAI, FC25, Madden25, Morrison, PVZGW2, PVZGW3, Blittable in FC26, Glacier, Madden26.<br/>
		/// Default: 2 in DAI, PVZGW2.<br/>
		/// </remarks>
		Realm Realm
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UpdateMode: 'ProviderEntityUpdateMode' in Beyond, Contact, DAI, FC25, FC26, Glacier, Madden25, Madden26, Morrison, PVZGW2, PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Contact, DAI, FC25, Madden25, Morrison, PVZGW2, PVZGW3, Blittable in FC26, Glacier, Madden26.<br/>
		/// Default: 0 in DAI, PVZGW2.<br/>
		/// </remarks>
		ProviderEntityUpdateMode UpdateMode
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Interval: 'UInt32' in Beyond, FC25, FC26, Glacier, Madden25, Madden26, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, FC25, Madden25, Morrison, Blittable in FC26, Glacier, Madden26.<br/>
		/// </remarks>
		uint Interval
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// InitializeValueOnEntityCreation: 'Boolean' in Beyond, Contact, FC25, FC26, Glacier, Madden25, Madden26, Morrison, PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Contact, FC25, Madden25, Morrison, PVZGW3, Blittable in FC26, Glacier, Madden26.<br/>
		/// </remarks>
		bool InitializeValueOnEntityCreation
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
