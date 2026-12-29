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
	/// CheckDefensiveFrontTypeNodeData, declared in Madden26.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Madden26.<br/>
	/// </remarks>
	public interface ICheckDefensiveFrontTypeNodeData :
		IFootballAttributeNodeData
	{
		/// <remarks>
		/// DefFrontTypeBinding: 'BTBlackboardVarBindingData' in Madden26.<br/>
		/// Flags: none in Madden26.<br/>
		/// </remarks>
		IBTBlackboardVarBindingData DefFrontTypeBinding
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DefFrontTypesToCheckAgainst: 'DefFrontType[]' in Madden26.<br/>
		/// Flags: none in Madden26.<br/>
		/// </remarks>
		IList<DefFrontType> DefFrontTypesToCheckAgainst
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
