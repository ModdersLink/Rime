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
	/// BezierSplineDecalDataPoint, declared in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26.
	/// </summary>
	/// <remarks>
	/// Flags: Blittable | ValueType in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26.<br/>
	/// </remarks>
	public interface IBezierSplineDecalDataPoint
	{
		/// <summary>
		/// The type of BezierSplineDecalDataPoint.Action, which differs between games.
		/// </summary>
		/// <remarks>
		/// _type_0xef56c26f: '_type_0xef56c26f' from Dingo.<br/>
		/// _type_0x8e59a685: '_type_0x8e59a685' from Dingo_1.0.32.5.<br/>
		/// </remarks>
		public union ActionUnion(_type_0xef56c26f, _type_0x8e59a685);

		/// <remarks>
		/// _field_0xd7ed1392: 'Vec4' in Dingo.<br/>
		/// Flags: Blittable in Dingo.<br/>
		/// Default: { x: 0.0, y: 0.0, z: 0.0, w: 0.0 } in Dingo.<br/>
		/// </remarks>
		IVec4 _field_0xd7ed1392
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x9b53f8b4: 'Vec4' in Dingo.<br/>
		/// Flags: Blittable in Dingo.<br/>
		/// Default: { x: 0.0, y: 0.0, z: 0.0, w: 0.0 } in Dingo.<br/>
		/// </remarks>
		IVec4 _field_0x9b53f8b4
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Left: 'Float32' in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26, Blittable | LayoutImmutable in FC25, Madden25.<br/>
		/// Default: 0.0 in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// </remarks>
		float Left
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Action: '_type_0xef56c26f' in Dingo, '_type_0x8e59a685' in Dingo_1.0.32.5.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5.<br/>
		/// Default: 1 in Dingo, Dingo_1.0.32.5.<br/>
		/// </remarks>
		ActionUnion Action
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Right: 'Float32' in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26, Blittable | LayoutImmutable in FC25, Madden25.<br/>
		/// Default: 0.0 in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// </remarks>
		float Right
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Lambda: 'Float32' in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26, Blittable | LayoutImmutable in FC25, Madden25.<br/>
		/// Default: 0.0 in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// </remarks>
		float Lambda
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UserMaskLeft: 'Vec4' in Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// Flags: Blittable in Dingo_1.0.32.5, FC26, Glacier, Madden26, Blittable | Homogeneous | LayoutImmutable in FC25, Madden25.<br/>
		/// Default: { X: 0.0, Y: 0.0, Z: 0.0, w: 0.0 } in Dingo_1.0.32.5, Glacier, { x: 0.0, y: 0.0, z: 0.0, w: 0.0 } in FC25, FC26, Madden25, Madden26.<br/>
		/// </remarks>
		IVec4 UserMaskLeft
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UserMaskRight: 'Vec4' in Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// Flags: Blittable in Dingo_1.0.32.5, FC26, Glacier, Madden26, Blittable | Homogeneous | LayoutImmutable in FC25, Madden25.<br/>
		/// Default: { X: 0.0, Y: 0.0, Z: 0.0, w: 0.0 } in Dingo_1.0.32.5, Glacier, { x: 0.0, y: 0.0, z: 0.0, w: 0.0 } in FC25, FC26, Madden25, Madden26.<br/>
		/// </remarks>
		IVec4 UserMaskRight
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// WidthCombine: 'SplineDecalDataPointCombineMode' in FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Madden25, Blittable in FC26, Glacier, Madden26.<br/>
		/// Default: 1 in FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// </remarks>
		SplineDecalDataPointCombineMode WidthCombine
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UserMaskCombine: 'SplineDecalDataPointCombineMode' in FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Madden25, Blittable in FC26, Glacier, Madden26.<br/>
		/// Default: 1 in FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// </remarks>
		SplineDecalDataPointCombineMode UserMaskCombine
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
