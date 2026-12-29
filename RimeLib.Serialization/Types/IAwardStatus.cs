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
	/// AwardStatus, declared in Contact, DAI, Havana, Incom, PVZGW1, PVZGW2, PVZGW3, Tunguska, Venice, Walrus, Warsaw, Whiteshark.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Contact, DAI, Havana, Incom, PVZGW1, PVZGW2, PVZGW3, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
	/// </remarks>
	public interface IAwardStatus
	{
		/// <summary>
		/// The type of AwardStatus.CurrentValue, which differs between games.
		/// </summary>
		/// <remarks>
		/// uint: 'UInt32' from Contact, DAI, Havana, PVZGW1, PVZGW2, PVZGW3, Tunguska, Venice, Warsaw.<br/>
		/// float: 'Float32' from Walrus, Whiteshark.<br/>
		/// </remarks>
		public union CurrentValueUnion(uint, float);

		/// <summary>
		/// The type of AwardStatus.OriginalValue, which differs between games.
		/// </summary>
		/// <remarks>
		/// uint: 'UInt32' from Contact, DAI, Havana, PVZGW1, PVZGW2, PVZGW3, Tunguska, Venice, Warsaw.<br/>
		/// float: 'Float32' from Walrus, Whiteshark.<br/>
		/// </remarks>
		public union OriginalValueUnion(uint, float);

		/// <remarks>
		/// Code: 'CString' in Contact, DAI, Havana, PVZGW1, PVZGW2, PVZGW3, Tunguska, Venice, Warsaw.<br/>
		/// Flags: LayoutImmutable in Contact, DAI, Havana, PVZGW1, PVZGW2, PVZGW3, Tunguska, Venice, Warsaw.<br/>
		/// Default: "" in Contact, DAI, Havana, PVZGW1, PVZGW2, PVZGW3, Tunguska, Venice, Warsaw.<br/>
		/// </remarks>
		string Code
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CurrentValue: 'UInt32' in Contact, DAI, Havana, PVZGW1, PVZGW2, PVZGW3, Tunguska, Venice, Warsaw, 'Float32' in Walrus, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact, DAI, Havana, PVZGW1, PVZGW2, PVZGW3, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// Default: 0 in Contact, DAI, Havana, PVZGW1, PVZGW2, PVZGW3, Tunguska, Venice, Warsaw, 0.0 in Walrus, Whiteshark.<br/>
		/// </remarks>
		CurrentValueUnion CurrentValue
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OriginalValue: 'UInt32' in Contact, DAI, Havana, PVZGW1, PVZGW2, PVZGW3, Tunguska, Venice, Warsaw, 'Float32' in Walrus, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact, DAI, Havana, PVZGW1, PVZGW2, PVZGW3, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// Default: 0 in Contact, DAI, Havana, PVZGW1, PVZGW2, PVZGW3, Tunguska, Venice, Warsaw, 0.0 in Walrus, Whiteshark.<br/>
		/// </remarks>
		OriginalValueUnion OriginalValue
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Counters: 'CounterStatus[]' in Contact, DAI, Havana, Incom, PVZGW1, PVZGW2, PVZGW3, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: none in Contact, DAI, Havana, Incom, PVZGW1, PVZGW2, PVZGW3, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		IList<ICounterStatus> Counters
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IsCounting: 'Boolean' in Contact, DAI, Havana, PVZGW1, PVZGW2, PVZGW3, Tunguska, Venice, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact, DAI, Havana, PVZGW1, PVZGW2, PVZGW3, Tunguska, Venice, Warsaw.<br/>
		/// Default: false in Contact, DAI, Havana, PVZGW1, PVZGW2, PVZGW3, Tunguska, Venice, Warsaw.<br/>
		/// </remarks>
		bool IsCounting
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AwardGroup: 'AwardGroup' in Incom.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom.<br/>
		/// Default: 0 in Incom.<br/>
		/// </remarks>
		AwardGroup AwardGroup
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CodeHash: 'UInt32' in Incom, Walrus, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom, Walrus, Whiteshark.<br/>
		/// Default: 0 in Incom, Walrus, Whiteshark.<br/>
		/// </remarks>
		uint CodeHash
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MetaDataIdentifier: 'UInt32' in Incom.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom.<br/>
		/// Default: 0 in Incom.<br/>
		/// </remarks>
		uint MetaDataIdentifier
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CountOriginal: 'UInt32' in Incom.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom.<br/>
		/// Default: 0 in Incom.<br/>
		/// </remarks>
		uint CountOriginal
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Count: 'UInt32' in Incom.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom.<br/>
		/// Default: 0 in Incom.<br/>
		/// </remarks>
		uint Count
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Finished: 'Boolean' in Incom, Walrus, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom, Walrus, Whiteshark.<br/>
		/// Default: false in Incom, Walrus, Whiteshark.<br/>
		/// </remarks>
		bool Finished
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TimeActivatedInSeconds: 'UInt64' in PVZGW2, PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW2, PVZGW3.<br/>
		/// Default: 0 in PVZGW2, PVZGW3.<br/>
		/// </remarks>
		ulong TimeActivatedInSeconds
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IsActivatable: 'Boolean' in PVZGW2, PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW2, PVZGW3.<br/>
		/// Default: false in PVZGW2, PVZGW3.<br/>
		/// </remarks>
		bool IsActivatable
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
