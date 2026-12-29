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
	/// CheckBlockingSchemeNodeData, declared in Madden26.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Madden26.<br/>
	/// </remarks>
	public interface ICheckBlockingSchemeNodeData :
		IFootballAttributeNodeData
	{
		/// <remarks>
		/// BlockingSchemes: 'BTBlockingScheme[]' in Madden26.<br/>
		/// Flags: none in Madden26.<br/>
		/// </remarks>
		IList<BTBlockingScheme> BlockingSchemes
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
