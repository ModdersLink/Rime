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
	/// EventQueueEntityData, declared in Casablanca, Contact, DAI, Genesis, Glacier, Havana, Jupiter, Kingston, Morrison, PVZGW1, PVZGW2, Talladega, Tunguska, Venice, Warsaw, Whiteshark.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Casablanca, Contact, DAI, Genesis, Glacier, Havana, Jupiter, Kingston, Morrison, PVZGW1, PVZGW2, Talladega, Tunguska, Venice, Warsaw, Whiteshark.<br/>
	/// </remarks>
	public interface IEventQueueEntityData :
		IEntityData
	{
		/// <remarks>
		/// Realm: 'Realm' in Casablanca, Contact, DAI, Genesis, Glacier, Havana, Jupiter, Kingston, Morrison, PVZGW1, PVZGW2, Talladega, Tunguska, Venice, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Contact, DAI, Genesis, Havana, Jupiter, Kingston, Morrison, PVZGW1, PVZGW2, Talladega, Tunguska, Warsaw, Whiteshark, Blittable in Glacier, none in Venice.<br/>
		/// Default: 1 in Casablanca, Contact, DAI, Genesis, Glacier, Havana, Jupiter, Kingston, Morrison, PVZGW1, PVZGW2, Tunguska, Venice, Warsaw, Whiteshark.<br/>
		/// </remarks>
		Realm Realm
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EventQueue: 'CString[]' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// </remarks>
		IList<string> EventQueue
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EventQueueHashes: 'UInt32[]' in Contact, Morrison.<br/>
		/// Flags: none in Contact, Morrison.<br/>
		/// </remarks>
		IList<uint> EventQueueHashes
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DelayBetweenSuccessiveEvents: 'Float32' in Contact, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact, Morrison.<br/>
		/// Default: 0.0 in Contact, Morrison.<br/>
		/// </remarks>
		float DelayBetweenSuccessiveEvents
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DistinctQueuesPerInstigator: 'Boolean' in Contact, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact, Morrison.<br/>
		/// Default: true in Contact, Morrison.<br/>
		/// </remarks>
		bool DistinctQueuesPerInstigator
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UpdatePassPropertyName: 'CString' in Talladega.<br/>
		/// Flags: LayoutImmutable in Talladega.<br/>
		/// </remarks>
		string UpdatePassPropertyName
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ArgumentHashes: 'UInt32[]' in Talladega.<br/>
		/// Flags: none in Talladega.<br/>
		/// </remarks>
		IList<uint> ArgumentHashes
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Arguments: 'EventQueueArgument[]' in Talladega.<br/>
		/// Flags: none in Talladega.<br/>
		/// </remarks>
		IList<IEventQueueArgument> Arguments
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UpdatePassHash: 'UInt32' in Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Talladega.<br/>
		/// </remarks>
		uint UpdatePassHash
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HasUpdatePassProperty: 'Boolean' in Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Talladega.<br/>
		/// </remarks>
		bool HasUpdatePassProperty
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
