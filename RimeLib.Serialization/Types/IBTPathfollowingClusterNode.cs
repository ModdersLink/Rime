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
	/// BTPathfollowingClusterNode, declared in Glacier, Kingston.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Glacier, Kingston.<br/>
	/// Default of BTNodeDataWithChildren.SingleChild: true in Glacier, Kingston.<br/>
	/// </remarks>
	public interface IBTPathfollowingClusterNode :
		IBTNodeDataWithChildren
	{
		/// <remarks>
		/// MaxTries: 'Int32' in Glacier, Kingston.<br/>
		/// Flags: Blittable in Glacier, Blittable | LayoutImmutable in Kingston.<br/>
		/// Default: 3 in Glacier, Kingston.<br/>
		/// </remarks>
		int MaxTries
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
