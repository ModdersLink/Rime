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
	/// UIWidgetsListElementEntityData, declared in Contact, Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Contact, Morrison.<br/>
	/// </remarks>
	public interface IUIWidgetsListElementEntityData :
		IUIWidgetsContainerElementEntityData
	{
		/// <summary>
		/// The type of UIWidgetsListElementEntityData.ListBehavior, which differs between games.
		/// </summary>
		/// <remarks>
		/// IUIWidgetsListElementBehavior?: 'UIWidgetsListElementBehavior' from Contact.<br/>
		/// IUIWidgetsListElementBehaviorBaseData?: 'UIWidgetsListElementBehaviorBaseData' from Morrison.<br/>
		/// </remarks>
		public union ListBehaviorUnion(IUIWidgetsListElementBehavior?, IUIWidgetsListElementBehaviorBaseData?);

		/// <summary>
		/// The type of UIWidgetsListElementEntityData.DisplayOffsetCurveX, which differs between games.
		/// </summary>
		/// <remarks>
		/// IAudioCurve: 'AudioCurve' from Contact.<br/>
		/// IFloatCurve?: 'FloatCurve' from Morrison.<br/>
		/// </remarks>
		public union DisplayOffsetCurveXUnion(IAudioCurve, IFloatCurve?);

		/// <summary>
		/// The type of UIWidgetsListElementEntityData.DisplayOffsetCurveY, which differs between games.
		/// </summary>
		/// <remarks>
		/// IAudioCurve: 'AudioCurve' from Contact.<br/>
		/// IFloatCurve?: 'FloatCurve' from Morrison.<br/>
		/// </remarks>
		public union DisplayOffsetCurveYUnion(IAudioCurve, IFloatCurve?);

		/// <remarks>
		/// LockBehavior: 'UIWidgetsListElementEntitySelectionLock' in Contact.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact.<br/>
		/// Default: 0 in Contact.<br/>
		/// </remarks>
		UIWidgetsListElementEntitySelectionLock LockBehavior
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Orientation: 'UIWidgetsListElementEntityOrientation' in Contact, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact, Morrison.<br/>
		/// Default: 0 in Contact, Morrison.<br/>
		/// </remarks>
		UIWidgetsListElementEntityOrientation Orientation
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ListBehavior: 'UIWidgetsListElementBehavior' in Contact, 'UIWidgetsListElementBehaviorBaseData' in Morrison.<br/>
		/// Flags: none in Contact, Morrison.<br/>
		/// </remarks>
		ListBehaviorUnion ListBehavior
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ItemOffset: 'Float32' in Contact.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact.<br/>
		/// Default: 0.0 in Contact.<br/>
		/// </remarks>
		float ItemOffset
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DisplayOffsetCurveX: 'AudioCurve' in Contact, 'FloatCurve' in Morrison.<br/>
		/// Flags: none in Contact, Morrison.<br/>
		/// Default: { Points: null, CurveType: 0 } in Contact.<br/>
		/// </remarks>
		DisplayOffsetCurveXUnion DisplayOffsetCurveX
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DisplayOffsetCurveY: 'AudioCurve' in Contact, 'FloatCurve' in Morrison.<br/>
		/// Flags: none in Contact, Morrison.<br/>
		/// Default: { Points: null, CurveType: 0 } in Contact.<br/>
		/// </remarks>
		DisplayOffsetCurveYUnion DisplayOffsetCurveY
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ClipContents: 'Boolean' in Contact, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact, Morrison.<br/>
		/// Default: true in Contact, Morrison.<br/>
		/// </remarks>
		bool ClipContents
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UseWidgetSizeForOffset: 'Boolean' in Contact.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact.<br/>
		/// Default: true in Contact.<br/>
		/// </remarks>
		bool UseWidgetSizeForOffset
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DynamicClipRegion: 'Vec4' in Morrison.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Morrison.<br/>
		/// Default: { x: 0.0, y: 0.0, z: 0.0, w: 0.0 } in Morrison.<br/>
		/// </remarks>
		IVec4 DynamicClipRegion
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// NavigationInputY: 'Float32' in Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Morrison.<br/>
		/// Default: 0.0 in Morrison.<br/>
		/// </remarks>
		float NavigationInputY
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OutOfBoundsFadeTime: 'Float32' in Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Morrison.<br/>
		/// Default: 0.1 in Morrison.<br/>
		/// </remarks>
		float OutOfBoundsFadeTime
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// NavigationInputX: 'Float32' in Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Morrison.<br/>
		/// Default: 0.0 in Morrison.<br/>
		/// </remarks>
		float NavigationInputX
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DisplayOffsetPerPixel: 'Float32' in Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Morrison.<br/>
		/// Default: 0.0 in Morrison.<br/>
		/// </remarks>
		float DisplayOffsetPerPixel
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DisplayOffsetBehavior: 'UIWidgetsListDisplayOffsetBehavior' in Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Morrison.<br/>
		/// Default: 0 in Morrison.<br/>
		/// </remarks>
		UIWidgetsListDisplayOffsetBehavior DisplayOffsetBehavior
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FadeBehavior: 'UIWidgetsOutOfBoundsFadeBehavior' in Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Morrison.<br/>
		/// Default: 2 in Morrison.<br/>
		/// </remarks>
		UIWidgetsOutOfBoundsFadeBehavior FadeBehavior
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ItemSorting: 'UIWidgetsListSortType' in Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Morrison.<br/>
		/// Default: 0 in Morrison.<br/>
		/// </remarks>
		UIWidgetsListSortType ItemSorting
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HorizontalAlignment: 'UIWidgetsHorizontalAlignment' in Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Morrison.<br/>
		/// Default: 0 in Morrison.<br/>
		/// </remarks>
		UIWidgetsHorizontalAlignment HorizontalAlignment
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OutOfBoundsThresholdPercent: 'Float32' in Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Morrison.<br/>
		/// Default: 0.5 in Morrison.<br/>
		/// </remarks>
		float OutOfBoundsThresholdPercent
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OffsetCalculationPoint: 'UIWidgetsListDisplayOffsetCalculationPoint' in Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Morrison.<br/>
		/// Default: 1 in Morrison.<br/>
		/// </remarks>
		UIWidgetsListDisplayOffsetCalculationPoint OffsetCalculationPoint
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// VerticalAlignment: 'UIWidgetsVerticalAlignment' in Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Morrison.<br/>
		/// Default: 0 in Morrison.<br/>
		/// </remarks>
		UIWidgetsVerticalAlignment VerticalAlignment
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UseDynamicClipRegion: 'Boolean' in Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Morrison.<br/>
		/// Default: false in Morrison.<br/>
		/// </remarks>
		bool UseDynamicClipRegion
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
