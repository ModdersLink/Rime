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
	/// SupportedShootingCommonData, declared in Casablanca, Havana, MOHW, Tunguska, Venice, Warsaw.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Casablanca, Havana, MOHW, Tunguska, Venice, Warsaw.<br/>
	/// </remarks>
	public interface ISupportedShootingCommonData :
		IDataContainerPolicyAsset,
		IAsset
	{
		/// <summary>
		/// The type of SupportedShootingCommonData.EnterSupportedShootingAction, which differs between games.
		/// </summary>
		/// <remarks>
		/// int: 'Int32' from Casablanca, Havana, Tunguska, Warsaw.<br/>
		/// EntryInputActionEnum: 'EntryInputActionEnum' from MOHW, Venice.<br/>
		/// </remarks>
		public union EnterSupportedShootingActionUnion(int, EntryInputActionEnum);

		/// <remarks>
		/// AimingConstraints: 'AimingConstraintsData' in Casablanca, Havana, MOHW, Tunguska, Venice, Warsaw.<br/>
		/// Flags: Blittable | Homogeneous in Casablanca, Blittable in Havana, Tunguska, Warsaw, none in MOHW, Venice.<br/>
		/// Default: { MinYaw: -180.0, MaxYaw: 180.0, MinPitch: -45.0, MaxPitch: 45.0 } in Casablanca, Havana, Tunguska, Venice, Warsaw.<br/>
		/// </remarks>
		IAimingConstraintsData AimingConstraints
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EnterSupportedShootingAction: 'Int32' in Casablanca, Havana, Tunguska, Warsaw, 'EntryInputActionEnum' in MOHW, Venice.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Havana, Tunguska, Warsaw, none in MOHW, Venice.<br/>
		/// Default: 1018302687 in Casablanca, Havana, Tunguska, Warsaw, 11 in Venice.<br/>
		/// </remarks>
		EnterSupportedShootingActionUnion EnterSupportedShootingAction
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Binding: 'SupportedShootingBinding' in Casablanca, Havana, MOHW, Tunguska, Venice, Warsaw.<br/>
		/// Flags: Blittable in Casablanca, none in Havana, MOHW, Tunguska, Venice, Warsaw.<br/>
		/// Default: { Supported: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, SupportedPos: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, ForwardVector: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, Yaw: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, Pitch: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, DistToObject: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, HeightOfObject: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, Undeploying: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, AnimatedCamera: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } } in Casablanca, Havana, Tunguska, Warsaw, { Supported: { AssetId: -1 }, SupportedPos: { AssetId: -1 }, ForwardVector: { AssetId: -1 }, Yaw: { AssetId: -1 }, Pitch: { AssetId: -1 }, DistToObject: { AssetId: -1 }, HeightOfObject: { AssetId: -1 }, Undeploying: { AssetId: -1 }, AnimatedCamera: { AssetId: -1 } } in Venice.<br/>
		/// </remarks>
		ISupportedShootingBinding Binding
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Stand: 'SupportedShootingProximityChecking' in Casablanca, Havana, MOHW, Tunguska, Venice, Warsaw.<br/>
		/// Flags: Blittable | Homogeneous in Casablanca, Blittable in Havana, Tunguska, Warsaw, none in MOHW, Venice.<br/>
		/// Default: { RayAboveGunHeightOffset: 0.6, RayAboveLength: 1.0, RayBelowGunHeightOffset: -0.2, RayBelowLength: 1.0 } in Casablanca, Havana, Tunguska, Venice, Warsaw.<br/>
		/// </remarks>
		ISupportedShootingProximityChecking Stand
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Crouch: 'SupportedShootingProximityChecking' in Casablanca, Havana, MOHW, Tunguska, Venice, Warsaw.<br/>
		/// Flags: Blittable | Homogeneous in Casablanca, Blittable in Havana, Tunguska, Warsaw, none in MOHW, Venice.<br/>
		/// Default: { RayAboveGunHeightOffset: 0.6, RayAboveLength: 1.0, RayBelowGunHeightOffset: -0.2, RayBelowLength: 1.0 } in Casablanca, Havana, Tunguska, Venice, Warsaw.<br/>
		/// </remarks>
		ISupportedShootingProximityChecking Crouch
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BipodButtonHoldToAutoProneTime: 'Float32' in MOHW.<br/>
		/// Flags: Blittable | LayoutImmutable in MOHW.<br/>
		/// </remarks>
		float BipodButtonHoldToAutoProneTime
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DisableZoomHoldTime: 'Float32' in MOHW.<br/>
		/// Flags: Blittable | LayoutImmutable in MOHW.<br/>
		/// </remarks>
		float DisableZoomHoldTime
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
