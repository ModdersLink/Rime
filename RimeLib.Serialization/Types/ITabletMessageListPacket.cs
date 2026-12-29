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
	/// TabletMessageListPacket, declared in Havana.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Havana.<br/>
	/// </remarks>
	public interface ITabletMessageListPacket
	{
		/// <remarks>
		/// PacketBase: 'TabletPacketBase' in Havana.<br/>
		/// Flags: Blittable in Havana.<br/>
		/// Default: { PacketType: 0, ServerTime: 0.0, PacketFrequency: 0 } in Havana.<br/>
		/// </remarks>
		ITabletPacketBase PacketBase
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MessageTypeList: 'TabletMessageType[]' in Havana.<br/>
		/// Flags: none in Havana.<br/>
		/// </remarks>
		IList<TabletMessageType> MessageTypeList
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
