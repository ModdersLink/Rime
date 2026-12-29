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
	/// MenuItemTransformAndPosition, declared in Genesis.
	/// </summary>
	/// <remarks>
	/// Flags: Blittable | ValueType in Genesis.<br/>
	/// </remarks>
	public interface IMenuItemTransformAndPosition
	{
		/// <remarks>
		/// UIElementTransform: 'UIElementTransform' in Genesis.<br/>
		/// Flags: Blittable in Genesis.<br/>
		/// Default: { Rotation: { x: 0.0, y: 0.0, z: 0.0 }, RotationPivot: { x: 0.5, y: 0.5, z: 0.0 }, Z: 0.0 } in Genesis.<br/>
		/// </remarks>
		IUIElementTransform UIElementTransform
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Offset: 'UIElementOffset' in Genesis.<br/>
		/// Flags: Blittable in Genesis.<br/>
		/// Default: { X: 0.0, Y: 0.0 } in Genesis.<br/>
		/// </remarks>
		IUIElementOffset Offset
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Anchor: 'UIElementAnchor' in Genesis.<br/>
		/// Flags: Blittable in Genesis.<br/>
		/// Default: { X: 0.0, Y: 0.0 } in Genesis.<br/>
		/// </remarks>
		IUIElementAnchor Anchor
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
