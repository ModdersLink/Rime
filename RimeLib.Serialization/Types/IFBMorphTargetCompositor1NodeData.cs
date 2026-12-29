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
	/// FBMorphTargetCompositor1NodeData, declared in FC25, FC26, Madden26.
	/// </summary>
	/// <remarks>
	/// Flags: Class in FC25, FC26, Madden26.<br/>
	/// </remarks>
	public interface IFBMorphTargetCompositor1NodeData :
		IFBMorphNodeData
	{
		/// <remarks>
		/// Targets: 'FBMorphMeshProvider[]' in FC25, FC26, Madden26.<br/>
		/// Flags: none in FC25, FC26, Madden26.<br/>
		/// </remarks>
		IList<IFBMorphMeshProvider?> Targets
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Target: 'FBMorphMeshProvider' in FC25, FC26, Madden26.<br/>
		/// Flags: none in FC25, FC26, Madden26.<br/>
		/// </remarks>
		IFBMorphMeshProvider? Target
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
