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
	/// CharacterStateControllerStateSlotList, declared in Casablanca, Incom, Kingston, Walrus.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Casablanca, Incom, Kingston, Walrus.<br/>
	/// </remarks>
	public interface ICharacterStateControllerStateSlotList
	{
		/// <summary>
		/// The type of CharacterStateControllerStateSlotList.GameStateTable, which differs between games.
		/// </summary>
		/// <remarks>
		/// INetworkedChannelRawData: 'NetworkedChannelRawData' from Casablanca, Incom, Walrus.<br/>
		/// ISimulationChannelRawData: 'SimulationChannelRawData' from Kingston.<br/>
		/// </remarks>
		public union GameStateTableUnion(INetworkedChannelRawData, ISimulationChannelRawData);

		/// <remarks>
		/// OwnerData: 'UInt64' in Casablanca, Incom, Kingston, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Incom, Kingston, Walrus.<br/>
		/// Default: 0 in Casablanca, Incom, Kingston, Walrus.<br/>
		/// </remarks>
		ulong OwnerData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IsReplication: 'Boolean' in Casablanca, Incom, Kingston, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Incom, Kingston, Walrus.<br/>
		/// Default: false in Casablanca, Incom, Kingston, Walrus.<br/>
		/// </remarks>
		bool IsReplication
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// GameStateTable: 'NetworkedChannelRawData' in Casablanca, Incom, Walrus, 'SimulationChannelRawData' in Kingston.<br/>
		/// Flags: none in Casablanca, Incom, Kingston, Walrus.<br/>
		/// </remarks>
		GameStateTableUnion GameStateTable
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
