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
	/// DiceAIAgentDefinitionSelectorEntityData, declared in Glacier, Kingston.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Glacier, Kingston.<br/>
	/// </remarks>
	public interface IDiceAIAgentDefinitionSelectorEntityData :
		IEntityData
	{
		/// <remarks>
		/// AgentDefinitions: 'AIAgentDefinition[]' in Glacier, Kingston.<br/>
		/// Flags: none in Glacier, Kingston.<br/>
		/// </remarks>
		IList<IAIAgentDefinition?> AgentDefinitions
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SelectedIndex: 'Int32' in Glacier, Kingston.<br/>
		/// Flags: Blittable in Glacier, Blittable | LayoutImmutable in Kingston.<br/>
		/// Default: 0 in Glacier, Kingston.<br/>
		/// </remarks>
		int SelectedIndex
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
