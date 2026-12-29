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
	/// AdjustOffensivePlayCallNodeData, declared in Madden26.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Madden26.<br/>
	/// </remarks>
	public interface IAdjustOffensivePlayCallNodeData :
		IFootballTaskNodeData
	{
		/// <remarks>
		/// Adjustments: 'OffPlayCallAdjustment[]' in Madden26.<br/>
		/// Flags: none in Madden26.<br/>
		/// </remarks>
		IList<IOffPlayCallAdjustment> Adjustments
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
