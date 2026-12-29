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
	/// PackagingRule, declared in NFS12, Venice.
	/// </summary>
	/// <remarks>
	/// Flags: Class in NFS12, Venice.<br/>
	/// </remarks>
	public interface IPackagingRule :
		IAsset
	{
		/// <remarks>
		/// DebugColor: 'Vec3' in NFS12, Venice.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in NFS12, Venice.<br/>
		/// Default: { x: 0.0, y: 0.0, z: 0.0 } in NFS12, Venice.<br/>
		/// </remarks>
		IVec3 DebugColor
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CanTargetSelf: 'Boolean' in NFS12, Venice.<br/>
		/// Flags: Blittable | LayoutImmutable in NFS12, Venice.<br/>
		/// Default: false in NFS12, Venice.<br/>
		/// </remarks>
		bool CanTargetSelf
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
