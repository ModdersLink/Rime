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
	/// RoadLocatorOrientationEntityData, declared in Genesis, Havana, Jupiter, NFS12.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Genesis, Havana, Jupiter, NFS12.<br/>
	/// </remarks>
	public interface IRoadLocatorOrientationEntityData :
		IEntityData
	{
		/// <remarks>
		/// Rotation: 'ERoadLocatorRotation' in Genesis, Havana, Jupiter, NFS12.<br/>
		/// Flags: Blittable | LayoutImmutable in Genesis, Havana, Jupiter, none in NFS12.<br/>
		/// Default: 1 in Genesis, Havana, Jupiter, NFS12.<br/>
		/// </remarks>
		ERoadLocatorRotation Rotation
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Translation: 'ERoadLocatorTranslation' in Genesis, Havana, Jupiter, NFS12.<br/>
		/// Flags: Blittable | LayoutImmutable in Genesis, Havana, Jupiter, none in NFS12.<br/>
		/// Default: 0 in Genesis, Havana, Jupiter, NFS12.<br/>
		/// </remarks>
		ERoadLocatorTranslation Translation
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
