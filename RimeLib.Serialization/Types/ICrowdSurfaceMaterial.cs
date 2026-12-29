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
	/// CrowdSurfaceMaterial, declared in Excalibur, FC25, FC26, Glacier, Madden25, Madden26, Morrison, Pamplona, Roboto, Talladega.
	/// </summary>
	/// <remarks>
	/// Flags: Blittable | ValueType in Excalibur, FC25, FC26, Glacier, Madden25, Madden26, Morrison, Pamplona, Talladega, Blittable | Homogeneous | ValueType in Roboto.<br/>
	/// </remarks>
	public interface ICrowdSurfaceMaterial
	{
		/// <remarks>
		/// MaterialIndex: 'UInt32' in Excalibur, FC25, FC26, Glacier, Madden25, Madden26, Morrison, Pamplona, Roboto, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur, FC25, Madden25, Morrison, Pamplona, Roboto, Talladega, Blittable in FC26, Glacier, Madden26.<br/>
		/// Default: 0 in Excalibur, Glacier, Morrison, Pamplona, Roboto.<br/>
		/// </remarks>
		uint MaterialIndex
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
