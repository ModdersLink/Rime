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
	/// CableInteractionData, declared in Glacier.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Glacier.<br/>
	/// </remarks>
	public interface ICableInteractionData :
		IInputInteractionData
	{
		/// <remarks>
		/// Categories: 'DiceEntityCategory[]' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		IList<IDiceEntityCategory> Categories
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TriggerCallbackGraphInterface: 'InteractPointExpressionGraphInterface' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		IInteractPointExpressionGraphInterface? TriggerCallbackGraphInterface
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TriggerCallbackGraph: 'InteractTriggerCallbackGraph' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		IInteractTriggerCallbackGraph? TriggerCallbackGraph
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BlockCableInteractions: 'MotionMachinePublicBoolChannelData' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		IMotionMachinePublicBoolChannelData? BlockCableInteractions
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OcclusionCheckPreset: 'PhysicsQueryPreset' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: -1980983591 in Glacier.<br/>
		/// </remarks>
		PhysicsQueryPreset OcclusionCheckPreset
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EnableOcclusionCheck: 'Boolean' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: false in Glacier.<br/>
		/// </remarks>
		bool EnableOcclusionCheck
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
