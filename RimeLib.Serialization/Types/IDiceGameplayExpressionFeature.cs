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
	/// DiceGameplayExpressionFeature, declared in Glacier.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Glacier.<br/>
	/// </remarks>
	public interface IDiceGameplayExpressionFeature
	{
		/// <remarks>
		/// Name: 'CString' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// Default: "" in Glacier.<br/>
		/// </remarks>
		string Name
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TriggerChannel: 'MotionMachinePublicBoolChannelData' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		IMotionMachinePublicBoolChannelData? TriggerChannel
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PresentationExpressions: 'DiceGameplayExpressionFeaturePresentationInfo[]' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		IList<IDiceGameplayExpressionFeaturePresentationInfo?> PresentationExpressions
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DerivedStateExpression: 'DerivedStateExpressionGraph' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		IDerivedStateExpressionGraph? DerivedStateExpression
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SimulationExpression: 'SimulationExpressionGraph' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		ISimulationExpressionGraph? SimulationExpression
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ServerSimulationExpression: 'SimulationExpressionGraph' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		ISimulationExpressionGraph? ServerSimulationExpression
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
