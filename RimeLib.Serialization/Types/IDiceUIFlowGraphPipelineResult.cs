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
	/// DiceUIFlowGraphPipelineResult, declared in Kingston.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Kingston.<br/>
	/// </remarks>
	public interface IDiceUIFlowGraphPipelineResult :
		IDiceUIStateProviderAssetBasePipelineResult
	{
		/// <remarks>
		/// Events: 'DiceEventInterfaceMember[]' in Kingston.<br/>
		/// Flags: none in Kingston.<br/>
		/// </remarks>
		IList<IDiceEventInterfaceMember> Events
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// NodeResults: 'DiceUIFlowNodePipelineResult[]' in Kingston.<br/>
		/// Flags: none in Kingston.<br/>
		/// </remarks>
		IList<IDiceUIFlowNodePipelineResult> NodeResults
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// GraphKey: 'DiceUIFlowGraphKey' in Kingston.<br/>
		/// Flags: Blittable in Kingston.<br/>
		/// Default: { Key: 0 } in Kingston.<br/>
		/// </remarks>
		IDiceUIFlowGraphKey GraphKey
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
