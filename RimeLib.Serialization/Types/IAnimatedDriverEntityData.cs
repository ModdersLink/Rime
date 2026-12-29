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
	/// AnimatedDriverEntityData, declared in Beyond, Casablanca, Contact, DAI, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Genesis, Havana, Incom, Jupiter, Madden25, Madden26, Morrison, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Venice, Walrus, Warsaw, Whiteshark.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, Casablanca, Contact, DAI, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Genesis, Havana, Incom, Jupiter, Madden25, Madden26, Morrison, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
	/// </remarks>
	public interface IAnimatedDriverEntityData :
		IEntityData,
		IGameEntityData
	{
		/// <remarks>
		/// InputTransform: 'LinearTransform' in Beyond, Casablanca, Contact, DAI, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Genesis, Havana, Incom, Jupiter, Madden25, Madden26, Morrison, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Beyond, Casablanca, Contact, DAI, Excalibur, FC25, Genesis, Havana, Incom, Jupiter, Madden25, Morrison, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Venice, Walrus, Warsaw, Whiteshark, Blittable in Dingo, Dingo_1.0.32.5, FC26, Madden26.<br/>
		/// Default: { right: { x: 1.0, y: 0.0, z: 0.0 }, up: { x: 0.0, y: 1.0, z: 0.0 }, forward: { x: 0.0, y: 0.0, z: 1.0 }, trans: { x: 0.0, y: 0.0, z: 0.0 } } in Beyond, Casablanca, Contact, DAI, Excalibur, FC25, FC26, Genesis, Havana, Incom, Jupiter, Madden25, Madden26, Morrison, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Venice, Walrus, Warsaw, Whiteshark, { Right: { x: 1.0, y: 0.0, z: 0.0 }, Up: { x: 0.0, y: 1.0, z: 0.0 }, Forward: { x: 0.0, y: 0.0, z: 1.0 }, Trans: { x: 0.0, y: 0.0, z: 0.0 } } in Dingo, { Right: { X: 1.0, Y: 0.0, Z: 0.0 }, Up: { X: 0.0, Y: 1.0, Z: 0.0 }, Forward: { X: 0.0, Y: 0.0, Z: 1.0 }, Trans: { X: 0.0, Y: 0.0, Z: 0.0 } } in Dingo_1.0.32.5.<br/>
		/// </remarks>
		ILinearTransform InputTransform
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Pitch: 'NormalizeSettings' in Beyond, Casablanca, Contact, DAI, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Genesis, Havana, Incom, Jupiter, Madden25, Madden26, Morrison, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable in Beyond, Contact, DAI, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Genesis, Havana, Jupiter, Madden25, Madden26, Morrison, PVZGW1, PVZGW2, Pamplona, Talladega, Tunguska, Warsaw, Whiteshark, Blittable | Homogeneous in Casablanca, Incom, PVZGW3, Roboto, Walrus, none in Venice.<br/>
		/// Default: { Velocity: 0.0, Upper: 1.0, Maximum: 180.0, Minimum: -180.0, Lower: 0.0, Normalize: false } in Beyond, Excalibur, FC25, Madden25, Madden26, Talladega, { Minimum: -180.0, Maximum: 180.0, Lower: 0.0, Upper: 1.0, Velocity: 0.0, Normalize: false } in Casablanca, Contact, DAI, Genesis, Havana, Incom, Jupiter, PVZGW1, PVZGW2, Pamplona, Tunguska, Walrus, Warsaw, Whiteshark, { Maximum: 180.0, Minimum: -180.0, Lower: 0.0, Upper: 1.0, Velocity: 0.0, Normalize: false } in Dingo, { Maximum: 180.0, Lower: 0.0, Upper: 1.0, Minimum: -180.0, Velocity: 0.0, Normalize: false } in Dingo_1.0.32.5, { Velocity: 0.0, Upper: 0.0, Maximum: 0.0, Minimum: 0.0, Lower: 0.0, Normalize: false } in FC26, { Maximum: 180.0, Velocity: 0.0, Upper: 1.0, Minimum: -180.0, Lower: 0.0, Normalize: false } in Morrison, { Minimum: -180.0, Lower: 0.0, Maximum: 180.0, Upper: 1.0, Velocity: 0.0, Normalize: false } in PVZGW3, { Lower: 0.0, Minimum: -180.0, Velocity: 0.0, Maximum: 180.0, Upper: 1.0, Normalize: false } in Roboto, { Maximum: 180.0, Minimum: -180.0, Velocity: 0.0, Lower: 0.0, Upper: 1.0, Normalize: false } in Venice.<br/>
		/// </remarks>
		INormalizeSettings Pitch
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Yaw: 'NormalizeSettings' in Beyond, Casablanca, Contact, DAI, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Genesis, Havana, Incom, Jupiter, Madden25, Madden26, Morrison, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable in Beyond, Contact, DAI, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Genesis, Havana, Jupiter, Madden25, Madden26, Morrison, PVZGW1, PVZGW2, Pamplona, Talladega, Tunguska, Warsaw, Whiteshark, Blittable | Homogeneous in Casablanca, Incom, PVZGW3, Roboto, Walrus, none in Venice.<br/>
		/// Default: { Velocity: 0.0, Upper: 1.0, Maximum: 180.0, Minimum: -180.0, Lower: 0.0, Normalize: false } in Beyond, Excalibur, FC25, Madden25, Madden26, Talladega, { Minimum: -180.0, Maximum: 180.0, Lower: 0.0, Upper: 1.0, Velocity: 0.0, Normalize: false } in Casablanca, Contact, DAI, Genesis, Havana, Incom, Jupiter, PVZGW1, PVZGW2, Pamplona, Tunguska, Walrus, Warsaw, Whiteshark, { Maximum: 180.0, Minimum: -180.0, Lower: 0.0, Upper: 1.0, Velocity: 0.0, Normalize: false } in Dingo, { Maximum: 180.0, Lower: 0.0, Upper: 1.0, Minimum: -180.0, Velocity: 0.0, Normalize: false } in Dingo_1.0.32.5, { Velocity: 0.0, Upper: 0.0, Maximum: 0.0, Minimum: 0.0, Lower: 0.0, Normalize: false } in FC26, { Maximum: 180.0, Velocity: 0.0, Upper: 1.0, Minimum: -180.0, Lower: 0.0, Normalize: false } in Morrison, { Minimum: -180.0, Lower: 0.0, Maximum: 180.0, Upper: 1.0, Velocity: 0.0, Normalize: false } in PVZGW3, { Lower: 0.0, Minimum: -180.0, Velocity: 0.0, Maximum: 180.0, Upper: 1.0, Normalize: false } in Roboto, { Maximum: 180.0, Minimum: -180.0, Velocity: 0.0, Lower: 0.0, Upper: 1.0, Normalize: false } in Venice.<br/>
		/// </remarks>
		INormalizeSettings Yaw
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Roll: 'NormalizeSettings' in Beyond, Casablanca, Contact, DAI, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Genesis, Havana, Incom, Jupiter, Madden25, Madden26, Morrison, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable in Beyond, Contact, DAI, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Genesis, Havana, Jupiter, Madden25, Madden26, Morrison, PVZGW1, PVZGW2, Pamplona, Talladega, Tunguska, Warsaw, Whiteshark, Blittable | Homogeneous in Casablanca, Incom, PVZGW3, Roboto, Walrus, none in Venice.<br/>
		/// Default: { Velocity: 0.0, Upper: 1.0, Maximum: 180.0, Minimum: -180.0, Lower: 0.0, Normalize: false } in Beyond, Excalibur, FC25, Madden25, Madden26, Talladega, { Minimum: -180.0, Maximum: 180.0, Lower: 0.0, Upper: 1.0, Velocity: 0.0, Normalize: false } in Casablanca, Contact, DAI, Genesis, Havana, Incom, Jupiter, PVZGW1, PVZGW2, Pamplona, Tunguska, Walrus, Warsaw, Whiteshark, { Maximum: 180.0, Minimum: -180.0, Lower: 0.0, Upper: 1.0, Velocity: 0.0, Normalize: false } in Dingo, { Maximum: 180.0, Lower: 0.0, Upper: 1.0, Minimum: -180.0, Velocity: 0.0, Normalize: false } in Dingo_1.0.32.5, { Velocity: 0.0, Upper: 0.0, Maximum: 0.0, Minimum: 0.0, Lower: 0.0, Normalize: false } in FC26, { Maximum: 180.0, Velocity: 0.0, Upper: 1.0, Minimum: -180.0, Lower: 0.0, Normalize: false } in Morrison, { Minimum: -180.0, Lower: 0.0, Maximum: 180.0, Upper: 1.0, Velocity: 0.0, Normalize: false } in PVZGW3, { Lower: 0.0, Minimum: -180.0, Velocity: 0.0, Maximum: 180.0, Upper: 1.0, Normalize: false } in Roboto, { Maximum: 180.0, Minimum: -180.0, Velocity: 0.0, Lower: 0.0, Upper: 1.0, Normalize: false } in Venice.<br/>
		/// </remarks>
		INormalizeSettings Roll
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// VehicleBoost: 'AntRef' in Beyond, Casablanca, Contact, DAI, Dingo_1.0.32.5, Excalibur, FC25, FC26, Genesis, Havana, Incom, Jupiter, Madden25, Madden26, Morrison, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable in Beyond, Casablanca, Contact, DAI, Excalibur, Genesis, Havana, Incom, Jupiter, PVZGW1, PVZGW2, Pamplona, Talladega, Tunguska, Walrus, Warsaw, Whiteshark, none in Dingo_1.0.32.5, FC25, FC26, Madden25, Madden26, Morrison, Venice, Blittable | Homogeneous in PVZGW3, Roboto.<br/>
		/// Default: { AssetGuid: "00000000-0000-0000-0000-000000000000" } in Beyond, Excalibur, Talladega, { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } in Casablanca, Contact, DAI, Genesis, Havana, Incom, Jupiter, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Tunguska, Walrus, Warsaw, Whiteshark, { AssetRef: null } in Dingo_1.0.32.5, FC25, FC26, Madden25, Madden26, Morrison, { AssetId: -1 } in Venice.<br/>
		/// </remarks>
		IAntRef VehicleBoost
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// VehicleSpeed: 'AntRef' in Beyond, Casablanca, Contact, DAI, Dingo_1.0.32.5, Excalibur, FC25, FC26, Genesis, Havana, Incom, Jupiter, Madden25, Madden26, Morrison, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable in Beyond, Casablanca, Contact, DAI, Excalibur, Genesis, Havana, Incom, Jupiter, PVZGW1, PVZGW2, Pamplona, Talladega, Tunguska, Walrus, Warsaw, Whiteshark, none in Dingo_1.0.32.5, FC25, FC26, Madden25, Madden26, Morrison, Venice, Blittable | Homogeneous in PVZGW3, Roboto.<br/>
		/// Default: { AssetGuid: "00000000-0000-0000-0000-000000000000" } in Beyond, Excalibur, Talladega, { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } in Casablanca, Contact, DAI, Genesis, Havana, Incom, Jupiter, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Tunguska, Walrus, Warsaw, Whiteshark, { AssetRef: null } in Dingo_1.0.32.5, FC25, FC26, Madden25, Madden26, Morrison, { AssetId: -1 } in Venice.<br/>
		/// </remarks>
		IAntRef VehicleSpeed
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// VehicleMovementState: 'AntRef' in Beyond, Casablanca, Contact, DAI, Dingo_1.0.32.5, Excalibur, FC25, FC26, Genesis, Havana, Incom, Jupiter, Madden25, Madden26, Morrison, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable in Beyond, Casablanca, Contact, DAI, Excalibur, Genesis, Havana, Incom, Jupiter, PVZGW1, PVZGW2, Pamplona, Talladega, Tunguska, Walrus, Warsaw, Whiteshark, none in Dingo_1.0.32.5, FC25, FC26, Madden25, Madden26, Morrison, Venice, Blittable | Homogeneous in PVZGW3, Roboto.<br/>
		/// Default: { AssetGuid: "00000000-0000-0000-0000-000000000000" } in Beyond, Excalibur, Talladega, { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } in Casablanca, Contact, DAI, Genesis, Havana, Incom, Jupiter, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Tunguska, Walrus, Warsaw, Whiteshark, { AssetRef: null } in Dingo_1.0.32.5, FC25, FC26, Madden25, Madden26, Morrison, { AssetId: -1 } in Venice.<br/>
		/// </remarks>
		IAntRef VehicleMovementState
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// VehicleBrake: 'AntRef' in Beyond, Casablanca, Contact, DAI, Dingo_1.0.32.5, Excalibur, FC25, FC26, Genesis, Havana, Incom, Jupiter, Madden25, Madden26, Morrison, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable in Beyond, Casablanca, Contact, DAI, Excalibur, Genesis, Havana, Incom, Jupiter, PVZGW1, PVZGW2, Pamplona, Talladega, Tunguska, Walrus, Warsaw, Whiteshark, none in Dingo_1.0.32.5, FC25, FC26, Madden25, Madden26, Morrison, Venice, Blittable | Homogeneous in PVZGW3, Roboto.<br/>
		/// Default: { AssetGuid: "00000000-0000-0000-0000-000000000000" } in Beyond, Excalibur, Talladega, { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } in Casablanca, Contact, DAI, Genesis, Havana, Incom, Jupiter, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Tunguska, Walrus, Warsaw, Whiteshark, { AssetRef: null } in Dingo_1.0.32.5, FC25, FC26, Madden25, Madden26, Morrison, { AssetId: -1 } in Venice.<br/>
		/// </remarks>
		IAntRef VehicleBrake
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MovementStateStandThreshold: 'Float32' in Beyond, Casablanca, Contact, DAI, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Genesis, Havana, Incom, Jupiter, Madden25, Madden26, Morrison, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Casablanca, Contact, DAI, Excalibur, FC25, Genesis, Havana, Incom, Jupiter, Madden25, Morrison, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Venice, Walrus, Warsaw, Whiteshark, Blittable in Dingo, Dingo_1.0.32.5, FC26, Madden26.<br/>
		/// Default: 1.0 in Beyond, Casablanca, Contact, DAI, Dingo, Dingo_1.0.32.5, Excalibur, FC25, Genesis, Havana, Incom, Jupiter, Madden25, Madden26, Morrison, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Venice, Walrus, Warsaw, Whiteshark, 0.0 in FC26.<br/>
		/// </remarks>
		float MovementStateStandThreshold
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DelayAnimationWheelTransform: 'Boolean' in Beyond, Casablanca, Contact, DAI, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Genesis, Havana, Incom, Jupiter, Madden25, Madden26, Morrison, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Casablanca, Contact, DAI, Excalibur, FC25, Genesis, Havana, Incom, Jupiter, Madden25, Morrison, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Venice, Walrus, Warsaw, Whiteshark, Blittable in Dingo, Dingo_1.0.32.5, FC26, Madden26.<br/>
		/// Default: false in Beyond, Casablanca, Contact, DAI, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Genesis, Havana, Incom, Jupiter, Madden25, Madden26, Morrison, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		bool DelayAnimationWheelTransform
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0xbe3052aa: 'AntRef' in Dingo.<br/>
		/// Flags: none in Dingo.<br/>
		/// Default: { AssetRef: null } in Dingo.<br/>
		/// </remarks>
		IAntRef _field_0xbe3052aa
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x123c1846: 'AntRef' in Dingo.<br/>
		/// Flags: none in Dingo.<br/>
		/// Default: { AssetRef: null } in Dingo.<br/>
		/// </remarks>
		IAntRef _field_0x123c1846
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x8786dbdb: 'AntRef' in Dingo.<br/>
		/// Flags: none in Dingo.<br/>
		/// Default: { AssetRef: null } in Dingo.<br/>
		/// </remarks>
		IAntRef _field_0x8786dbdb
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0xa7ee5c78: 'AntRef' in Dingo.<br/>
		/// Flags: none in Dingo.<br/>
		/// Default: { AssetRef: null } in Dingo.<br/>
		/// </remarks>
		IAntRef _field_0xa7ee5c78
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// VehicleClutch: 'AntRef' in Venice.<br/>
		/// Flags: none in Venice.<br/>
		/// Default: { AssetId: -1 } in Venice.<br/>
		/// </remarks>
		IAntRef VehicleClutch
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
