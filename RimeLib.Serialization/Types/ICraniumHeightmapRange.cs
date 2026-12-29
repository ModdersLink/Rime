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
	/// CraniumHeightmapRange, declared in FC25, FC26.
	/// </summary>
	/// <remarks>
	/// Flags: Blittable | ValueType in FC25, FC26.<br/>
	/// </remarks>
	public interface ICraniumHeightmapRange
	{
		/// <remarks>
		/// Extrusion: 'CraniumExtrusionRange' in FC25, FC26.<br/>
		/// Flags: Blittable in FC25, FC26.<br/>
		/// Default: { ExtrusionMin: -1.0, ExtrusionMax: 1.0 } in FC25, FC26.<br/>
		/// </remarks>
		ICraniumExtrusionRange Extrusion
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TexelOffset: 'CraniumTexelOffsetRange' in FC25, FC26.<br/>
		/// Flags: Blittable in FC25, FC26.<br/>
		/// Default: { TexelOffsetMin: -8.0, TexelOffsetMax: 8.0 } in FC25, FC26.<br/>
		/// </remarks>
		ICraniumTexelOffsetRange TexelOffset
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
