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
	/// CheckOffensiveAIGroupNodeData, declared in Madden25, Madden26.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Madden25, Madden26.<br/>
	/// </remarks>
	public interface ICheckOffensiveAIGroupNodeData :
		IFootballAttributeNodeData
	{
		/// <remarks>
		/// OffAIGroupBinding: 'BTBlackboardValueData' in Madden25, Madden26.<br/>
		/// Flags: none in Madden25, Madden26.<br/>
		/// </remarks>
		IBTBlackboardValueData OffAIGroupBinding
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OffAIGroupsToCheckAgainst: 'BtOffenseAIGroup[]' in Madden25, Madden26.<br/>
		/// Flags: none in Madden25, Madden26.<br/>
		/// </remarks>
		IList<BtOffenseAIGroup> OffAIGroupsToCheckAgainst
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
