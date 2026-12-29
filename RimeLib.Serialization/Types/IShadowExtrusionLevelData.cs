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
	/// ShadowExtrusionLevelData, declared in Pamplona.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Pamplona.<br/>
	/// </remarks>
	public interface IShadowExtrusionLevelData :
		IGameObjectData
	{
		/// <remarks>
		/// ExtrusionDirDeltas: 'Float32[]' in Pamplona.<br/>
		/// Flags: none in Pamplona.<br/>
		/// </remarks>
		IList<float> ExtrusionDirDeltas
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RefExtrusionDir: 'Vec3' in Pamplona.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Pamplona.<br/>
		/// Default: { x: 0.0, y: 1.0, z: 0.0 } in Pamplona.<br/>
		/// </remarks>
		IVec3 RefExtrusionDir
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
