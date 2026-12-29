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
	/// PlayerMESoldierMovementComponentData, declared in Contact.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Contact.<br/>
	/// </remarks>
	public interface IPlayerMESoldierMovementComponentData :
		IMESoldierMovementComponentData
	{
		/// <remarks>
		/// PlayerMESoldierMovementBinding: 'PlayerMESoldierMovementComponentBinding' in Contact.<br/>
		/// Flags: Blittable in Contact.<br/>
		/// Default: { LeftStickAngle: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, RelativeLeftStickAngle: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, MovementBlocked: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } } in Contact.<br/>
		/// </remarks>
		IPlayerMESoldierMovementComponentBinding PlayerMESoldierMovementBinding
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Action_MoveFB: 'InputTreeInput' in Contact.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact.<br/>
		/// Default: 23 in Contact.<br/>
		/// </remarks>
		InputTreeInput Action_MoveFB
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Action_MoveLR: 'InputTreeInput' in Contact.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact.<br/>
		/// Default: 22 in Contact.<br/>
		/// </remarks>
		InputTreeInput Action_MoveLR
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Action_MoveRotate: 'InputTreeInput' in Contact.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact.<br/>
		/// Default: 24 in Contact.<br/>
		/// </remarks>
		InputTreeInput Action_MoveRotate
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Action_Sprint: 'InputTreeInput' in Contact.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact.<br/>
		/// Default: 40 in Contact.<br/>
		/// </remarks>
		InputTreeInput Action_Sprint
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SideSwitchAction: 'InputTreeIntent' in Contact.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact.<br/>
		/// Default: 120 in Contact.<br/>
		/// </remarks>
		InputTreeIntent SideSwitchAction
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SideSwitchActionKeyboard: 'InputTreeInput' in Contact.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact.<br/>
		/// Default: 30 in Contact.<br/>
		/// </remarks>
		InputTreeInput SideSwitchActionKeyboard
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CoverMirrorDeflectedThreshold: 'Float32' in Contact.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact.<br/>
		/// Default: 0.3 in Contact.<br/>
		/// </remarks>
		float CoverMirrorDeflectedThreshold
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaxSlopeAngle: 'Float32' in Contact.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact.<br/>
		/// Default: 45.0 in Contact.<br/>
		/// </remarks>
		float MaxSlopeAngle
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RadiusData: 'RadiusData' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// </remarks>
		IRadiusData? RadiusData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RepulsorIdentityFlags: 'UInt32' in Contact.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact.<br/>
		/// Default: 0 in Contact.<br/>
		/// </remarks>
		uint RepulsorIdentityFlags
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ObstacleIdleTolerance: 'Float32' in Contact.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact.<br/>
		/// Default: 0.2 in Contact.<br/>
		/// </remarks>
		float ObstacleIdleTolerance
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ObstacleData: 'ObstacleDat' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// </remarks>
		IObstacleDat? ObstacleData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MovementBlockedMinInputSpeed: 'Float32' in Contact.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact.<br/>
		/// Default: 2.5 in Contact.<br/>
		/// </remarks>
		float MovementBlockedMinInputSpeed
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MovementBlockedMovementThreshold: 'Float32' in Contact.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact.<br/>
		/// Default: 0.5 in Contact.<br/>
		/// </remarks>
		float MovementBlockedMovementThreshold
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CoverRelativeInputFactor: 'FloatProvider' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// </remarks>
		IFloatProvider? CoverRelativeInputFactor
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AutoObstacle: 'Boolean' in Contact.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact.<br/>
		/// Default: false in Contact.<br/>
		/// </remarks>
		bool AutoObstacle
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
