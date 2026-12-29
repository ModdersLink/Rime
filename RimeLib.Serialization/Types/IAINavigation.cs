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
	/// AINavigation, declared in Glacier, Kingston.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Glacier, Kingston.<br/>
	/// </remarks>
	public interface IAINavigation :
		IAsset
	{
		/// <summary>
		/// The type of AINavigation.Layer, which differs between games.
		/// </summary>
		/// <remarks>
		/// uint: 'UInt32' from Glacier.<br/>
		/// AIToolsPathfindingLayer: 'AIToolsPathfindingLayer' from Kingston.<br/>
		/// </remarks>
		public union LayerUnion(uint, AIToolsPathfindingLayer);

		/// <remarks>
		/// PathSpec: 'AIPathSpec' in Glacier, Kingston.<br/>
		/// Flags: none in Glacier, Kingston.<br/>
		/// Default: { PenaltyTable: { FlagCosts: null, AreaCosts: null }, pathSharingPenalty: 0.2, _field_0xb06eb2c4: 5.0, AreaUsageFlagsMask: 4294967295, BlockedAreaUsageFlagsMask: 0, LinkUsageMask: 4294967295, _field_0x518de5a0: 0, _field_0xf14fcfee: 0, AllowedAreaIdMask: 4294967295, _field_0x9f47199d: 0, MaxPathSharingPenalty: 2.0, UsePathSharingPenalty: false, _field_0x1bbab5ba: true, _field_0x3e89b7c1: true } in Glacier, { _field_0x4bcc2064: null, _field_0xa3d9e36b: null, LinkUsageMask: 4294967295, ObstacleFlagsMode: 0, MaxPathSharingPenalty: 2.0, _field_0x4092f32d: 1, ObstacleFlagsMask: 4294967295, pathSharingPenalty: 0.2, AreaUsageFlagsMask: 4294967295, UsePenaltyTable: false, UsePathSharingPenalty: false, UseObstacleFlags: false } in Kingston.<br/>
		/// </remarks>
		IAIPathSpec PathSpec
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TeamData: 'AINavigationTeamDataAsset' in Glacier, Kingston.<br/>
		/// Flags: none in Glacier, Kingston.<br/>
		/// </remarks>
		IAINavigationTeamDataAsset? TeamData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Layer: 'UInt32' in Glacier, 'AIToolsPathfindingLayer' in Kingston.<br/>
		/// Flags: Blittable in Glacier, Blittable | LayoutImmutable in Kingston.<br/>
		/// Default: 0 in Glacier, Kingston.<br/>
		/// </remarks>
		LayerUnion Layer
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaxDistanceY: 'Float32' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: 5.0 in Glacier.<br/>
		/// </remarks>
		float MaxDistanceY
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaxDistanceXZ: 'Float32' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: 5.0 in Glacier.<br/>
		/// </remarks>
		float MaxDistanceXZ
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UsePathChaining: 'Boolean' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: false in Glacier.<br/>
		/// </remarks>
		bool UsePathChaining
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ProjectStartPosToGroundHeight: 'Boolean' in Glacier, Kingston.<br/>
		/// Flags: Blittable in Glacier, Blittable | LayoutImmutable in Kingston.<br/>
		/// Default: false in Glacier, Kingston.<br/>
		/// </remarks>
		bool ProjectStartPosToGroundHeight
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0xf53155a5: 'Int32' in Kingston.<br/>
		/// Flags: Blittable | LayoutImmutable in Kingston.<br/>
		/// Default: 2 in Kingston.<br/>
		/// </remarks>
		int _field_0xf53155a5
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0xee5cc504: 'Int32' in Kingston.<br/>
		/// Flags: Blittable | LayoutImmutable in Kingston.<br/>
		/// Default: 0 in Kingston.<br/>
		/// </remarks>
		int _field_0xee5cc504
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
