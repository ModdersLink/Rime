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
	/// VegetationTransformSpaceProviderDynamicState, declared in FC26, Glacier, Kingston, Madden25, Madden26.
	/// </summary>
	/// <remarks>
	/// Flags: Blittable | ValueType in FC26, Glacier, Kingston, Madden25, Madden26.<br/>
	/// </remarks>
	public interface IVegetationTransformSpaceProviderDynamicState
	{
		/// <remarks>
		/// WorldTransform: 'LinearTransform' in FC26, Glacier, Kingston, Madden25, Madden26.<br/>
		/// Flags: Blittable in FC26, Glacier, Madden26, Blittable | Homogeneous | LayoutImmutable in Kingston, Madden25.<br/>
		/// Default: { right: { x: 1.0, y: 0.0, z: 0.0 }, up: { x: 0.0, y: 1.0, z: 0.0 }, forward: { x: 0.0, y: 0.0, z: 1.0 }, trans: { x: 0.0, y: 0.0, z: 0.0 } } in FC26, Madden25, Madden26, { Right: { X: 1.0, Y: 0.0, Z: 0.0 }, Up: { X: 0.0, Y: 1.0, Z: 0.0 }, Forward: { X: 0.0, Y: 0.0, Z: 1.0 }, Trans: { X: 0.0, Y: 0.0, Z: 0.0 } } in Glacier, Kingston.<br/>
		/// </remarks>
		ILinearTransform WorldTransform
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

		/// <remarks>
		/// Visible: 'Boolean' in FC26, Glacier, Kingston, Madden25, Madden26.<br/>
		/// Flags: Blittable in FC26, Glacier, Madden26, Blittable | LayoutImmutable in Kingston, Madden25.<br/>
		/// Default: false in FC26, Glacier, Kingston, Madden25, Madden26.<br/>
		/// </remarks>
		bool Visible
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
