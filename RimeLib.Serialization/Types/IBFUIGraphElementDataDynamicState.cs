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
	/// BFUIGraphElementDataDynamicState, declared in Glacier, Kingston.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Glacier, Kingston.<br/>
	/// </remarks>
	public interface IBFUIGraphElementDataDynamicState
	{
		/// <remarks>
		/// BaseLayoutData: 'RimeBaseLayoutData' in Glacier, Kingston.<br/>
		/// Flags: Blittable in Glacier, Kingston.<br/>
		/// Default: { Transform: { Right: { X: 1.0, Y: 0.0, Z: 0.0 }, Up: { X: 0.0, Y: 1.0, Z: 0.0 }, Forward: { X: 0.0, Y: 0.0, Z: 1.0 }, Trans: { X: 0.0, Y: 0.0, Z: 0.0 } }, ColorLinear: { X: 1.0, Y: 1.0, Z: 1.0, w: 1.0 }, TransformPivot: { X: 0.5, Y: 0.5, Z: 0.0 }, HeightConstraint: { Maximum: { Value: 256.0, UseConstraint: false }, Minimum: { Value: 0.0, UseConstraint: false } }, WidthConstraint: { Maximum: { Value: 256.0, UseConstraint: false }, Minimum: { Value: 0.0, UseConstraint: false } }, Padding: { Bottom: 0, Left: 0, Top: 0, Right: 0 }, SizingWeight: { X: 1.0, Y: 1.0 }, SizingPivot: { X: 0.0, Y: 0.0 }, AnchorBottom: 0.0, OffsetBottom: 0.0, AuthoredHeight: 0.0, BlendMode: 0, OffsetRight: 0.0, AnchorTop: 0.0, AnchorLeft: 0.0, FieldFlagTeleported0: 0, AuthoredWidth: 0.0, OffsetLeft: 0.0, AnchorRight: 0.0, OffsetTop: 0.0, Visible: true, FitWidthToContent: false, FitHeightToContent: false } in Glacier, { Transform: { Right: { X: 1.0, Y: 0.0, Z: 0.0 }, Up: { X: 0.0, Y: 1.0, Z: 0.0 }, Forward: { X: 0.0, Y: 0.0, Z: 1.0 }, Trans: { X: 0.0, Y: 0.0, Z: 0.0 } }, ColorLinear: { X: 1.0, Y: 1.0, Z: 1.0, w: 1.0 }, TransformPivot: { X: 0.5, Y: 0.5, Z: 0.0 }, Padding: { Left: 0, Top: 0, Right: 0, Bottom: 0 }, SizingWeight: { X: 1.0, Y: 1.0 }, SizingPivot: { X: 0.0, Y: 0.0 }, BlendMode: 0, AnchorBottom: 0.0, OffsetTop: 0.0, AnchorLeft: 0.0, OffsetRight: 0.0, OffsetLeft: 0.0, AuthoredWidth: 0.0, AnchorRight: 0.0, AuthoredHeight: 0.0, AnchorTop: 0.0, OffsetBottom: 0.0, FieldFlagTeleported0: 0, Visible: true, FitHeightToContent: false, FitWidthToContent: false } in Kingston.<br/>
		/// </remarks>
		IRimeBaseLayoutData BaseLayoutData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DataPoints: 'BFUIGraphPoint[]' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		IList<IBFUIGraphPoint> DataPoints
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EventData: 'BFUIGraphEventData[]' in Glacier, Kingston.<br/>
		/// Flags: none in Glacier, Kingston.<br/>
		/// </remarks>
		IList<IBFUIGraphEventData> EventData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// GraphData: 'BFUIGraphStateStreamData' in Glacier, Kingston.<br/>
		/// Flags: Blittable in Glacier, Kingston.<br/>
		/// Default: { MaxValue: 0.0, MaxTick: 0, DataPointHistorySize: 0, MinValue: 0.0, Mode: 0, UseTimeProgression: false } in Glacier, { MaxTick: 0.0, DataPointHistorySize: 0, Mode: 0, MaxValue: 0.0, MinValue: 0.0, UseTimeProgression: false } in Kingston.<br/>
		/// </remarks>
		IBFUIGraphStateStreamData GraphData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LineData: 'BFUIGraphLineData' in Glacier, Kingston.<br/>
		/// Flags: Blittable in Glacier, Kingston.<br/>
		/// Default: { CapType: 0, CornerType: 0, LineWidth: 1.0, GlowSize: 1.0 } in Glacier, { CornerType: 0, LineWidth: 1.0, GlowSize: 1.0, CapType: 0 } in Kingston.<br/>
		/// </remarks>
		IBFUIGraphLineData LineData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LatestSimTick: 'UInt32' in Glacier, Kingston.<br/>
		/// Flags: Blittable in Glacier, Blittable | LayoutImmutable in Kingston.<br/>
		/// Default: 0 in Glacier, Kingston.<br/>
		/// </remarks>
		uint LatestSimTick
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FieldFlagChanged0: 'UInt8' in Glacier, Kingston.<br/>
		/// Flags: Blittable in Glacier, Blittable | LayoutImmutable in Kingston.<br/>
		/// Default: 0 in Glacier, Kingston.<br/>
		/// </remarks>
		byte FieldFlagChanged0
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// NewPoints: 'BFUIGraphPoint[]' in Kingston.<br/>
		/// Flags: none in Kingston.<br/>
		/// </remarks>
		IList<IBFUIGraphPoint> NewPoints
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x85470100: 'UInt32' in Kingston.<br/>
		/// Flags: Blittable | LayoutImmutable in Kingston.<br/>
		/// Default: 0 in Kingston.<br/>
		/// </remarks>
		uint _field_0x85470100
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
