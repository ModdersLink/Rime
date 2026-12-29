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
	/// DiceUIWorldIconRendererElementBaseDynamicState, declared in Kingston.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Kingston.<br/>
	/// </remarks>
	public interface IDiceUIWorldIconRendererElementBaseDynamicState
	{
		/// <remarks>
		/// BaseLayoutData: 'RimeBaseLayoutData' in Kingston.<br/>
		/// Flags: Blittable in Kingston.<br/>
		/// Default: { Transform: { Right: { X: 1.0, Y: 0.0, Z: 0.0 }, Up: { X: 0.0, Y: 1.0, Z: 0.0 }, Forward: { X: 0.0, Y: 0.0, Z: 1.0 }, Trans: { X: 0.0, Y: 0.0, Z: 0.0 } }, ColorLinear: { X: 1.0, Y: 1.0, Z: 1.0, w: 1.0 }, TransformPivot: { X: 0.5, Y: 0.5, Z: 0.0 }, Padding: { Left: 0, Top: 0, Right: 0, Bottom: 0 }, SizingWeight: { X: 1.0, Y: 1.0 }, SizingPivot: { X: 0.0, Y: 0.0 }, BlendMode: 0, AnchorBottom: 0.0, OffsetTop: 0.0, AnchorLeft: 0.0, OffsetRight: 0.0, OffsetLeft: 0.0, AuthoredWidth: 0.0, AnchorRight: 0.0, AuthoredHeight: 0.0, AnchorTop: 0.0, OffsetBottom: 0.0, FieldFlagTeleported0: 0, Visible: true, FitHeightToContent: false, FitWidthToContent: false } in Kingston.<br/>
		/// </remarks>
		IRimeBaseLayoutData BaseLayoutData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BulkRendererContext: 'DiceUIWorldIconBulkRendererContext' in Kingston.<br/>
		/// Flags: none in Kingston.<br/>
		/// </remarks>
		IDiceUIWorldIconBulkRendererContext? BulkRendererContext
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IconData: 'DiceUIWorldIconStateStreamData[]' in Kingston.<br/>
		/// Flags: none in Kingston.<br/>
		/// </remarks>
		IList<IDiceUIWorldIconStateStreamData> IconData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BulkIconData: 'DiceUIWorldIconBulkStateStreamData[]' in Kingston.<br/>
		/// Flags: none in Kingston.<br/>
		/// </remarks>
		IList<IDiceUIWorldIconBulkStateStreamData> BulkIconData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
