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
	/// PitchGridSettings, declared in FC25, FC26.
	/// </summary>
	/// <remarks>
	/// Flags: Class in FC25, FC26.<br/>
	/// </remarks>
	public interface IPitchGridSettings :
		ISystemSettings
	{
		/// <remarks>
		/// Color: 'Vec4' in FC25, FC26.<br/>
		/// Flags: AlwaysPersist | Blittable | Exposed | Homogeneous | LayoutImmutable in FC25, AlwaysPersist | Blittable | Exposed in FC26.<br/>
		/// Default: { x: 0.0, y: 0.25, z: 0.0, w: 0.1 } in FC25, FC26.<br/>
		/// </remarks>
		IVec4 Color
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Enable: 'Boolean' in FC25, FC26.<br/>
		/// Flags: AlwaysPersist | Blittable | Exposed | LayoutImmutable in FC25, AlwaysPersist | Blittable | Exposed in FC26.<br/>
		/// Default: false in FC25, FC26.<br/>
		/// </remarks>
		bool Enable
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// YBase: 'Float32' in FC26.<br/>
		/// Flags: AlwaysPersist | Blittable | Exposed in FC26.<br/>
		/// Default: 0.014 in FC26.<br/>
		/// </remarks>
		float YBase
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
