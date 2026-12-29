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
	/// StreamTopologyPoint, declared in Genesis, NFS12.
	/// </summary>
	/// <remarks>
	/// Flags: Blittable | ValueType in Genesis, ValueType in NFS12.<br/>
	/// </remarks>
	public interface IStreamTopologyPoint
	{
		/// <remarks>
		/// Id: 'UInt32' in Genesis, NFS12.<br/>
		/// Flags: Blittable | LayoutImmutable in Genesis, NFS12.<br/>
		/// Default: 0 in Genesis, NFS12.<br/>
		/// </remarks>
		uint Id
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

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
	}
}
