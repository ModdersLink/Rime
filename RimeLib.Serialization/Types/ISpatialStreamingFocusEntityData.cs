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
	/// SpatialStreamingFocusEntityData, declared in Genesis, NFS12.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Genesis, NFS12.<br/>
	/// </remarks>
	public interface ISpatialStreamingFocusEntityData :
		IGameComponentEntityData,
		IGameEntityData
	{
		/// <remarks>
		/// IsResettable: 'Boolean' in Genesis, NFS12.<br/>
		/// Flags: Blittable | LayoutImmutable in Genesis, NFS12.<br/>
		/// Default: true in Genesis, NFS12.<br/>
		/// </remarks>
		bool IsResettable
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
