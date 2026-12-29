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
	/// FormattedTextDynamicState, declared in Madden25, Madden26.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Madden25, Madden26.<br/>
	/// </remarks>
	public interface IFormattedTextDynamicState
	{
		/// <remarks>
		/// BaseLayoutData: 'RimeBaseLayoutData' in Madden25, Madden26.<br/>
		/// Flags: none in Madden25, Madden26.<br/>
		/// Default: { Transform: { right: { x: 1.0, y: 0.0, z: 0.0 }, up: { x: 0.0, y: 1.0, z: 0.0 }, forward: { x: 0.0, y: 0.0, z: 1.0 }, trans: { x: 0.0, y: 0.0, z: 0.0 } }, TransformPivot: { x: 0.5, y: 0.5, z: 0.0 }, ColorLinear: { x: 1.0, y: 1.0, z: 1.0, w: 1.0 }, HeightConstraint: { Minimum: { Value: 0.0, UseConstraint: false }, Maximum: { Value: 256.0, UseConstraint: false } }, Padding: { Left: 0, Top: 0, Right: 0, Bottom: 0 }, WidthConstraint: { Minimum: { Value: 0.0, UseConstraint: false }, Maximum: { Value: 256.0, UseConstraint: false } }, SizingPivot: { x: 0.0, y: 0.0 }, SizingWeight: { x: 1.0, y: 1.0 }, AnchorRight: 0.0, OffsetLeft: 0.0, OffsetRight: 0.0, AnchorTop: 0.0, AuthoredWidth: 0.0, OffsetBottom: 0.0, FieldFlagTeleported0: 0, AnchorBottom: 0.0, AuthoredHeight: 0.0, BlendMode: 0, AnchorLeft: 0.0, OffsetTop: 0.0, Visible: true, FitWidthToContent: false, FitHeightToContent: false, LayoutConstrainedHandle: null, TransformHandle: null, AlphaHandle: null, ScreenSpacePivotHandle: null, LayoutInfoHandle: null } in Madden25, { Transform: { right: { x: 0.0, y: 0.0, z: 0.0 }, up: { x: 0.0, y: 1.0, z: 0.0 }, forward: { x: 0.0, y: 0.0, z: 1.0 }, trans: { x: 0.0, y: 0.0, z: 0.0 } }, TransformPivot: { x: 0.5, y: 0.5, z: 0.0 }, ColorLinear: { x: 1.0, y: 1.0, z: 1.0, w: 1.0 }, HeightConstraint: { Minimum: { Value: 0.0, UseConstraint: false }, Maximum: { Value: 256.0, UseConstraint: false } }, Padding: { Left: 0, Top: 0, Right: 0, Bottom: 0 }, WidthConstraint: { Minimum: { Value: 0.0, UseConstraint: false }, Maximum: { Value: 256.0, UseConstraint: false } }, SizingPivot: { x: 0.0, y: 0.0 }, SizingWeight: { x: 1.0, y: 1.0 }, AnchorRight: 0.0, OffsetLeft: 0.0, OffsetRight: 0.0, AnchorTop: 0.0, AuthoredWidth: 0.0, OffsetBottom: 0.0, FieldFlagTeleported0: 0, AnchorBottom: 0.0, AuthoredHeight: 0.0, BlendMode: 0, AnchorLeft: 0.0, OffsetTop: 0.0, Visible: true, FitWidthToContent: false, FitHeightToContent: false, LayoutConstrainedHandle: null, TransformHandle: null, AlphaHandle: null, ScreenSpacePivotHandle: null, LayoutInfoHandle: null } in Madden26.<br/>
		/// </remarks>
		IRimeBaseLayoutData BaseLayoutData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Paragraphs: 'FormattedTextParagraph[]' in Madden25, Madden26.<br/>
		/// Flags: none in Madden25, Madden26.<br/>
		/// </remarks>
		IList<IFormattedTextParagraph?> Paragraphs
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ScrollDelta: 'Float32' in Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in Madden25, Blittable in Madden26.<br/>
		/// Default: 0.0 in Madden25, Madden26.<br/>
		/// </remarks>
		float ScrollDelta
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FieldFlagChanged0: 'UInt8' in Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in Madden25, Blittable in Madden26.<br/>
		/// Default: 0 in Madden25, Madden26.<br/>
		/// </remarks>
		byte FieldFlagChanged0
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
