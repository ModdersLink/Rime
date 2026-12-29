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
	/// BFMapMarkerEntityData, declared in Casablanca, Tunguska.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Casablanca, Tunguska.<br/>
	/// </remarks>
	public interface IBFMapMarkerEntityData :
		ISpatialEntityData
	{
		/// <remarks>
		/// BaseTransform: 'Vec3' in Casablanca, Tunguska.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Casablanca, Tunguska.<br/>
		/// Default: { x: 0.0, y: 0.0, z: 0.0 } in Casablanca, Tunguska.<br/>
		/// </remarks>
		IVec3 BaseTransform
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// VisualTransform: 'LinearTransform' in Casablanca, Tunguska.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Casablanca, Tunguska.<br/>
		/// Default: { right: { x: 1.0, y: 0.0, z: 0.0 }, up: { x: 0.0, y: 1.0, z: 0.0 }, forward: { x: 0.0, y: 0.0, z: 1.0 }, trans: { x: 0.0, y: 0.0, z: 0.0 } } in Casablanca, Tunguska.<br/>
		/// </remarks>
		ILinearTransform VisualTransform
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Sid: 'CString' in Casablanca, Tunguska.<br/>
		/// Flags: LayoutImmutable in Casablanca, Tunguska.<br/>
		/// Default: "" in Casablanca, Tunguska.<br/>
		/// </remarks>
		string Sid
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// NameLetter: 'CString' in Casablanca, Tunguska.<br/>
		/// Flags: LayoutImmutable in Casablanca, Tunguska.<br/>
		/// Default: "" in Casablanca, Tunguska.<br/>
		/// </remarks>
		string NameLetter
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// NrOfPassengers: 'Int32' in Casablanca, Tunguska.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Tunguska.<br/>
		/// Default: 0 in Casablanca, Tunguska.<br/>
		/// </remarks>
		int NrOfPassengers
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// NrOfEntries: 'Int32' in Casablanca, Tunguska.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Tunguska.<br/>
		/// Default: 0 in Casablanca, Tunguska.<br/>
		/// </remarks>
		int NrOfEntries
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ShowRadius: 'Float32' in Casablanca, Tunguska.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Tunguska.<br/>
		/// Default: 0.0 in Casablanca, Tunguska.<br/>
		/// </remarks>
		float ShowRadius
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HideRadius: 'Float32' in Casablanca, Tunguska.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Tunguska.<br/>
		/// Default: 0.0 in Casablanca, Tunguska.<br/>
		/// </remarks>
		float HideRadius
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BlinkTime: 'Float32' in Casablanca, Tunguska.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Tunguska.<br/>
		/// Default: 5.0 in Casablanca, Tunguska.<br/>
		/// </remarks>
		float BlinkTime
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MarkerType: 'MapMarkerType' in Casablanca, Tunguska.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Tunguska.<br/>
		/// Default: 0 in Casablanca, Tunguska.<br/>
		/// </remarks>
		MapMarkerType MarkerType
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// VisibleForTeam: 'TeamId' in Casablanca, Tunguska.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Tunguska.<br/>
		/// Default: 0 in Casablanca, Tunguska.<br/>
		/// </remarks>
		TeamId VisibleForTeam
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OwnerTeam: 'TeamId' in Casablanca, Tunguska.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Tunguska.<br/>
		/// Default: 0 in Casablanca, Tunguska.<br/>
		/// </remarks>
		TeamId OwnerTeam
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HudIcon: 'UIHudIcon' in Casablanca, Tunguska.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Tunguska.<br/>
		/// Default: 20 in Casablanca, Tunguska.<br/>
		/// </remarks>
		UIHudIcon HudIcon
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IconName: 'CString' in Casablanca, Tunguska.<br/>
		/// Flags: LayoutImmutable in Casablanca, Tunguska.<br/>
		/// Default: "" in Casablanca, Tunguska.<br/>
		/// </remarks>
		string IconName
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IconBehavior: 'UIWorldIconBehavior' in Casablanca, Tunguska.<br/>
		/// Flags: none in Casablanca, Tunguska.<br/>
		/// </remarks>
		IUIWorldIconBehavior? IconBehavior
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// VerticalOffset: 'Float32' in Casablanca, Tunguska.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Tunguska.<br/>
		/// Default: 0.0 in Casablanca, Tunguska.<br/>
		/// </remarks>
		float VerticalOffset
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FocusPointRadius: 'Float32' in Casablanca, Tunguska.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Tunguska.<br/>
		/// Default: 80.0 in Casablanca, Tunguska.<br/>
		/// </remarks>
		float FocusPointRadius
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FocusPriority: 'Int32' in Casablanca, Tunguska.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Tunguska.<br/>
		/// Default: 0 in Casablanca, Tunguska.<br/>
		/// </remarks>
		int FocusPriority
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ProgressTime: 'Float32' in Casablanca, Tunguska.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Tunguska.<br/>
		/// Default: 80.0 in Casablanca, Tunguska.<br/>
		/// </remarks>
		float ProgressTime
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Progress: 'Float32' in Casablanca, Tunguska.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Tunguska.<br/>
		/// Default: 0.0 in Casablanca, Tunguska.<br/>
		/// </remarks>
		float Progress
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TrackedPlayersInRange: 'UInt32' in Casablanca, Tunguska.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Tunguska.<br/>
		/// Default: 0 in Casablanca, Tunguska.<br/>
		/// </remarks>
		uint TrackedPlayersInRange
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TrackingPlayerRange: 'Float32' in Casablanca, Tunguska.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Tunguska.<br/>
		/// Default: 10.0 in Casablanca, Tunguska.<br/>
		/// </remarks>
		float TrackingPlayerRange
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// InstantFlagReturnRadius: 'Float32' in Casablanca, Tunguska.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Tunguska.<br/>
		/// Default: 0.0 in Casablanca, Tunguska.<br/>
		/// </remarks>
		float InstantFlagReturnRadius
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ProgressPlayerSpeedUpPercentage: 'Float32' in Casablanca, Tunguska.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Tunguska.<br/>
		/// Default: 10.0 in Casablanca, Tunguska.<br/>
		/// </remarks>
		float ProgressPlayerSpeedUpPercentage
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ProgressTime1Player: 'Float32' in Casablanca, Tunguska.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Tunguska.<br/>
		/// Default: 0.0 in Casablanca, Tunguska.<br/>
		/// </remarks>
		float ProgressTime1Player
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ProgressMinTime: 'Float32' in Casablanca, Tunguska.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Tunguska.<br/>
		/// Default: 15.0 in Casablanca, Tunguska.<br/>
		/// </remarks>
		float ProgressMinTime
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IsVisible: 'Boolean' in Casablanca, Tunguska.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Tunguska.<br/>
		/// Default: false in Casablanca, Tunguska.<br/>
		/// </remarks>
		bool IsVisible
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ShowAirTargetBox: 'Boolean' in Casablanca, Tunguska.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Tunguska.<br/>
		/// Default: true in Casablanca, Tunguska.<br/>
		/// </remarks>
		bool ShowAirTargetBox
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IsFocusPoint: 'Boolean' in Casablanca, Tunguska.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Tunguska.<br/>
		/// Default: true in Casablanca, Tunguska.<br/>
		/// </remarks>
		bool IsFocusPoint
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Snap: 'Boolean' in Casablanca, Tunguska.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Tunguska.<br/>
		/// Default: true in Casablanca, Tunguska.<br/>
		/// </remarks>
		bool Snap
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OnlyShowSnapped: 'Boolean' in Casablanca, Tunguska.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Tunguska.<br/>
		/// Default: false in Casablanca, Tunguska.<br/>
		/// </remarks>
		bool OnlyShowSnapped
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UseMarkerTransform: 'Boolean' in Casablanca, Tunguska.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Tunguska.<br/>
		/// Default: false in Casablanca, Tunguska.<br/>
		/// </remarks>
		bool UseMarkerTransform
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ServerControlledPosition: 'Boolean' in Casablanca, Tunguska.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Tunguska.<br/>
		/// Default: false in Casablanca, Tunguska.<br/>
		/// </remarks>
		bool ServerControlledPosition
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PositionStatic: 'Boolean' in Casablanca, Tunguska.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Tunguska.<br/>
		/// Default: false in Casablanca, Tunguska.<br/>
		/// </remarks>
		bool PositionStatic
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Enabled: 'Boolean' in Casablanca, Tunguska.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Tunguska.<br/>
		/// Default: false in Casablanca, Tunguska.<br/>
		/// </remarks>
		bool Enabled
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ShowDistanceInText: 'Boolean' in Casablanca, Tunguska.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Tunguska.<br/>
		/// Default: false in Casablanca, Tunguska.<br/>
		/// </remarks>
		bool ShowDistanceInText
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ShowProgress: 'Boolean' in Casablanca, Tunguska.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Tunguska.<br/>
		/// Default: false in Casablanca, Tunguska.<br/>
		/// </remarks>
		bool ShowProgress
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
