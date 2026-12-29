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
	/// CurveTransformEntityData, declared in DAI, NFS12.
	/// </summary>
	/// <remarks>
	/// Flags: Class in DAI, NFS12.<br/>
	/// </remarks>
	public interface ICurveTransformEntityData :
		IEntityData
	{
		/// <remarks>
		/// Realm: 'Realm' in DAI, NFS12.<br/>
		/// Flags: Blittable | LayoutImmutable in DAI, none in NFS12.<br/>
		/// Default: 1 in DAI, 0 in NFS12.<br/>
		/// </remarks>
		Realm Realm
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ReactionCurve: 'Vec3[]' in DAI, NFS12.<br/>
		/// Flags: none in DAI, NFS12.<br/>
		/// </remarks>
		IList<IVec3> ReactionCurve
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// In: 'Float32' in DAI, NFS12.<br/>
		/// Flags: Blittable | LayoutImmutable in DAI, NFS12.<br/>
		/// Default: 0.0 in DAI, NFS12.<br/>
		/// </remarks>
		float In
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
