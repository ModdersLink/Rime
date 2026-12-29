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
	/// WorldAnchorSoundEntityData, declared in Beyond, Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, Morrison.<br/>
	/// </remarks>
	public interface IWorldAnchorSoundEntityData :
		IEntityData
	{
		/// <remarks>
		/// Position: 'Vec3' in Beyond, Morrison.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Beyond, Morrison.<br/>
		/// Default: { x: 0.0, y: 0.0, z: 0.0 } in Beyond, Morrison.<br/>
		/// </remarks>
		IVec3 Position
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Mapping: 'WorldAnchorSoundMappingAsset' in Beyond, Morrison.<br/>
		/// Flags: none in Beyond, Morrison.<br/>
		/// </remarks>
		IWorldAnchorSoundMappingAsset? Mapping
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
