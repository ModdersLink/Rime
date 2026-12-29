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
	/// PathfindingDebugInfo, declared in Pamplona.
	/// </summary>
	/// <remarks>
	/// Flags: Blittable | ValueType in Pamplona.<br/>
	/// </remarks>
	public interface IPathfindingDebugInfo
	{
		/// <remarks>
		/// LastRequest: 'PathfindingRequestDebugInfo' in Pamplona.<br/>
		/// Flags: Blittable in Pamplona.<br/>
		/// Default: { Start: { x: 0.0, y: 0.0, z: 0.0 }, Goal: { x: 0.0, y: 0.0, z: 0.0 } } in Pamplona.<br/>
		/// </remarks>
		IPathfindingRequestDebugInfo LastRequest
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
