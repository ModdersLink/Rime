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
	/// SquadComponentData, declared in Contact.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Contact.<br/>
	/// </remarks>
	public interface ISquadComponentData :
		IGameComponentData
	{
		/// <remarks>
		/// AngleFromPlayer: 'Float32' in Contact.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact.<br/>
		/// Default: 0.0 in Contact.<br/>
		/// </remarks>
		float AngleFromPlayer
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// NonSquadmateAngleFromPlayer: 'Float32' in Contact.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact.<br/>
		/// Default: 180.0 in Contact.<br/>
		/// </remarks>
		float NonSquadmateAngleFromPlayer
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MinAngleFromPlayer: 'Float32' in Contact.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact.<br/>
		/// Default: 60.0 in Contact.<br/>
		/// </remarks>
		float MinAngleFromPlayer
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MinAngleFromPlayerCos: 'Float32' in Contact.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact.<br/>
		/// Default: 0.0 in Contact.<br/>
		/// </remarks>
		float MinAngleFromPlayerCos
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// InvalidateAngle: 'Float32' in Contact.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact.<br/>
		/// Default: 30.0 in Contact.<br/>
		/// </remarks>
		float InvalidateAngle
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// InvalidateAngleCos: 'Float32' in Contact.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact.<br/>
		/// Default: 0.0 in Contact.<br/>
		/// </remarks>
		float InvalidateAngleCos
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// InvalidateDistance: 'Float32' in Contact.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact.<br/>
		/// Default: 0.1 in Contact.<br/>
		/// </remarks>
		float InvalidateDistance
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DistanceToPlayer: 'Float32' in Contact.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact.<br/>
		/// Default: 0.0 in Contact.<br/>
		/// </remarks>
		float DistanceToPlayer
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TeleportSettings: 'SquadTeleportPositionSelectionSettings' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// </remarks>
		ISquadTeleportPositionSelectionSettings? TeleportSettings
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EnableSquadmateOrders: 'BoolProvider' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// </remarks>
		IBoolProvider? EnableSquadmateOrders
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LeftSquadmateOrderTargetIntent: 'InputTreeIntent' in Contact.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact.<br/>
		/// Default: 70 in Contact.<br/>
		/// </remarks>
		InputTreeIntent LeftSquadmateOrderTargetIntent
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LeftSquadmateOrderRallyIntent: 'InputTreeIntent' in Contact.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact.<br/>
		/// Default: 72 in Contact.<br/>
		/// </remarks>
		InputTreeIntent LeftSquadmateOrderRallyIntent
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RightSquadmateOrderTargetIntent: 'InputTreeIntent' in Contact.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact.<br/>
		/// Default: 71 in Contact.<br/>
		/// </remarks>
		InputTreeIntent RightSquadmateOrderTargetIntent
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RightSquadmateOrderRallyIntent: 'InputTreeIntent' in Contact.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact.<br/>
		/// Default: 73 in Contact.<br/>
		/// </remarks>
		InputTreeIntent RightSquadmateOrderRallyIntent
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaximumDistanceFromPlayer: 'Float32' in Contact.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact.<br/>
		/// Default: 50.0 in Contact.<br/>
		/// </remarks>
		float MaximumDistanceFromPlayer
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaxDistanceAngleTolerance: 'Float32' in Contact.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact.<br/>
		/// Default: 5.0 in Contact.<br/>
		/// </remarks>
		float MaxDistanceAngleTolerance
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SquadmateInLOS: 'SquadmateInLOSData' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// </remarks>
		ISquadmateInLOSData? SquadmateInLOS
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AllowTargetEnemy: 'Boolean' in Contact.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact.<br/>
		/// Default: true in Contact.<br/>
		/// </remarks>
		bool AllowTargetEnemy
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AllowTargetSquadmate: 'Boolean' in Contact.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact.<br/>
		/// Default: true in Contact.<br/>
		/// </remarks>
		bool AllowTargetSquadmate
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AllowTargetPlayer: 'Boolean' in Contact.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact.<br/>
		/// Default: true in Contact.<br/>
		/// </remarks>
		bool AllowTargetPlayer
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AllowTargetLocation: 'Boolean' in Contact.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact.<br/>
		/// Default: true in Contact.<br/>
		/// </remarks>
		bool AllowTargetLocation
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
