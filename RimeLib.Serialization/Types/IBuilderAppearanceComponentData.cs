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
	/// BuilderAppearanceComponentData, declared in DAI.
	/// </summary>
	/// <remarks>
	/// Flags: Class in DAI.<br/>
	/// </remarks>
	public interface IBuilderAppearanceComponentData :
		IGameComponentData
	{
		/// <remarks>
		/// Morphs: 'MorphTargets' in DAI.<br/>
		/// Flags: none in DAI.<br/>
		/// </remarks>
		IMorphTargets? Morphs
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MeshSets: 'AppearanceMeshSet[]' in DAI.<br/>
		/// Flags: none in DAI.<br/>
		/// </remarks>
		IList<IAppearanceMeshSet?> MeshSets
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HeadOverrideId: 'Int32' in DAI.<br/>
		/// Flags: Blittable | LayoutImmutable in DAI.<br/>
		/// Default: -1 in DAI.<br/>
		/// </remarks>
		int HeadOverrideId
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
