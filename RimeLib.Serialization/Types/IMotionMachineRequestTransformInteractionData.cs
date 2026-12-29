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
	/// MotionMachineRequestTransformInteractionData, declared in Glacier.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Glacier.<br/>
	/// </remarks>
	public interface IMotionMachineRequestTransformInteractionData :
		IMotionMachineRequestDataBase
	{
		/// <remarks>
		/// VariationList: 'ChannelVariationList' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// Default: { Vec3Variations: null, IntVariations: null, TransformVariations: null, BoolVariations: null, FloatVariations: null } in Glacier.<br/>
		/// </remarks>
		IChannelVariationList VariationList
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TriggerToSet: 'MotionMachinePublicBoolChannelData' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		IMotionMachinePublicBoolChannelData? TriggerToSet
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HaveTargetChannel: 'MotionMachinePublicBoolChannelData' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		IMotionMachinePublicBoolChannelData? HaveTargetChannel
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TransformChannelToSet: 'MotionMachinePublicTransformChannelData' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		IMotionMachinePublicTransformChannelData? TransformChannelToSet
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
