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
	/// RegularSocketObjectData, declared in MOHW, NFS12, Venice.
	/// </summary>
	/// <remarks>
	/// Flags: Class in MOHW, NFS12, Venice.<br/>
	/// </remarks>
	public interface IRegularSocketObjectData :
		ISocketObjectData
	{
		/// <remarks>
		/// Transform: 'LinearTransform' in MOHW, NFS12, Venice.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in MOHW, NFS12, Venice.<br/>
		/// Default: { right: { x: 1.0, y: 0.0, z: 0.0 }, up: { x: 0.0, y: 1.0, z: 0.0 }, forward: { x: 0.0, y: 0.0, z: 1.0 }, trans: { x: 0.0, y: 0.0, z: 0.0 } } in NFS12, Venice.<br/>
		/// </remarks>
		ILinearTransform Transform
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Mesh3pTransforms: 'LinearTransform[]' in MOHW, NFS12, Venice.<br/>
		/// Flags: none in MOHW, NFS12, Venice.<br/>
		/// </remarks>
		IList<ILinearTransform> Mesh3pTransforms
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
