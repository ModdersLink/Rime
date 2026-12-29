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
	/// ChimeraTransitionGraphData, declared in Beyond.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond.<br/>
	/// </remarks>
	public interface IChimeraTransitionGraphData :
		IChimeraEditorNodeData
	{
		/// <remarks>
		/// DefaultTransition: 'ChimeraTransitionData' in Beyond.<br/>
		/// Flags: none in Beyond.<br/>
		/// </remarks>
		IChimeraTransitionData? DefaultTransition
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ToNodeTransitions: 'ChimeraTransitionGraphToNodeTransitionData[]' in Beyond.<br/>
		/// Flags: none in Beyond.<br/>
		/// </remarks>
		IList<IChimeraTransitionGraphToNodeTransitionData> ToNodeTransitions
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FromNodeTransitions: 'ChimeraTransitionGraphFromNodeTransitionData[]' in Beyond.<br/>
		/// Flags: none in Beyond.<br/>
		/// </remarks>
		IList<IChimeraTransitionGraphFromNodeTransitionData> FromNodeTransitions
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
