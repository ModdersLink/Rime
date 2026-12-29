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
	/// BFUIBootFlowStateDriverConfigAsset, declared in Glacier, Kingston.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Glacier, Kingston.<br/>
	/// </remarks>
	public interface IBFUIBootFlowStateDriverConfigAsset :
		IAsset
	{
		/// <summary>
		/// The type of BFUIBootFlowStateDriverConfigAsset.StateDataBindings, which differs between games.
		/// </summary>
		/// <remarks>
		/// IList&lt;IBFUIBootStateBinding&gt;: 'BFUIBootStateBinding[]' from Glacier.<br/>
		/// IList&lt;IStateBindings&gt;: 'StateBindings[]' from Kingston.<br/>
		/// </remarks>
		public union StateDataBindingsUnion(IList<IBFUIBootStateBinding>, IList<IStateBindings>);

		/// <remarks>
		/// BootFlowDataBinding: 'DiceDataBindingDefinitionAsset' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		IDiceDataBindingDefinitionAsset? BootFlowDataBinding
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UIStateMachine: 'DiceUIStateMachineAsset' in Glacier, Kingston.<br/>
		/// Flags: none in Glacier, Kingston.<br/>
		/// </remarks>
		IDiceUIStateMachineAsset? UIStateMachine
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// StateDataBindings: 'BFUIBootStateBinding[]' in Glacier, 'StateBindings[]' in Kingston.<br/>
		/// Flags: none in Glacier, Kingston.<br/>
		/// </remarks>
		StateDataBindingsUnion StateDataBindings
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
