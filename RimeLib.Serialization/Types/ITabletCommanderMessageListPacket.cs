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
	/// TabletCommanderMessageListPacket, declared in PVZGW1, Tunguska, Warsaw.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in PVZGW1, Tunguska, Warsaw.<br/>
	/// </remarks>
	public interface ITabletCommanderMessageListPacket
	{
		/// <remarks>
		/// PacketBase: 'TabletCommanderPacketBase' in PVZGW1, Tunguska, Warsaw.<br/>
		/// Flags: Blittable in PVZGW1, Tunguska, Warsaw.<br/>
		/// Default: { PacketType: 0, ServerTime: 0.0, PacketFrequency: 0 } in PVZGW1, Tunguska, Warsaw.<br/>
		/// </remarks>
		ITabletCommanderPacketBase PacketBase
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MessageTypeList: 'TabletCommanderMessageType[]' in PVZGW1, Tunguska, Warsaw.<br/>
		/// Flags: none in PVZGW1, Tunguska, Warsaw.<br/>
		/// </remarks>
		IList<TabletCommanderMessageType> MessageTypeList
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
