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
	/// VoiceOverRandomContainerNode, declared in Beyond, Casablanca, Dingo, Dingo_1.0.32.5, Excalibur, Glacier, Kingston, PVZGW3, Roboto, Walrus.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, Casablanca, Dingo, Dingo_1.0.32.5, Excalibur, Glacier, Kingston, PVZGW3, Roboto, Walrus.<br/>
	/// Default of VoiceOverStructureNode.FlowMode: 0 in Beyond, Dingo, Excalibur, Glacier, Kingston, PVZGW3, Roboto, Walrus.<br/>
	/// </remarks>
	public interface IVoiceOverRandomContainerNode :
		IVoiceOverStructureNode
	{
		/// <remarks>
		/// Intervals: 'VoiceOverIntervalNode[]' in Beyond, Casablanca, Dingo, Dingo_1.0.32.5, Excalibur, Glacier, Kingston, PVZGW3, Roboto, Walrus.<br/>
		/// Flags: none in Beyond, Casablanca, Dingo, Dingo_1.0.32.5, Excalibur, Glacier, Kingston, PVZGW3, Roboto, Walrus.<br/>
		/// </remarks>
		IList<IVoiceOverIntervalNode?> Intervals
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FlowOutputs: 'VoiceOverRandomContainerOutput[]' in Beyond, Casablanca, Dingo, Dingo_1.0.32.5, Excalibur, Glacier, Kingston, PVZGW3, Roboto, Walrus.<br/>
		/// Flags: none in Beyond, Casablanca, Dingo, Dingo_1.0.32.5, Excalibur, Glacier, Kingston, PVZGW3, Roboto, Walrus.<br/>
		/// </remarks>
		IList<IVoiceOverRandomContainerOutput> FlowOutputs
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
