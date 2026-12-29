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
	/// PinchAndRotateGesture, declared in Dingo, Dingo_1.0.32.5, FC26.
	/// </summary>
	/// <remarks>
	/// Flags: Blittable | ValueType in Dingo, Dingo_1.0.32.5, FC26.<br/>
	/// </remarks>
	public interface IPinchAndRotateGesture
	{
		/// <remarks>
		/// _field_0xae619eea: 'LinearTransform' in Dingo.<br/>
		/// Flags: Blittable in Dingo.<br/>
		/// Default: { Right: { x: 1.0, y: 0.0, z: 0.0 }, Up: { x: 0.0, y: 1.0, z: 0.0 }, Forward: { x: 0.0, y: 0.0, z: 1.0 }, Trans: { x: 0.0, y: 0.0, z: 0.0 } } in Dingo.<br/>
		/// </remarks>
		ILinearTransform _field_0xae619eea
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0xb8b1cef9: 'LinearTransform' in Dingo.<br/>
		/// Flags: Blittable in Dingo.<br/>
		/// Default: { Right: { x: 1.0, y: 0.0, z: 0.0 }, Up: { x: 0.0, y: 1.0, z: 0.0 }, Forward: { x: 0.0, y: 0.0, z: 1.0 }, Trans: { x: 0.0, y: 0.0, z: 0.0 } } in Dingo.<br/>
		/// </remarks>
		ILinearTransform _field_0xb8b1cef9
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SourceEntity: 'EcsEntityHandle' in Dingo, Dingo_1.0.32.5, FC26.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5, FC26.<br/>
		/// Default: { State: 0 } in Dingo, Dingo_1.0.32.5, FC26.<br/>
		/// </remarks>
		IEcsEntityHandle SourceEntity
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Pivot: 'Vec2' in Dingo, Dingo_1.0.32.5, FC26.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5, FC26.<br/>
		/// Default: { x: 0.0, y: 0.0 } in Dingo, FC26, { X: 0.0, Y: 0.0 } in Dingo_1.0.32.5.<br/>
		/// </remarks>
		IVec2 Pivot
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// GestureState: 'GestureState' in Dingo, Dingo_1.0.32.5, FC26.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5, FC26.<br/>
		/// Default: 0 in Dingo, Dingo_1.0.32.5, FC26.<br/>
		/// </remarks>
		GestureState GestureState
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PlayerId: 'LocalPlayerId' in Dingo, Dingo_1.0.32.5, FC26.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5, FC26.<br/>
		/// Default: 0 in Dingo, Dingo_1.0.32.5, FC26.<br/>
		/// </remarks>
		LocalPlayerId PlayerId
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// StartTransform: 'LinearTransform' in Dingo_1.0.32.5, FC26.<br/>
		/// Flags: Blittable in Dingo_1.0.32.5, FC26.<br/>
		/// Default: { Right: { X: 1.0, Y: 0.0, Z: 0.0 }, Up: { X: 0.0, Y: 1.0, Z: 0.0 }, Forward: { X: 0.0, Y: 0.0, Z: 1.0 }, Trans: { X: 0.0, Y: 0.0, Z: 0.0 } } in Dingo_1.0.32.5, { right: { x: 1.0, y: 0.0, z: 0.0 }, up: { x: 0.0, y: 1.0, z: 0.0 }, forward: { x: 0.0, y: 0.0, z: 1.0 }, trans: { x: 0.0, y: 0.0, z: 0.0 } } in FC26.<br/>
		/// </remarks>
		ILinearTransform StartTransform
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CurrentTransform: 'LinearTransform' in Dingo_1.0.32.5, FC26.<br/>
		/// Flags: Blittable in Dingo_1.0.32.5, FC26.<br/>
		/// Default: { Right: { X: 1.0, Y: 0.0, Z: 0.0 }, Up: { X: 0.0, Y: 1.0, Z: 0.0 }, Forward: { X: 0.0, Y: 0.0, Z: 1.0 }, Trans: { X: 0.0, Y: 0.0, Z: 0.0 } } in Dingo_1.0.32.5, { right: { x: 1.0, y: 0.0, z: 0.0 }, up: { x: 0.0, y: 1.0, z: 0.0 }, forward: { x: 0.0, y: 0.0, z: 1.0 }, trans: { x: 0.0, y: 0.0, z: 0.0 } } in FC26.<br/>
		/// </remarks>
		ILinearTransform CurrentTransform
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
