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
	/// BFUIPlatoonJoinFlowModelInterface, declared in Glacier.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Glacier.<br/>
	/// </remarks>
	public interface IBFUIPlatoonJoinFlowModelInterface :
		IStrictModelInterface
	{
		/// <remarks>
		/// JoinFlowData: 'BFUIPlatoonJoinFlowData' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// Default: { LatestUpdate: 0, PlatoonId: "", LoadingState: 0, Result: 0 } in Glacier.<br/>
		/// </remarks>
		IBFUIPlatoonJoinFlowData JoinFlowData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
