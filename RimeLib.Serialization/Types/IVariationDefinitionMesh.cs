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
	/// VariationDefinitionMesh, declared in Kingston.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Kingston.<br/>
	/// </remarks>
	public interface IVariationDefinitionMesh :
		IDefinitionMesh
	{
		/// <remarks>
		/// OverrideRef: 'DefinitionMesh' in Kingston.<br/>
		/// Flags: none in Kingston.<br/>
		/// </remarks>
		IDefinitionMesh? OverrideRef
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Strength: 'MeshDefinitionRuleSelectionStrength' in Kingston.<br/>
		/// Flags: Blittable | LayoutImmutable in Kingston.<br/>
		/// Default: 10 in Kingston.<br/>
		/// </remarks>
		MeshDefinitionRuleSelectionStrength Strength
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
