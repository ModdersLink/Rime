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
	/// BT_CanMoveInStraightLineToTarget, declared in DAI.
	/// </summary>
	/// <remarks>
	/// Flags: Class in DAI.<br/>
	/// </remarks>
	public interface IBT_CanMoveInStraightLineToTarget :
		IBTEvalFunc
	{
		/// <remarks>
		/// Destination: 'TacticsTarget' in DAI.<br/>
		/// Flags: Blittable | LayoutImmutable in DAI.<br/>
		/// Default: 3 in DAI.<br/>
		/// </remarks>
		TacticsTarget Destination
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
