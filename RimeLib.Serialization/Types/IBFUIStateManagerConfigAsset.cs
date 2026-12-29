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
	/// BFUIStateManagerConfigAsset, declared in Glacier, Kingston.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Glacier, Kingston.<br/>
	/// </remarks>
	public interface IBFUIStateManagerConfigAsset :
		IDataContainerPolicyAsset
	{
		/// <remarks>
		/// UIBootFlowStateMachineConfig: 'BFUIBootFlowStateDriverConfigAsset' in Glacier, Kingston.<br/>
		/// Flags: none in Glacier, Kingston.<br/>
		/// </remarks>
		IBFUIBootFlowStateDriverConfigAsset? UIBootFlowStateMachineConfig
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PlayerStateDriverAsset: 'SchematicsBaseAsset' in Kingston.<br/>
		/// Flags: none in Kingston.<br/>
		/// </remarks>
		ISchematicsBaseAsset? PlayerStateDriverAsset
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UIPlayerStateMachine: 'DiceUIStateMachineAsset' in Kingston.<br/>
		/// Flags: none in Kingston.<br/>
		/// </remarks>
		IDiceUIStateMachineAsset? UIPlayerStateMachine
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
