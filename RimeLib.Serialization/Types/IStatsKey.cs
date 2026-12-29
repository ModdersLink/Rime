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
	/// StatsKey, declared in Contact.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Contact.<br/>
	/// </remarks>
	public interface IStatsKey
	{
		/// <remarks>
		/// PlayerId: 'NetworkOnlineId' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// Default: { NativeId: 0, Name: "" } in Contact.<br/>
		/// </remarks>
		INetworkOnlineId PlayerId
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ClubId: 'NetworkOnlineId' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// Default: { NativeId: 0, Name: "" } in Contact.<br/>
		/// </remarks>
		INetworkOnlineId ClubId
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RecordType: 'StatsRecordType' in Contact.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact.<br/>
		/// Default: 0 in Contact.<br/>
		/// </remarks>
		StatsRecordType RecordType
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// GameType: 'PersistenceGameType' in Contact.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact.<br/>
		/// Default: 0 in Contact.<br/>
		/// </remarks>
		PersistenceGameType GameType
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
