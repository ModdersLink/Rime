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
	/// DiceAICoverDetectionSettings, declared in Glacier, Kingston.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Glacier, Kingston.<br/>
	/// </remarks>
	public interface IDiceAICoverDetectionSettings :
		IDataContainerPolicyAsset
	{
		/// <summary>
		/// The type of DiceAICoverDetectionSettings.OpenPositionVehicleNavLayer, which differs between games.
		/// </summary>
		/// <remarks>
		/// uint: 'UInt32' from Glacier.<br/>
		/// AIToolsPathfindingLayer: 'AIToolsPathfindingLayer' from Kingston.<br/>
		/// </remarks>
		public union OpenPositionVehicleNavLayerUnion(uint, AIToolsPathfindingLayer);

		/// <summary>
		/// The type of DiceAICoverDetectionSettings.OpenPositionSoldierNavLayer, which differs between games.
		/// </summary>
		/// <remarks>
		/// uint: 'UInt32' from Glacier.<br/>
		/// AIToolsPathfindingLayer: 'AIToolsPathfindingLayer' from Kingston.<br/>
		/// </remarks>
		public union OpenPositionSoldierNavLayerUnion(uint, AIToolsPathfindingLayer);

		/// <remarks>
		/// _field_0xac3b54d8: '_type_0xac3b54d8' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// Default: { _field_0x35a93233: { X: 0.0, Y: 0.0, Z: 0.0 }, _field_0x1e2e1522: null, _field_0x6f03a8ee: 0.5, _field_0xce0ef43d: 0.0, _field_0x606e91aa: 1.0 } in Glacier.<br/>
		/// </remarks>
		I_type_0xac3b54d8 _field_0xac3b54d8
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x330a1dfd: '_type_0x1f273591' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// Default: { CoverPanelConfig: { _field_0x0085b99b: null, _field_0x301134e5: { _field_0x4d98e328: 2, _field_0x9d02177e: 10.0, _field_0x319b7764: 2.0, _field_0xcb03fa50: 0.3 }, SlotParams: { MinSpacing: 0.8, _field_0xe320db7f: 0.35, _field_0xbfc0339e: 0.48, IdealSpacing: 1.0 }, _field_0xa76b36f0: { MaxHoleSize: 0.2, _field_0xe1b4771a: 0.2, _field_0x8f4efed3: 0.7, MinOcclusionRatio: 0.7 }, _field_0x5ed58638: { MaxSlopeAngle: 30.0, SampleSpacing: 0.1 }, _field_0x1ba855d3: 0.4, _field_0xc5f220fb: 0.5, _field_0xc652f118: 0.12, _field_0xe2288dbf: 2.0, _field_0x4f5f4be8: 1.75, MinCoverWidth: 0.6, _field_0x08f64701: 0, _field_0xe251ac6d: false }, OpenPositionConfig: { LedgePositionParams: { _field_0x5ed58638: { MaxSlopeAngle: 30.0, SampleSpacing: 0.1 }, _field_0xd70d2152: 0.1, _field_0x796286af: 1.5, _field_0xf35c35e0: 1.0, _field_0x2e7780bf: 0.35, _field_0x43cdf6ce: 0.4, _field_0x9c083da8: 2.0, _field_0x3eb33638: 0.5, _field_0x38930643: 0.3, _field_0xa7930db9: false }, SpacingParams: { _field_0xbd9d80fa: 1.25, _field_0xd20d8414: 3.0, _field_0xd5ee2cac: 0.5, _field_0x9891688e: 8.0 }, OpenPositionParams: { VoxelSamplingStep: 2, _field_0x0a8ad3a0: 0.0, _field_0xfa186221: 0.0 } }, SceneConfig: { VoxelParams: { VoxelSize: 0.05, _field_0x834294ad: 0.0, _field_0xa433405c: -1.0, _field_0xaca0c99e: 1, _field_0x67ceeb45: 2, VoxelHeight: 0.05, AgentMaxSlopeOverride: -1.0 }, ContourParams: { _field_0xe9b9722c: 999.0, _field_0x3fe049c5: 0.05, _field_0x7193199d: 2.2, _field_0xe4981631: 0.04, _field_0x628bf526: 1.3, _field_0xa69953e2: 2.5, _field_0x26a35af6: true }, TerrainHeightSamplingStep: 0.25, _field_0xb7bd7466: true }, _field_0xeb774765: { _field_0xb577636c: 0.5, _field_0xb6514120: 0.5, _field_0x3a1277fd: 0.05, CloudJumpingResolutionXZ: 0.1, _field_0x4efccdd5: 500, GridResolutionXZ: 1, GridResolutionY: 5, PriorityDecayY: 10, PriorityDecayXZ: 1 }, _field_0x6b0c19da: { WorldMinY: -50.0, WorldMaxY: 450.0, CellSizeXZ: 8.0, CellSizeY: 8.0 }, BakeSettings: { _field_0xfa439172: 10.0, _field_0x6c417939: 64, _field_0xa4dc1489: 25.0, _field_0x55315df2: 64 }, platformConfig: { _field_0x53448973: 4.0, Platform: 11, _field_0xbbc66fe2: 3, _field_0xe13a25d4: true } } in Glacier.<br/>
		/// </remarks>
		I_type_0x1f273591 _field_0x330a1dfd
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CoverFiringOffsets: 'CoverFiringOffsets' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// Default: { _field_0xd6d0cf15: null, _field_0xcb384c88: null, _field_0x1d48dbda: 0.98, _field_0xdad7fb81: 1.48, _field_0x24add1d3: 1.48, _field_0x646a1c8c: 0.65, _field_0x66f43d69: 0.83 } in Glacier.<br/>
		/// </remarks>
		ICoverFiringOffsets CoverFiringOffsets
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x76576605: '_type_0x76576605' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: { _field_0xae3d0268: 0.15, _field_0x524fb4dd: 10, _field_0x3f1bf4ee: 0.1, Enabled: false, _field_0x9ded9469: false } in Glacier.<br/>
		/// </remarks>
		I_type_0x76576605 _field_0x76576605
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0xccb4d74b: 'UInt32' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: 2 in Glacier.<br/>
		/// </remarks>
		uint _field_0xccb4d74b
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// GenerationGridStepSize: 'Float32' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: 3.0 in Glacier.<br/>
		/// </remarks>
		float GenerationGridStepSize
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0xdc459c3b: 'Float32' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: 15.0 in Glacier.<br/>
		/// </remarks>
		float _field_0xdc459c3b
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OpenPositionAreaUsageFlags: 'UInt32' in Glacier, Kingston.<br/>
		/// Flags: Blittable in Glacier, Blittable | LayoutImmutable in Kingston.<br/>
		/// Default: 4294967295 in Glacier, Kingston.<br/>
		/// </remarks>
		uint OpenPositionAreaUsageFlags
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// GenerationSeedingMode: 'CoverGenerationSeedingMode' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: 0 in Glacier.<br/>
		/// </remarks>
		CoverGenerationSeedingMode GenerationSeedingMode
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x4f192a0d: 'UInt32' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: 3 in Glacier.<br/>
		/// </remarks>
		uint _field_0x4f192a0d
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OpenPositionVehicleNavLayer: 'UInt32' in Glacier, 'AIToolsPathfindingLayer' in Kingston.<br/>
		/// Flags: Blittable in Glacier, Blittable | LayoutImmutable in Kingston.<br/>
		/// Default: 0 in Glacier, 1 in Kingston.<br/>
		/// </remarks>
		OpenPositionVehicleNavLayerUnion OpenPositionVehicleNavLayer
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OpenPositionSoldierNavLayer: 'UInt32' in Glacier, 'AIToolsPathfindingLayer' in Kingston.<br/>
		/// Flags: Blittable in Glacier, Blittable | LayoutImmutable in Kingston.<br/>
		/// Default: 0 in Glacier, Kingston.<br/>
		/// </remarks>
		OpenPositionSoldierNavLayerUnion OpenPositionSoldierNavLayer
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x3a45405d: 'Float32' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: 20.0 in Glacier.<br/>
		/// </remarks>
		float _field_0x3a45405d
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0xfbd8812f: 'Boolean' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: true in Glacier.<br/>
		/// </remarks>
		bool _field_0xfbd8812f
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RequireAIInGame: 'Boolean' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: false in Glacier.<br/>
		/// </remarks>
		bool RequireAIInGame
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x2ed39567: 'Boolean' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: false in Glacier.<br/>
		/// </remarks>
		bool _field_0x2ed39567
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0xc2b1fc81: 'Boolean' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: true in Glacier.<br/>
		/// </remarks>
		bool _field_0xc2b1fc81
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0xbba1a25b: 'Boolean' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: true in Glacier.<br/>
		/// </remarks>
		bool _field_0xbba1a25b
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DynamicCoverEnabled: 'Boolean' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: true in Glacier.<br/>
		/// </remarks>
		bool DynamicCoverEnabled
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CoverPanelGenerationEnabled: 'Boolean' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: false in Glacier.<br/>
		/// </remarks>
		bool CoverPanelGenerationEnabled
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x793e8405: 'Boolean' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: false in Glacier.<br/>
		/// </remarks>
		bool _field_0x793e8405
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OpenPositionGenerationEnabled: 'Boolean' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: true in Glacier.<br/>
		/// </remarks>
		bool OpenPositionGenerationEnabled
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
