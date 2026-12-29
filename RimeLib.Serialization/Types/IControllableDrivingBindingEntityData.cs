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
	/// ControllableDrivingBindingEntityData, declared in Roboto.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Roboto.<br/>
	/// </remarks>
	public interface IControllableDrivingBindingEntityData :
		IEntityData
	{
		/// <remarks>
		/// Binding: 'AnimatedDriverGameStateBinding' in Roboto.<br/>
		/// Flags: Blittable | Homogeneous in Roboto.<br/>
		/// Default: { IsReversing: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, SeatbeltBottomLeftQuat: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, IsRelaxed: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, DriveHandedness: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, SteeringWheelQuat: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, SeatbeltBottomLeftTrans: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, CharacterSwaySideways: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, SeatbeltTopQuat: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, SteeringWheelPos: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, SeatbeltBottomRightQuat: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, SeatbeltTopTrans: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, CharacterSwayForward: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, Position_LeanBack: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, SteeringDirection: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, SteeringWheelSize: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, SeatbeltBottomRightTrans: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, IsChangingGear: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, ShiftType: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } } in Roboto.<br/>
		/// </remarks>
		IAnimatedDriverGameStateBinding Binding
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Controllable: 'ControllableWrt' in Roboto.<br/>
		/// Flags: none in Roboto.<br/>
		/// </remarks>
		IControllableWrt? Controllable
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SteeringWheelOrigin: 'LinearTransform' in Roboto.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Roboto.<br/>
		/// Default: { right: { x: 1.0, y: 0.0, z: 0.0 }, up: { x: 0.0, y: 1.0, z: 0.0 }, forward: { x: 0.0, y: 0.0, z: 1.0 }, trans: { x: 0.0, y: 0.0, z: 0.0 } } in Roboto.<br/>
		/// </remarks>
		ILinearTransform SteeringWheelOrigin
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
