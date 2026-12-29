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
	/// StreamerFocusInfo, declared in Genesis, NFS12.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Genesis, NFS12.<br/>
	/// </remarks>
	public interface IStreamerFocusInfo :
		IDataContainer
	{
		/// <remarks>
		/// Position: 'Vec2' in Genesis, NFS12.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Genesis, NFS12.<br/>
		/// Default: { x: 0.0, y: 0.0 } in Genesis, NFS12.<br/>
		/// </remarks>
		IVec2 Position
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Direction: 'Vec2' in Genesis, NFS12.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Genesis, NFS12.<br/>
		/// Default: { x: 0.0, y: 0.0 } in Genesis, NFS12.<br/>
		/// </remarks>
		IVec2 Direction
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Speed: 'Float32' in Genesis, NFS12.<br/>
		/// Flags: Blittable | LayoutImmutable in Genesis, NFS12.<br/>
		/// Default: 0.0 in Genesis, NFS12.<br/>
		/// </remarks>
		float Speed
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IsLookAhead: 'Boolean' in Genesis, NFS12.<br/>
		/// Flags: Blittable | LayoutImmutable in Genesis, NFS12.<br/>
		/// Default: false in Genesis, NFS12.<br/>
		/// </remarks>
		bool IsLookAhead
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
