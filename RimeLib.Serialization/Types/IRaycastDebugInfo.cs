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
	/// RaycastDebugInfo, declared in Pamplona.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Pamplona.<br/>
	/// </remarks>
	public interface IRaycastDebugInfo
	{
		/// <remarks>
		/// RayCasts: 'RaycastInstanceDebugInfo[]' in Pamplona.<br/>
		/// Flags: none in Pamplona.<br/>
		/// </remarks>
		IList<IRaycastInstanceDebugInfo> RayCasts
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BoxOverlaps: 'BoxOverlapInstanceDebugInfo[]' in Pamplona.<br/>
		/// Flags: none in Pamplona.<br/>
		/// </remarks>
		IList<IBoxOverlapInstanceDebugInfo> BoxOverlaps
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SphereOverlaps: 'SphereOverlapInstanceDebugInfo[]' in Pamplona.<br/>
		/// Flags: none in Pamplona.<br/>
		/// </remarks>
		IList<ISphereOverlapInstanceDebugInfo> SphereOverlaps
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
