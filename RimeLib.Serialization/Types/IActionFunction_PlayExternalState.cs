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
	/// ActionFunction_PlayExternalState, declared in Glacier.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Glacier.<br/>
	/// </remarks>
	public interface IActionFunction_PlayExternalState :
		IActionFunction
	{
		/// <remarks>
		/// ExternalStateParameters: 'MotionMachineExternalStateParameters' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// Default: { _field_0x827eab3f: { SampleCollection: null, BlendMode: 0, BlendTime: 0, _field_0xf149caec: false }, _field_0xfa3c3eeb: { SampleCollection: null, BlendMode: 0, BlendTime: 0, _field_0xf149caec: false }, BlendOut: { SampleCollection: null, BlendMode: 0, BlendTime: 0, _field_0xf149caec: false }, BlendIn: { SampleCollection: null, BlendMode: 0, BlendTime: 0, _field_0xf149caec: false }, BlendMask: 4, _field_0x9d750cf7: 0.0, BoneAlignEnableTicks: 16, LayerVariation: 1, BoneAlignDisableTicks: 16, _field_0xe96bc4da: false, _field_0xbd907888: true, AllowAIAiming: false, _field_0x43c866b8: true, _field_0x053bd19c: false, SlotIndex: 0, EnableBoneAlign: false, _field_0x7bc4391a: false, EnableBoneAlignOnBlendOut: true, _field_0x33c2f57e: false, _field_0xe9d3a709: false, DisablePrediction: false, _field_0x88f6c61a: false, BoneAlignOverride: false, DisableAIFiring: true, ControlOverLoco: true, _field_0xa9e975a4: true, _field_0xfaa01d17: true, _field_0xf6942e55: false } in Glacier.<br/>
		/// </remarks>
		IMotionMachineExternalStateParameters ExternalStateParameters
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// WarpClipTarget1: 'TransformProvider' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		ITransformProvider? WarpClipTarget1
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ExternalState: 'MotionMachineExternalStateData' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		IMotionMachineExternalStateData? ExternalState
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// VariationChannel: 'MotionMachinePublicIntChannelData' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		IMotionMachinePublicIntChannelData? VariationChannel
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// WarpClipTarget3: 'TransformProvider' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		ITransformProvider? WarpClipTarget3
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// WarpClipTarget2: 'TransformProvider' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		ITransformProvider? WarpClipTarget2
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Variation: 'Int32' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: -1 in Glacier.<br/>
		/// </remarks>
		int Variation
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// updateTransforms: 'Boolean' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: false in Glacier.<br/>
		/// </remarks>
		bool updateTransforms
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ShouldSucceedOnExternalStateFinishedOrAborted: 'Boolean' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: false in Glacier.<br/>
		/// </remarks>
		bool ShouldSucceedOnExternalStateFinishedOrAborted
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
