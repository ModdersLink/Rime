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
	/// SixAxisSpheroidAsset, declared in FC25, FC26, Glacier, Madden25, Madden26, Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: Class in FC25, FC26, Glacier, Madden25, Madden26, Morrison.<br/>
	/// </remarks>
	public interface ISixAxisSpheroidAsset :
		IAntAsset
	{
		/// <remarks>
		/// Spheroid: 'SixAxisScaledSpheroid' in FC25, FC26, Glacier, Madden25, Madden26, Morrison.<br/>
		/// Flags: Blittable in FC25, FC26, Glacier, Madden25, Madden26, Morrison.<br/>
		/// Default: { PosXScale: 1.0, NegXScale: 1.0, PosYScale: 1.0, NegYScale: 1.0, PosZScale: 1.0, NegZScale: 1.0 } in FC25, FC26, Glacier, Madden25, Madden26, Morrison.<br/>
		/// </remarks>
		ISixAxisScaledSpheroid Spheroid
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
