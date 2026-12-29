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
	/// CCWorldOverloadData, declared in FC25, FC26.
	/// </summary>
	/// <remarks>
	/// Flags: Blittable | ValueType in FC25, FC26.<br/>
	/// </remarks>
	public interface ICCWorldOverloadData
	{
		/// <remarks>
		/// OffsetData: 'CCOffsetData' in FC25, FC26.<br/>
		/// Flags: Blittable in FC25, FC26.<br/>
		/// Default: { PositionOffset: { x: 0.0, y: 0.0, z: 0.0 }, FocusOffset: { x: 0.0, y: 0.0, z: 0.0 }, TiltOffset: 0.0, LensAngleOffset: 0.0, MirrorW: false, MirrorL: false } in FC25, { PositionOffset: { x: 0.0, y: 0.0, z: 0.0 }, FocusOffset: { x: 0.0, y: 0.0, z: 0.0 }, FarClipOffset: 0.0, LensAngleOffset: 0.0, TiltOffset: 0.0, NearClipOffset: 0.0, MirrorL: false, MirrorW: false } in FC26.<br/>
		/// </remarks>
		ICCOffsetData OffsetData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// WorldId: 'Int32' in FC25, FC26.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Blittable in FC26.<br/>
		/// Default: -1 in FC25, FC26.<br/>
		/// </remarks>
		int WorldId
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
