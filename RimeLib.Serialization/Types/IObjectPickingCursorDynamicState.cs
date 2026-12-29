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
	/// ObjectPickingCursorDynamicState, declared in FC25, FC26.
	/// </summary>
	/// <remarks>
	/// Flags: Blittable | ValueType in FC25, FC26.<br/>
	/// </remarks>
	public interface IObjectPickingCursorDynamicState
	{
		/// <remarks>
		/// CursorPosX: 'Float32' in FC25, FC26.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Blittable in FC26.<br/>
		/// Default: 0.0 in FC26.<br/>
		/// </remarks>
		float CursorPosX
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CursorPosY: 'Float32' in FC25, FC26.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Blittable in FC26.<br/>
		/// Default: 0.0 in FC26.<br/>
		/// </remarks>
		float CursorPosY
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FieldFlagChanged0: 'UInt8' in FC25, FC26.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Blittable in FC26.<br/>
		/// Default: 0 in FC26.<br/>
		/// </remarks>
		byte FieldFlagChanged0
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HighlightState: 'ObjectPickingHighlightState' in FC26.<br/>
		/// Flags: Blittable in FC26.<br/>
		/// Default: { HighlightColor: { x: 0.0, y: 0.0, z: 1.0 }, NearColor: { x: 0.6, y: 0.6, z: 0.6 }, BorderColor: { x: 1.0, y: 0.0, z: 0.0 }, CursorOpacity: 0.4, SecondaryId: 0, HighlightId: 0, HighlightType: 0, BorderSize: 2, HighlightOpacity: 0.35, CursorRadius: 0.15 } in FC26.<br/>
		/// </remarks>
		IObjectPickingHighlightState HighlightState
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
