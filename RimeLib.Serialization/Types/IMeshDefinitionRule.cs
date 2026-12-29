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
	/// MeshDefinitionRule, declared in Kingston.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Kingston.<br/>
	/// </remarks>
	public interface IMeshDefinitionRule :
		IOwnedDataContainerPolicyAsset
	{
		/// <remarks>
		/// Targets: 'MeshDefinitionTag[]' in Kingston.<br/>
		/// Flags: none in Kingston.<br/>
		/// </remarks>
		IList<IMeshDefinitionTag?> Targets
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ActiveTags: 'MeshDefinitionTag[]' in Kingston.<br/>
		/// Flags: none in Kingston.<br/>
		/// </remarks>
		IList<IMeshDefinitionTag?> ActiveTags
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Strength: 'MeshDefinitionRuleSelectionStrength' in Kingston.<br/>
		/// Flags: Blittable | LayoutImmutable in Kingston.<br/>
		/// </remarks>
		MeshDefinitionRuleSelectionStrength Strength
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SelectionType: 'MeshDefinitionRuleSelectionType' in Kingston.<br/>
		/// Flags: Blittable | LayoutImmutable in Kingston.<br/>
		/// </remarks>
		MeshDefinitionRuleSelectionType SelectionType
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
