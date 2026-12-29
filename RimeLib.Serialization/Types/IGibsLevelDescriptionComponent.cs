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
	/// GibsLevelDescriptionComponent, declared in Dingo, Dingo_1.0.32.5, FC26, Glacier.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Dingo, Dingo_1.0.32.5, FC26, Glacier.<br/>
	/// </remarks>
	public interface IGibsLevelDescriptionComponent :
		ILevelDescriptionComponent
	{
		/// <remarks>
		/// ClipmapLevelCount: 'UInt32' in Dingo, Dingo_1.0.32.5, FC26, Glacier.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5, FC26, Glacier.<br/>
		/// Default: 0 in Dingo, Dingo_1.0.32.5, FC26, Glacier.<br/>
		/// </remarks>
		uint ClipmapLevelCount
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ProbeResolution: 'Vec3' in Dingo, Dingo_1.0.32.5, FC26, Glacier.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5, FC26, Glacier.<br/>
		/// Default: { x: 0.0, y: 0.0, z: 0.0 } in Dingo, FC26, { X: 0.0, Y: 0.0, Z: 0.0 } in Dingo_1.0.32.5, Glacier.<br/>
		/// </remarks>
		IVec3 ProbeResolution
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
