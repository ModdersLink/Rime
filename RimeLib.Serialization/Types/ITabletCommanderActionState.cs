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
	/// TabletCommanderActionState, declared in PVZGW1, Tunguska, Warsaw.
	/// </summary>
	/// <remarks>
	/// Flags: Blittable | ValueType in PVZGW1, Tunguska, Warsaw.<br/>
	/// </remarks>
	public interface ITabletCommanderActionState
	{
		/// <summary>
		/// The type of TabletCommanderActionState.ActionType, which differs between games.
		/// </summary>
		/// <remarks>
		/// CommanderActionType: 'CommanderActionType' from PVZGW1.<br/>
		/// byte: 'UInt8' from Tunguska, Warsaw.<br/>
		/// </remarks>
		public union ActionTypeUnion(CommanderActionType, byte);

		/// <summary>
		/// The type of TabletCommanderActionState.ActionState, which differs between games.
		/// </summary>
		/// <remarks>
		/// CommanderActionState: 'CommanderActionState' from PVZGW1.<br/>
		/// byte: 'UInt8' from Tunguska, Warsaw.<br/>
		/// </remarks>
		public union ActionStateUnion(CommanderActionState, byte);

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
		/// ActionState: 'CommanderActionState' in PVZGW1, 'UInt8' in Tunguska, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW1, Tunguska, Warsaw.<br/>
		/// Default: 0 in PVZGW1, Tunguska, Warsaw.<br/>
		/// </remarks>
		ActionStateUnion ActionState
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
		/// StateDuration: 'Float32' in PVZGW1, Tunguska, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW1, Tunguska, Warsaw.<br/>
		/// Default: 0.0 in PVZGW1, Tunguska, Warsaw.<br/>
		/// </remarks>
		float StateDuration
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Radius: 'Float32' in PVZGW1, Tunguska, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW1, Tunguska, Warsaw.<br/>
		/// Default: 0.0 in PVZGW1, Tunguska, Warsaw.<br/>
		/// </remarks>
		float Radius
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

		/// <remarks>
		/// IsExcluded: 'Boolean' in PVZGW1, Tunguska, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW1, Tunguska, Warsaw.<br/>
		/// Default: false in PVZGW1, Tunguska, Warsaw.<br/>
		/// </remarks>
		bool IsExcluded
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
