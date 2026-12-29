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
	/// WSUIElementFillEntityData, declared in Incom, Walrus, Whiteshark.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Incom, Walrus, Whiteshark.<br/>
	/// </remarks>
	public interface IWSUIElementFillEntityData :
		IWSUIBatchableElementData
	{
		/// <remarks>
		/// Style: 'WSUIElementFillData' in Incom, Walrus, Whiteshark.<br/>
		/// Flags: none in Incom, Walrus, Whiteshark.<br/>
		/// </remarks>
		IWSUIElementFillData? Style
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FillStyleOverride: 'UIFillStyleOverride' in Incom, Walrus, Whiteshark.<br/>
		/// Flags: Blittable | Homogeneous in Incom, Walrus, Blittable in Whiteshark.<br/>
		/// Default: { BackgroundBlendMode: 1, OutlineBlendMode: 1, OverrideBackgroundBlendMode: false, OverrideOutlineBlendMode: false, DrawBackground: true, DrawOutline: true } in Incom, Walrus, Whiteshark.<br/>
		/// </remarks>
		IUIFillStyleOverride FillStyleOverride
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
