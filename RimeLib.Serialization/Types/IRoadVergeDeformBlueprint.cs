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
	/// RoadVergeDeformBlueprint, declared in Genesis, Havana, Jupiter, NFS12.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Genesis, Havana, Jupiter, NFS12.<br/>
	/// </remarks>
	public interface IRoadVergeDeformBlueprint :
		IBlueprint
	{
		/// <remarks>
		/// Data: 'RoadVergeDeformData' in Genesis, Jupiter, NFS12.<br/>
		/// Flags: none in Genesis, Jupiter, NFS12.<br/>
		/// </remarks>
		IRoadVergeDeformData? Data
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Checksum: 'UInt32' in Genesis, Jupiter, NFS12.<br/>
		/// Flags: Blittable | LayoutImmutable in Genesis, Jupiter, NFS12.<br/>
		/// Default: 0 in Genesis, Jupiter, NFS12.<br/>
		/// </remarks>
		uint Checksum
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
