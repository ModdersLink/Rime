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
	/// MotionMachineExternalStateData, declared in Glacier.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Glacier.<br/>
	/// </remarks>
	public interface IMotionMachineExternalStateData :
		IDataContainerPolicyAsset
	{
		/// <remarks>
		/// Parameters: 'MotionMachineExternalStateParameters' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// Default: { _field_0x827eab3f: { SampleCollection: null, BlendMode: 0, BlendTime: 0, _field_0xf149caec: false }, _field_0xfa3c3eeb: { SampleCollection: null, BlendMode: 0, BlendTime: 0, _field_0xf149caec: false }, BlendOut: { SampleCollection: null, BlendMode: 0, BlendTime: 0, _field_0xf149caec: false }, BlendIn: { SampleCollection: null, BlendMode: 0, BlendTime: 0, _field_0xf149caec: false }, BlendMask: 4, _field_0x9d750cf7: 0.0, BoneAlignEnableTicks: 16, LayerVariation: 1, BoneAlignDisableTicks: 16, _field_0xe96bc4da: false, _field_0xbd907888: true, AllowAIAiming: false, _field_0x43c866b8: true, _field_0x053bd19c: false, SlotIndex: 0, EnableBoneAlign: false, _field_0x7bc4391a: false, EnableBoneAlignOnBlendOut: true, _field_0x33c2f57e: false, _field_0xe9d3a709: false, DisablePrediction: false, _field_0x88f6c61a: false, BoneAlignOverride: false, DisableAIFiring: true, ControlOverLoco: true, _field_0xa9e975a4: true, _field_0xfaa01d17: true, _field_0xf6942e55: false } in Glacier.<br/>
		/// </remarks>
		IMotionMachineExternalStateParameters Parameters
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Configuration: 'MotionMachineConfigurationData' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		IMotionMachineConfigurationData? Configuration
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TagsController: 'MotionMachineKeyframedChannelControllerData' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		IMotionMachineKeyframedChannelControllerData? TagsController
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LinkedControllerDatas: '_type_0x759c25fa[]' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		IList<I_type_0x759c25fa> LinkedControllerDatas
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AllControllerDatas: 'MotionMachineBaseControllerData[]' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		IList<IMotionMachineBaseControllerData?> AllControllerDatas
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0xb936a7e7: 'AntRef' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// Default: { AssetRef: null } in Glacier.<br/>
		/// </remarks>
		IAntRef _field_0xb936a7e7
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// KeyframesHash: 'Guid' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: "00000000-0000-0000-0000-000000000000" in Glacier.<br/>
		/// </remarks>
		Guid KeyframesHash
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BitsNeededForControllerIndex: 'Int32' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: 0 in Glacier.<br/>
		/// </remarks>
		int BitsNeededForControllerIndex
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0xcd744412: 'Boolean' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: false in Glacier.<br/>
		/// </remarks>
		bool _field_0xcd744412
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
