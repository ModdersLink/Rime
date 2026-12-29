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
	/// UICreditRollElementDataDynamicState, declared in Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Morrison.<br/>
	/// </remarks>
	public interface IUICreditRollElementDataDynamicState
	{
		/// <remarks>
		/// BaseLayoutData: 'RimeBaseLayoutData' in Morrison.<br/>
		/// Flags: none in Morrison.<br/>
		/// Default: { Transform: { right: { x: 1.0, y: 0.0, z: 0.0 }, up: { x: 0.0, y: 1.0, z: 0.0 }, forward: { x: 0.0, y: 0.0, z: 1.0 }, trans: { x: 0.0, y: 0.0, z: 0.0 } }, TransformPivot: { x: 0.5, y: 0.5, z: 0.0 }, ColorLinear: { x: 1.0, y: 1.0, z: 1.0, w: 1.0 }, WidthConstraint: { Maximum: { Value: 256.0, UseConstraint: false }, Minimum: { Value: 0.0, UseConstraint: false } }, Padding: { Right: 0, Left: 0, Bottom: 0, Top: 0 }, HeightConstraint: { Maximum: { Value: 256.0, UseConstraint: false }, Minimum: { Value: 0.0, UseConstraint: false } }, SizingWeight: { x: 1.0, y: 1.0 }, SizingPivot: { x: 0.0, y: 0.0 }, AnchorRight: 0.0, BlendMode: 0, AnchorBottom: 0.0, OffsetRight: 0.0, AnchorTop: 0.0, FieldFlagTeleported0: 0, OffsetBottom: 0.0, OffsetLeft: 0.0, AnchorLeft: 0.0, AuthoredHeight: 0.0, OffsetTop: 0.0, AuthoredWidth: 0.0, FitHeightToContent: false, FitWidthToContent: false, Visible: true, ScreenSpacePivotHandle: null, LayoutConstrainedHandle: null, LayoutInfoHandle: null, AlphaHandle: null, TransformHandle: null } in Morrison.<br/>
		/// </remarks>
		IRimeBaseLayoutData BaseLayoutData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Sections: 'CreditRollSectionRenderData[]' in Morrison.<br/>
		/// Flags: none in Morrison.<br/>
		/// </remarks>
		IList<ICreditRollSectionRenderData> Sections
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EntryTitleElements: 'RimeDataHandle[]' in Morrison.<br/>
		/// Flags: none in Morrison.<br/>
		/// </remarks>
		IList<IRimeDataHandle> EntryTitleElements
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SectionTitleElements: 'RimeDataHandle[]' in Morrison.<br/>
		/// Flags: none in Morrison.<br/>
		/// </remarks>
		IList<IRimeDataHandle> SectionTitleElements
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Entries: 'CreditRollEntryRenderData[]' in Morrison.<br/>
		/// Flags: none in Morrison.<br/>
		/// </remarks>
		IList<ICreditRollEntryRenderData> Entries
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FadeCurve: 'FloatCurve' in Morrison.<br/>
		/// Flags: none in Morrison.<br/>
		/// </remarks>
		IFloatCurve? FadeCurve
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Items: 'RimeDataHandle[]' in Morrison.<br/>
		/// Flags: none in Morrison.<br/>
		/// </remarks>
		IList<IRimeDataHandle> Items
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SimEventQueueItem: 'RimeSimEventQueueItem' in Morrison.<br/>
		/// Flags: Blittable in Morrison.<br/>
		/// Default: { SimEventActions: 0, SimEventId: 0 } in Morrison.<br/>
		/// </remarks>
		IRimeSimEventQueueItem SimEventQueueItem
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TotalNumSections: 'Int32' in Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Morrison.<br/>
		/// Default: 0 in Morrison.<br/>
		/// </remarks>
		int TotalNumSections
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LastRenderEventIdProcessed: 'UInt32' in Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Morrison.<br/>
		/// Default: 0 in Morrison.<br/>
		/// </remarks>
		uint LastRenderEventIdProcessed
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TimeDilation: 'Float32' in Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Morrison.<br/>
		/// Default: 0.0 in Morrison.<br/>
		/// </remarks>
		float TimeDilation
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ScrollSpeed: 'Float32' in Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Morrison.<br/>
		/// Default: 0.0 in Morrison.<br/>
		/// </remarks>
		float ScrollSpeed
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FieldFlagChanged0: 'UInt16' in Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Morrison.<br/>
		/// Default: 0 in Morrison.<br/>
		/// </remarks>
		ushort FieldFlagChanged0
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
