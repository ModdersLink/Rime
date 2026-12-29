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
	/// SE_ObjectiveStateEval, declared in NFS12.
	/// </summary>
	/// <remarks>
	/// Flags: Class in NFS12.<br/>
	/// </remarks>
	public interface ISE_ObjectiveStateEval :
		IBTEvalFunc
	{
		/// <remarks>
		/// ObjectiveAsset: 'GameplayObjective' in NFS12.<br/>
		/// Flags: none in NFS12.<br/>
		/// </remarks>
		IGameplayObjective? ObjectiveAsset
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IsInState: 'GameplayObjectiveState' in NFS12.<br/>
		/// Flags: none in NFS12.<br/>
		/// Default: 1 in NFS12.<br/>
		/// </remarks>
		GameplayObjectiveState IsInState
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
