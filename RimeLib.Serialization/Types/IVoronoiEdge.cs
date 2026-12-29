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
	/// VoronoiEdge, declared in Casablanca, Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Incom, Madden25, Madden26, Morrison, Walrus.
	/// </summary>
	/// <remarks>
	/// Flags: Blittable | Homogeneous | ValueType in Casablanca, Incom, Walrus, Blittable | ValueType in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26, Morrison.<br/>
	/// </remarks>
	public interface IVoronoiEdge
	{
		/// <summary>
		/// The type of VoronoiEdge.PosBegin, which differs between games.
		/// </summary>
		/// <remarks>
		/// IVec2: 'Vec2' from Casablanca, Incom, Walrus.<br/>
		/// IVec2Simd: 'Vec2Simd' from Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26, Morrison.<br/>
		/// </remarks>
		public union PosBeginUnion(IVec2, IVec2Simd);

		/// <summary>
		/// The type of VoronoiEdge.PosEnd, which differs between games.
		/// </summary>
		/// <remarks>
		/// IVec2: 'Vec2' from Casablanca, Incom, Walrus.<br/>
		/// IVec2Simd: 'Vec2Simd' from Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26, Morrison.<br/>
		/// </remarks>
		public union PosEndUnion(IVec2, IVec2Simd);

		/// <summary>
		/// The type of VoronoiEdge.VecEdge, which differs between games.
		/// </summary>
		/// <remarks>
		/// IVec2: 'Vec2' from Casablanca, Incom, Walrus.<br/>
		/// IVec2Simd: 'Vec2Simd' from Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26, Morrison.<br/>
		/// </remarks>
		public union VecEdgeUnion(IVec2, IVec2Simd);

		/// <summary>
		/// The type of VoronoiEdge.VecEdgeNormal, which differs between games.
		/// </summary>
		/// <remarks>
		/// IVec2: 'Vec2' from Casablanca, Incom, Walrus.<br/>
		/// IVec2Simd: 'Vec2Simd' from Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26, Morrison.<br/>
		/// </remarks>
		public union VecEdgeNormalUnion(IVec2, IVec2Simd);

		/// <remarks>
		/// PosBegin: 'Vec2' in Casablanca, Incom, Walrus, 'Vec2Simd' in Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26, Morrison.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Casablanca, FC25, Incom, Madden25, Morrison, Walrus, Blittable in Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: { x: 0.0, y: 0.0 } in Casablanca, Incom, Morrison, Walrus, { X: 0.0, Y: 0.0 } in Dingo_1.0.32.5, Glacier.<br/>
		/// </remarks>
		PosBeginUnion PosBegin
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PosEnd: 'Vec2' in Casablanca, Incom, Walrus, 'Vec2Simd' in Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26, Morrison.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Casablanca, FC25, Incom, Madden25, Morrison, Walrus, Blittable in Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: { x: 0.0, y: 0.0 } in Casablanca, Incom, Morrison, Walrus, { X: 0.0, Y: 0.0 } in Dingo_1.0.32.5, Glacier.<br/>
		/// </remarks>
		PosEndUnion PosEnd
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// VecEdge: 'Vec2' in Casablanca, Incom, Walrus, 'Vec2Simd' in Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26, Morrison.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Casablanca, FC25, Incom, Madden25, Morrison, Walrus, Blittable in Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: { x: 0.0, y: 0.0 } in Casablanca, Incom, Morrison, Walrus, { X: 0.0, Y: 0.0 } in Dingo_1.0.32.5, Glacier.<br/>
		/// </remarks>
		VecEdgeUnion VecEdge
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// VecEdgeNormal: 'Vec2' in Casablanca, Incom, Walrus, 'Vec2Simd' in Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26, Morrison.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Casablanca, FC25, Incom, Madden25, Morrison, Walrus, Blittable in Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: { x: 0.0, y: 0.0 } in Casablanca, Incom, Morrison, Walrus, { X: 0.0, Y: 0.0 } in Dingo_1.0.32.5, Glacier.<br/>
		/// </remarks>
		VecEdgeNormalUnion VecEdgeNormal
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Length: 'Float32' in Casablanca, Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Incom, Madden25, Madden26, Morrison, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, FC25, Incom, Madden25, Morrison, Walrus, Blittable in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: 0.0 in Casablanca, Dingo, Dingo_1.0.32.5, Glacier, Incom, Morrison, Walrus.<br/>
		/// </remarks>
		float Length
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Triangle: 'Int32' in Casablanca, Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Incom, Madden25, Madden26, Morrison, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, FC25, Incom, Madden25, Morrison, Walrus, Blittable in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: 0 in Casablanca, Dingo, Dingo_1.0.32.5, Glacier, Incom, Morrison, Walrus.<br/>
		/// </remarks>
		int Triangle
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IsDegenerate: 'Boolean' in Casablanca, Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Incom, Madden25, Madden26, Morrison, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, FC25, Incom, Madden25, Morrison, Walrus, Blittable in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: false in Casablanca, Dingo, Dingo_1.0.32.5, Glacier, Incom, Morrison, Walrus.<br/>
		/// </remarks>
		bool IsDegenerate
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x6a975ac1: 'Vec2Simd' in Dingo.<br/>
		/// Flags: Blittable in Dingo.<br/>
		/// Default: { x: 0.0, y: 0.0 } in Dingo.<br/>
		/// </remarks>
		IVec2Simd _field_0x6a975ac1
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x9fc7a4e6: 'Vec2Simd' in Dingo.<br/>
		/// Flags: Blittable in Dingo.<br/>
		/// Default: { x: 0.0, y: 0.0 } in Dingo.<br/>
		/// </remarks>
		IVec2Simd _field_0x9fc7a4e6
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x9b05a902: 'Vec2Simd' in Dingo.<br/>
		/// Flags: Blittable in Dingo.<br/>
		/// Default: { x: 0.0, y: 0.0 } in Dingo.<br/>
		/// </remarks>
		IVec2Simd _field_0x9b05a902
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x0845a1ea: 'Vec2Simd' in Dingo.<br/>
		/// Flags: Blittable in Dingo.<br/>
		/// Default: { x: 0.0, y: 0.0 } in Dingo.<br/>
		/// </remarks>
		IVec2Simd _field_0x0845a1ea
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
