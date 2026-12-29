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
	/// TabletCommanderSquadRequest, declared in PVZGW1, Tunguska, Warsaw.
	/// </summary>
	/// <remarks>
	/// Flags: Blittable | ValueType in PVZGW1, Tunguska, Warsaw.<br/>
	/// </remarks>
	public interface ITabletCommanderSquadRequest
	{
		/// <summary>
		/// The type of TabletCommanderSquadRequest.ActionType, which differs between games.
		/// </summary>
		/// <remarks>
		/// CommanderActionType: 'CommanderActionType' from PVZGW1.<br/>
		/// byte: 'UInt8' from Tunguska, Warsaw.<br/>
		/// </remarks>
		public union ActionTypeUnion(CommanderActionType, byte);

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
		/// ActionType: 'CommanderActionType' in PVZGW1, 'UInt8' in Tunguska, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW1, Tunguska, Warsaw.<br/>
		/// Default: 0 in PVZGW1, Tunguska, Warsaw.<br/>
		/// </remarks>
		ActionTypeUnion ActionType
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ControlPointId: 'UInt32' in PVZGW1, Tunguska, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW1, Tunguska, Warsaw.<br/>
		/// Default: 0 in PVZGW1, Tunguska, Warsaw.<br/>
		/// </remarks>
		uint ControlPointId
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TargetX: 'UInt16' in PVZGW1, Tunguska, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW1, Tunguska, Warsaw.<br/>
		/// Default: 0 in PVZGW1, Tunguska, Warsaw.<br/>
		/// </remarks>
		ushort TargetX
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TargetY: 'UInt16' in PVZGW1, Tunguska, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW1, Tunguska, Warsaw.<br/>
		/// Default: 0 in PVZGW1, Tunguska, Warsaw.<br/>
		/// </remarks>
		ushort TargetY
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
