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
	/// SwipeGestureHandlerEntityData, declared in Dingo, Dingo_1.0.32.5, FC25, FC26, Madden25, Madden26.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Dingo, Dingo_1.0.32.5, FC25, FC26, Madden25, Madden26.<br/>
	/// </remarks>
	public interface ISwipeGestureHandlerEntityData :
		IUITouchHandlerEntityData
	{
		/// <remarks>
		/// CustomSwipeDirection: 'Vec2' in Dingo, Dingo_1.0.32.5, FC25, FC26, Madden25, Madden26.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5, FC26, Madden26, Blittable | Homogeneous | LayoutImmutable in FC25, Madden25.<br/>
		/// Default: { x: 0.0, y: 0.0 } in Dingo, FC25, FC26, Madden25, { X: 0.0, Y: 0.0 } in Dingo_1.0.32.5.<br/>
		/// </remarks>
		IVec2 CustomSwipeDirection
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SwipeDirection: 'SwipeGestureDirection' in Dingo, Dingo_1.0.32.5, FC25, FC26, Madden25, Madden26.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5, FC26, Madden26, Blittable | LayoutImmutable in FC25, Madden25.<br/>
		/// Default: 0 in Dingo, Dingo_1.0.32.5, FC25, FC26, Madden25.<br/>
		/// </remarks>
		SwipeGestureDirection SwipeDirection
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MinSwipeLength: 'Float32' in Dingo, Dingo_1.0.32.5, FC25, FC26, Madden25, Madden26.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5, FC26, Madden26, Blittable | LayoutImmutable in FC25, Madden25.<br/>
		/// Default: 0.0 in Dingo, Dingo_1.0.32.5, FC25, FC26, Madden25.<br/>
		/// </remarks>
		float MinSwipeLength
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UseLocalMinSwipeLength: 'Boolean' in Dingo, Dingo_1.0.32.5, FC25, FC26, Madden25, Madden26.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5, FC26, Madden26, Blittable | LayoutImmutable in FC25, Madden25.<br/>
		/// Default: false in Dingo, Dingo_1.0.32.5, FC25, FC26, Madden25.<br/>
		/// </remarks>
		bool UseLocalMinSwipeLength
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
