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
	/// DiceUIStateProviderAssetBasePipelineResult, declared in Kingston.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Kingston.<br/>
	/// </remarks>
	public interface IDiceUIStateProviderAssetBasePipelineResult :
		IDataContainer
	{
		/// <remarks>
		/// StateResults: 'DiceUIStatePipelineResult[]' in Kingston.<br/>
		/// Flags: none in Kingston.<br/>
		/// </remarks>
		IList<IDiceUIStatePipelineResult> StateResults
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MachineKey: 'DiceUIStateMachineKey' in Kingston.<br/>
		/// Flags: Blittable in Kingston.<br/>
		/// Default: { Key: 0 } in Kingston.<br/>
		/// </remarks>
		IDiceUIStateMachineKey MachineKey
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
