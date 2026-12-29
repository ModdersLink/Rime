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
	/// VoronoiTriangle, declared in Casablanca, Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Incom, Madden25, Madden26, Morrison, Walrus.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Casablanca, Incom, Morrison, Walrus, Blittable | ValueType in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26.<br/>
	/// </remarks>
	public interface IVoronoiTriangle
	{
		/// <summary>
		/// The type of VoronoiTriangle.PosVerts, which differs between games.
		/// </summary>
		/// <remarks>
		/// IList&lt;IVec2&gt;: 'Vec2[]' from Casablanca, Incom, Walrus.<br/>
		/// IList&lt;IVec2Simd&gt;: 'Vec2Simd[]' from Morrison.<br/>
		/// </remarks>
		public union PosVertsUnion(IList<IVec2>, IList<IVec2Simd>);

		/// <summary>
		/// The type of VoronoiTriangle.VecEdgeNormal, which differs between games.
		/// </summary>
		/// <remarks>
		/// IList&lt;IVec2&gt;: 'Vec2[]' from Casablanca, Incom, Walrus.<br/>
		/// IList&lt;IVec2Simd&gt;: 'Vec2Simd[]' from Morrison.<br/>
		/// </remarks>
		public union VecEdgeNormalUnion(IList<IVec2>, IList<IVec2Simd>);

		/// <remarks>
		/// PosVerts: 'Vec2[]' in Casablanca, Incom, Walrus, 'Vec2Simd[]' in Morrison.<br/>
		/// Flags: none in Casablanca, Incom, Morrison, Walrus.<br/>
		/// </remarks>
		PosVertsUnion PosVerts
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// VecEdgeNormal: 'Vec2[]' in Casablanca, Incom, Walrus, 'Vec2Simd[]' in Morrison.<br/>
		/// Flags: none in Casablanca, Incom, Morrison, Walrus.<br/>
		/// </remarks>
		VecEdgeNormalUnion VecEdgeNormal
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// V: 'Int32[]' in Casablanca, Incom, Morrison, Walrus.<br/>
		/// Flags: none in Casablanca, Incom, Morrison, Walrus.<br/>
		/// </remarks>
		IList<int> V
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Area: 'Float32' in Casablanca, Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Incom, Madden25, Madden26, Morrison, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, FC25, Incom, Madden25, Morrison, Walrus, Blittable in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: 0.0 in Casablanca, Dingo, Dingo_1.0.32.5, Glacier, Incom, Morrison, Walrus.<br/>
		/// </remarks>
		float Area
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AreaInv: 'Float32' in Casablanca, Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Incom, Madden25, Madden26, Morrison, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, FC25, Incom, Madden25, Morrison, Walrus, Blittable in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: 0.0 in Casablanca, Dingo, Dingo_1.0.32.5, Glacier, Incom, Morrison, Walrus.<br/>
		/// </remarks>
		float AreaInv
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0xd27f0eef: 'Vec2Simd' in Dingo.<br/>
		/// Flags: Blittable in Dingo.<br/>
		/// Default: { x: 0.0, y: 0.0 } in Dingo.<br/>
		/// </remarks>
		IVec2Simd _field_0xd27f0eef
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x8562fd6b: 'Vec2Simd' in Dingo.<br/>
		/// Flags: Blittable in Dingo.<br/>
		/// Default: { x: 0.0, y: 0.0 } in Dingo.<br/>
		/// </remarks>
		IVec2Simd _field_0x8562fd6b
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x15c8f948: 'Vec2Simd' in Dingo.<br/>
		/// Flags: Blittable in Dingo.<br/>
		/// Default: { x: 0.0, y: 0.0 } in Dingo.<br/>
		/// </remarks>
		IVec2Simd _field_0x15c8f948
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x6d889066: 'Vec2Simd' in Dingo.<br/>
		/// Flags: Blittable in Dingo.<br/>
		/// Default: { x: 0.0, y: 0.0 } in Dingo.<br/>
		/// </remarks>
		IVec2Simd _field_0x6d889066
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x1e69ed4b: 'Vec2Simd' in Dingo.<br/>
		/// Flags: Blittable in Dingo.<br/>
		/// Default: { x: 0.0, y: 0.0 } in Dingo.<br/>
		/// </remarks>
		IVec2Simd _field_0x1e69ed4b
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x136d19f3: 'Vec2Simd' in Dingo.<br/>
		/// Flags: Blittable in Dingo.<br/>
		/// Default: { x: 0.0, y: 0.0 } in Dingo.<br/>
		/// </remarks>
		IVec2Simd _field_0x136d19f3
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0xeadd9132: 'Int32' in Dingo.<br/>
		/// Flags: Blittable in Dingo.<br/>
		/// Default: 0 in Dingo.<br/>
		/// </remarks>
		int _field_0xeadd9132
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x8bc19cda: 'Int32' in Dingo.<br/>
		/// Flags: Blittable in Dingo.<br/>
		/// Default: 0 in Dingo.<br/>
		/// </remarks>
		int _field_0x8bc19cda
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x336f3411: 'Int32' in Dingo.<br/>
		/// Flags: Blittable in Dingo.<br/>
		/// Default: 0 in Dingo.<br/>
		/// </remarks>
		int _field_0x336f3411
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PosVerts_X000: 'Vec2Simd' in Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// Flags: Blittable in Dingo_1.0.32.5, FC26, Glacier, Madden26, Blittable | Homogeneous | LayoutImmutable in FC25, Madden25.<br/>
		/// Default: { X: 0.0, Y: 0.0 } in Dingo_1.0.32.5, Glacier.<br/>
		/// </remarks>
		IVec2Simd PosVerts_X000
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PosVerts_X001: 'Vec2Simd' in Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// Flags: Blittable in Dingo_1.0.32.5, FC26, Glacier, Madden26, Blittable | Homogeneous | LayoutImmutable in FC25, Madden25.<br/>
		/// Default: { X: 0.0, Y: 0.0 } in Dingo_1.0.32.5, Glacier.<br/>
		/// </remarks>
		IVec2Simd PosVerts_X001
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PosVerts_X002: 'Vec2Simd' in Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// Flags: Blittable in Dingo_1.0.32.5, FC26, Glacier, Madden26, Blittable | Homogeneous | LayoutImmutable in FC25, Madden25.<br/>
		/// Default: { X: 0.0, Y: 0.0 } in Dingo_1.0.32.5, Glacier.<br/>
		/// </remarks>
		IVec2Simd PosVerts_X002
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// VecEdgeNormal_X000: 'Vec2Simd' in Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// Flags: Blittable in Dingo_1.0.32.5, FC26, Glacier, Madden26, Blittable | Homogeneous | LayoutImmutable in FC25, Madden25.<br/>
		/// Default: { X: 0.0, Y: 0.0 } in Dingo_1.0.32.5, Glacier.<br/>
		/// </remarks>
		IVec2Simd VecEdgeNormal_X000
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// VecEdgeNormal_X001: 'Vec2Simd' in Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// Flags: Blittable in Dingo_1.0.32.5, FC26, Glacier, Madden26, Blittable | Homogeneous | LayoutImmutable in FC25, Madden25.<br/>
		/// Default: { X: 0.0, Y: 0.0 } in Dingo_1.0.32.5, Glacier.<br/>
		/// </remarks>
		IVec2Simd VecEdgeNormal_X001
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// VecEdgeNormal_X002: 'Vec2Simd' in Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// Flags: Blittable in Dingo_1.0.32.5, FC26, Glacier, Madden26, Blittable | Homogeneous | LayoutImmutable in FC25, Madden25.<br/>
		/// Default: { X: 0.0, Y: 0.0 } in Dingo_1.0.32.5, Glacier.<br/>
		/// </remarks>
		IVec2Simd VecEdgeNormal_X002
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// V_X000: 'Int32' in Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// Flags: Blittable in Dingo_1.0.32.5, FC26, Glacier, Madden26, Blittable | LayoutImmutable in FC25, Madden25.<br/>
		/// Default: 0 in Dingo_1.0.32.5, Glacier.<br/>
		/// </remarks>
		int V_X000
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// V_X001: 'Int32' in Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// Flags: Blittable in Dingo_1.0.32.5, FC26, Glacier, Madden26, Blittable | LayoutImmutable in FC25, Madden25.<br/>
		/// Default: 0 in Dingo_1.0.32.5, Glacier.<br/>
		/// </remarks>
		int V_X001
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// V_X002: 'Int32' in Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// Flags: Blittable in Dingo_1.0.32.5, FC26, Glacier, Madden26, Blittable | LayoutImmutable in FC25, Madden25.<br/>
		/// Default: 0 in Dingo_1.0.32.5, Glacier.<br/>
		/// </remarks>
		int V_X002
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
