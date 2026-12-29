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
	/// BlendSpaceAsset, declared in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26, Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26, Morrison.<br/>
	/// </remarks>
	public interface IBlendSpaceAsset :
		IControllerAsset
	{
		/// <remarks>
		/// VoronoiDiagram: 'VoronoiDiagram' in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26, Morrison.<br/>
		/// Flags: none in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26, Morrison.<br/>
		/// Default: { _field_0xf3915f09: { x: 0.0, y: 0.0 }, _field_0x0510b67a: { x: 0.0, y: 0.0 }, _field_0x028c487c: { x: 0.0, y: 0.0 }, Items: null, Triangles: null, Edges: null, GridItems: null, _field_0x27fe407f: 0.0, _field_0x6765c9bb: 0.0, Rows: 0, Columns: 0, GridMode: 1 } in Dingo, { PosMin: { X: 0.0, Y: 0.0 }, PosMax: { X: 0.0, Y: 0.0 }, PosCentroid: { X: 0.0, Y: 0.0 }, Items: null, Triangles: null, Edges: null, GridItems: null, XGridStep: 0.0, YGridStep: 0.0, Rows: 0, Columns: 0, GridMode: 1 } in Dingo_1.0.32.5, Glacier, { PosMin: { x: 0.0, y: 0.0 }, PosMax: { x: 0.0, y: 0.0 }, PosCentroid: { x: 0.0, y: 0.0 }, Items: null, Triangles: null, Edges: null, GridItems: null, XGridStep: 0.0, YGridStep: 0.0, Rows: 0, Columns: 0, GridMode: 1 } in FC25, FC26, Madden25, Madden26, Morrison.<br/>
		/// </remarks>
		IVoronoiDiagram VoronoiDiagram
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ValueType: 'BlendValueType' in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26, Morrison.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26, Blittable | LayoutImmutable in FC25, Madden25, Morrison.<br/>
		/// Default: 0 in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26, Morrison.<br/>
		/// </remarks>
		BlendValueType ValueType
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BlendMode: 'BlendSpaceBlendMode' in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26, Morrison.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26, Blittable | LayoutImmutable in FC25, Madden25, Morrison.<br/>
		/// Default: 0 in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26, Morrison.<br/>
		/// </remarks>
		BlendSpaceBlendMode BlendMode
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ClipMode: 'BlendSpaceClipMode' in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26, Morrison.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26, Blittable | LayoutImmutable in FC25, Madden25, Morrison.<br/>
		/// Default: 0 in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26, Morrison.<br/>
		/// </remarks>
		BlendSpaceClipMode ClipMode
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SnapTolerance: 'Float32' in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26, Morrison.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26, Blittable | LayoutImmutable in FC25, Madden25, Morrison.<br/>
		/// Default: 0.0 in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26, Morrison.<br/>
		/// </remarks>
		float SnapTolerance
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
