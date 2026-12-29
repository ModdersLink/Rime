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
	/// TabletCommanderPlayerData, declared in PVZGW1, Tunguska, Warsaw.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in PVZGW1, Tunguska, Warsaw.<br/>
	/// </remarks>
	public interface ITabletCommanderPlayerData
	{
		/// <summary>
		/// The type of TabletCommanderPlayerData.SoldierKit, which differs between games.
		/// </summary>
		/// <remarks>
		/// UIHudIcon: 'UIHudIcon' from PVZGW1.<br/>
		/// byte: 'UInt8' from Tunguska, Warsaw.<br/>
		/// </remarks>
		public union SoldierKitUnion(UIHudIcon, byte);

		/// <remarks>
		/// Id: 'UInt32' in PVZGW1, Tunguska, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW1, Tunguska, Warsaw.<br/>
		/// Default: 0 in PVZGW1, Tunguska, Warsaw.<br/>
		/// </remarks>
		uint Id
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Name: 'CString' in PVZGW1, Tunguska, Warsaw.<br/>
		/// Flags: LayoutImmutable in PVZGW1, Tunguska, Warsaw.<br/>
		/// Default: "" in PVZGW1, Tunguska, Warsaw.<br/>
		/// </remarks>
		string Name
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TeamId: 'TeamId' in PVZGW1, Tunguska, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW1, Tunguska, Warsaw.<br/>
		/// Default: 0 in PVZGW1, Tunguska, Warsaw.<br/>
		/// </remarks>
		TeamId TeamId
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SquadId: 'SquadId' in PVZGW1, Tunguska, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW1, Tunguska, Warsaw.<br/>
		/// Default: 0 in PVZGW1, Tunguska, Warsaw.<br/>
		/// </remarks>
		SquadId SquadId
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SoldierKit: 'UIHudIcon' in PVZGW1, 'UInt8' in Tunguska, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW1, Tunguska, Warsaw.<br/>
		/// Default: 0 in PVZGW1, Tunguska, Warsaw.<br/>
		/// </remarks>
		SoldierKitUnion SoldierKit
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IsSquadLeader: 'Boolean' in PVZGW1, Tunguska, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW1, Tunguska, Warsaw.<br/>
		/// Default: false in PVZGW1, Tunguska, Warsaw.<br/>
		/// </remarks>
		bool IsSquadLeader
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IsAlive: 'Boolean' in PVZGW1, Tunguska, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW1, Tunguska, Warsaw.<br/>
		/// Default: false in PVZGW1, Tunguska, Warsaw.<br/>
		/// </remarks>
		bool IsAlive
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// VoiceSlot: 'UInt8' in Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Warsaw.<br/>
		/// Default: 0 in Warsaw.<br/>
		/// </remarks>
		byte VoiceSlot
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// XboxUserId: 'UInt64' in Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Warsaw.<br/>
		/// Default: 0 in Warsaw.<br/>
		/// </remarks>
		ulong XboxUserId
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
