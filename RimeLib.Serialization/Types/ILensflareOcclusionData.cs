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
	/// LensflareOcclusionData, declared in FC25, FC26, Madden25, Madden26.
	/// </summary>
	/// <remarks>
	/// Flags: Blittable | Homogeneous | LayoutImmutable | ValueType in FC25, Madden25, Blittable | ValueType in FC26, Madden26.<br/>
	/// </remarks>
	public interface ILensflareOcclusionData
	{
		/// <remarks>
		/// pos: 'Float3' in FC25, FC26, Madden25, Madden26.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in FC25, Madden25, Blittable in FC26, Madden26.<br/>
		/// Default: { x: 0.0, y: 0.0, z: 0.0 } in FC26, Madden25, Madden26.<br/>
		/// </remarks>
		IFloat3 pos
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// packedSizeAndBiasAndScreenClip: 'UInt32' in FC25, FC26, Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Madden25, Blittable in FC26, Madden26.<br/>
		/// Default: 0 in FC26, Madden25, Madden26.<br/>
		/// </remarks>
		uint packedSizeAndBiasAndScreenClip
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
