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
	/// VegetationTransformSpaceProviderStaticState, declared in FC26, Glacier, Kingston, Madden25, Madden26.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in FC26, Glacier, Kingston, Madden25, Madden26.<br/>
	/// </remarks>
	public interface IVegetationTransformSpaceProviderStaticState
	{
		/// <remarks>
		/// JointSoftness: 'Vec4' in FC26, Glacier, Kingston, Madden25, Madden26.<br/>
		/// Flags: Blittable in FC26, Glacier, Madden26, Blittable | Homogeneous | LayoutImmutable in Kingston, Madden25.<br/>
		/// Default: { x: 0.0, y: 0.0, z: 0.0, w: 0.0 } in FC26, Madden25, Madden26, { X: 0.0, Y: 0.0, Z: 0.0, w: 0.0 } in Glacier, Kingston.<br/>
		/// </remarks>
		IVec4 JointSoftness
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// JointHierarchy: 'Int32[]' in FC26, Glacier, Kingston, Madden25, Madden26.<br/>
		/// Flags: none in FC26, Glacier, Kingston, Madden25, Madden26.<br/>
		/// </remarks>
		IList<int> JointHierarchy
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// JointObjectSpaceTransforms: 'LinearTransform[]' in FC26, Glacier, Kingston, Madden25, Madden26.<br/>
		/// Flags: none in FC26, Glacier, Kingston, Madden25, Madden26.<br/>
		/// </remarks>
		IList<ILinearTransform> JointObjectSpaceTransforms
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FieldFlagChanged0: 'UInt8' in FC26, Glacier, Kingston, Madden25, Madden26.<br/>
		/// Flags: Blittable in FC26, Glacier, Madden26, Blittable | LayoutImmutable in Kingston, Madden25.<br/>
		/// Default: 0 in FC26, Glacier, Kingston, Madden25, Madden26.<br/>
		/// </remarks>
		byte FieldFlagChanged0
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
