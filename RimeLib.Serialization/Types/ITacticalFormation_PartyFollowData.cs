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
	/// TacticalFormation_PartyFollowData, declared in Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Morrison.<br/>
	/// </remarks>
	public interface ITacticalFormation_PartyFollowData :
		ITacticalFormationData
	{
		/// <remarks>
		/// BreadcrumbConfig: 'TacticalFormation_PartyFollowBreadcrumbConfig' in Morrison.<br/>
		/// Flags: none in Morrison.<br/>
		/// Default: { MinLinkDetourThreshold: null, MaxHorizontalLinkLengthVerticalMultiplier: null, MaxCount: null, LinkDat: null, FollowerSpacing: null, Spacing: null, MaxDownLinkLength: 0.0, MinDownLinkLength: 0.0, TransitivelyFollowableAreasMarker: 0, MaxHorizontalLinkLength: 0.0, MinHorizontalLinkLength: 0.0, MinUpLinkLength: 0.0, TransitivelyFollowableAreas: 0, MaxUpLinkLength: 0.0 } in Morrison.<br/>
		/// </remarks>
		ITacticalFormation_PartyFollowBreadcrumbConfig BreadcrumbConfig
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DefaultParticipantSettings: 'TacticalFormationParticipantSettings_PartyFollow' in Morrison.<br/>
		/// Flags: none in Morrison.<br/>
		/// </remarks>
		ITacticalFormationParticipantSettings_PartyFollow? DefaultParticipantSettings
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FacingPosition: 'Vector3Provider' in Morrison.<br/>
		/// Flags: none in Morrison.<br/>
		/// </remarks>
		IVector3Provider? FacingPosition
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IdleRadius: 'FloatProvider' in Morrison.<br/>
		/// Flags: none in Morrison.<br/>
		/// </remarks>
		IFloatProvider? IdleRadius
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Roles: 'TacticalFormation_PartyFollowRoleData[]' in Morrison.<br/>
		/// Flags: none in Morrison.<br/>
		/// </remarks>
		IList<ITacticalFormation_PartyFollowRoleData?> Roles
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// NoIdleAreaUsageFlags: 'UInt32' in Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Morrison.<br/>
		/// Default: 0 in Morrison.<br/>
		/// </remarks>
		uint NoIdleAreaUsageFlags
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// NoIdleObstacleBlockageFlags: 'UInt32' in Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Morrison.<br/>
		/// Default: 0 in Morrison.<br/>
		/// </remarks>
		uint NoIdleObstacleBlockageFlags
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
