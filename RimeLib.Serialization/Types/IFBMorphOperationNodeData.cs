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
	/// FBMorphOperationNodeData, declared in FC25, FC26, Madden26.
	/// </summary>
	/// <remarks>
	/// Flags: Class in FC25, FC26, Madden26.<br/>
	/// </remarks>
	public interface IFBMorphOperationNodeData :
		IFBMorphNodeData
	{
		/// <remarks>
		/// Weights: 'Float32[]' in FC25, FC26, Madden26.<br/>
		/// Flags: none in FC25, FC26, Madden26.<br/>
		/// </remarks>
		IList<float> Weights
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
		/// OutputResultData: 'FBMorphBlendData' in Madden26.<br/>
		/// Flags: none in Madden26.<br/>
		/// </remarks>
		IFBMorphBlendData? OutputResultData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// InputData: 'FBMorphBlendData' in Madden26.<br/>
		/// Flags: none in Madden26.<br/>
		/// </remarks>
		IFBMorphBlendData? InputData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
