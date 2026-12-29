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
	/// UIDDOSCircleLayer, declared in Havana.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Havana.<br/>
	/// </remarks>
	public interface IUIDDOSCircleLayer
	{
		/// <remarks>
		/// DistortionParams: 'UIDDOSDistortionParams' in Havana.<br/>
		/// Flags: Blittable in Havana.<br/>
		/// Default: { MinScale: { x: 0.0, y: 0.0 }, MaxScale: { x: 0.0, y: 0.0 }, MinOffset: { x: 0.0, y: 0.0 }, MaxOffset: { x: 0.0, y: 0.0 }, MinAlpha: 0.0, MaxAlpha: 0.0 } in Havana.<br/>
		/// </remarks>
		IUIDDOSDistortionParams DistortionParams
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LineStyle: 'UIMinimapLineStyle' in Havana.<br/>
		/// Flags: none in Havana.<br/>
		/// </remarks>
		IUIMinimapLineStyle? LineStyle
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Mask: 'UIDDOSMask' in Havana.<br/>
		/// Flags: Blittable in Havana.<br/>
		/// Default: { DistortionParams: { MinScale: { x: 0.0, y: 0.0 }, MaxScale: { x: 0.0, y: 0.0 }, MinOffset: { x: 0.0, y: 0.0 }, MaxOffset: { x: 0.0, y: 0.0 }, MinAlpha: 0.0, MaxAlpha: 0.0 }, Rect: { x: 0.0, y: 0.0 } } in Havana.<br/>
		/// </remarks>
		IUIDDOSMask Mask
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
