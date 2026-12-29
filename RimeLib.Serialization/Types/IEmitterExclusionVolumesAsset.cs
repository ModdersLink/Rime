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
	/// EmitterExclusionVolumesAsset, declared in Contact, Incom, Walrus.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Contact, Incom, Walrus.<br/>
	/// </remarks>
	public interface IEmitterExclusionVolumesAsset :
		IEmitterExclusionVolumesBaseAsset
	{
		/// <remarks>
		/// ExclusionVolumesCount: 'UInt32' in Contact, Incom, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact, Incom, Walrus.<br/>
		/// Default: 0 in Contact, Incom, Walrus.<br/>
		/// </remarks>
		uint ExclusionVolumesCount
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ExclusionVolumes: 'EmitterExclusionVolume[]' in Contact, Incom, Walrus.<br/>
		/// Flags: none in Contact, Incom, Walrus.<br/>
		/// </remarks>
		IList<IEmitterExclusionVolume> ExclusionVolumes
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ExclusionVolumeBoundingSpheres: 'EmitterExclusionVolumeBoundingSphereSoA[]' in Contact, Incom, Walrus.<br/>
		/// Flags: none in Contact, Incom, Walrus.<br/>
		/// </remarks>
		IList<IEmitterExclusionVolumeBoundingSphereSoA> ExclusionVolumeBoundingSpheres
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
