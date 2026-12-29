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
	/// CapturePointEntityData, declared in Casablanca, Contact, Glacier, Havana, Kingston, MOHW, NFS12, PVZGW1, Tunguska, Venice, Warsaw.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Casablanca, Contact, Glacier, Havana, Kingston, MOHW, NFS12, PVZGW1, Tunguska, Venice, Warsaw.<br/>
	/// </remarks>
	public interface ICapturePointEntityData :
		ISpatialEntityData,
		IGameComponentEntityData,
		IGameEntityData
	{
		/// <summary>
		/// The type of CapturePointEntityData.FlagTemplates, which differs between games.
		/// </summary>
		/// <remarks>
		/// IList&lt;IObjectBlueprint?&gt;: 'ObjectBlueprint[]' from Casablanca, Contact, Havana, PVZGW1, Tunguska, Venice, Warsaw.<br/>
		/// IList&lt;IDataContainer?&gt;: 'DataContainer[]' from MOHW.<br/>
		/// IList&lt;IStaticModelEntityData?&gt;: 'StaticModelEntityData[]' from NFS12.<br/>
		/// </remarks>
		public union FlagTemplatesUnion(IList<IObjectBlueprint?>, IList<IDataContainer?>, IList<IStaticModelEntityData?>);

		/// <summary>
		/// The type of CapturePointEntityData.CapturePoint, which differs between games.
		/// </summary>
		/// <remarks>
		/// IObjectBlueprint?: 'ObjectBlueprint' from Casablanca, Contact, Havana, PVZGW1, Tunguska, Venice, Warsaw.<br/>
		/// IDataContainer?: 'DataContainer' from MOHW.<br/>
		/// IStaticModelEntityData?: 'StaticModelEntityData' from NFS12.<br/>
		/// </remarks>
		public union CapturePointUnion(IObjectBlueprint?, IDataContainer?, IStaticModelEntityData?);

		/// <remarks>
		/// FlagMeshBottomOffset: 'Vec3' in Casablanca, Tunguska.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Casablanca, Tunguska.<br/>
		/// Default: { x: 0.0, y: 0.0, z: 0.0 } in Casablanca, Tunguska.<br/>
		/// </remarks>
		IVec3 FlagMeshBottomOffset
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FlagMeshTopOffset: 'Vec3' in Casablanca, Tunguska.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Casablanca, Tunguska.<br/>
		/// Default: { x: 0.0, y: 10.0, z: 0.0 } in Casablanca, Tunguska.<br/>
		/// </remarks>
		IVec3 FlagMeshTopOffset
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PennantMeshOffset: 'Vec3' in Casablanca, Tunguska.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Casablanca, Tunguska.<br/>
		/// Default: { x: 0.0, y: -4.5, z: 0.0 } in Casablanca, Tunguska.<br/>
		/// </remarks>
		IVec3 PennantMeshOffset
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FlagTemplates: 'ObjectBlueprint[]' in Casablanca, Contact, Havana, PVZGW1, Tunguska, Venice, Warsaw, 'DataContainer[]' in MOHW, 'StaticModelEntityData[]' in NFS12.<br/>
		/// Flags: none in Casablanca, Contact, Havana, MOHW, NFS12, PVZGW1, Tunguska, Venice, Warsaw.<br/>
		/// </remarks>
		FlagTemplatesUnion FlagTemplates
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CapturePoint: 'ObjectBlueprint' in Casablanca, Contact, Havana, PVZGW1, Tunguska, Venice, Warsaw, 'DataContainer' in MOHW, 'StaticModelEntityData' in NFS12.<br/>
		/// Flags: none in Casablanca, Contact, Havana, MOHW, NFS12, PVZGW1, Tunguska, Venice, Warsaw.<br/>
		/// </remarks>
		CapturePointUnion CapturePoint
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// InitialOwnerTeam: 'TeamId' in Casablanca, Contact, Glacier, Havana, Kingston, MOHW, NFS12, PVZGW1, Tunguska, Venice, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Contact, Havana, Kingston, PVZGW1, Tunguska, Warsaw, Blittable in Glacier, none in MOHW, NFS12, Venice.<br/>
		/// Default: 0 in Casablanca, Contact, Glacier, Havana, Kingston, NFS12, PVZGW1, Tunguska, Venice, Warsaw.<br/>
		/// </remarks>
		TeamId InitialOwnerTeam
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CaptureRadius: 'Float32' in Casablanca, Contact, Havana, MOHW, NFS12, PVZGW1, Tunguska, Venice, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Contact, Havana, MOHW, NFS12, PVZGW1, Tunguska, Venice, Warsaw.<br/>
		/// Default: 0.0 in Casablanca, Contact, Havana, NFS12, PVZGW1, Tunguska, Venice, Warsaw.<br/>
		/// </remarks>
		float CaptureRadius
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AreaValue: 'Int32' in Casablanca, Contact, Havana, MOHW, NFS12, PVZGW1, Tunguska, Venice, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Contact, Havana, MOHW, NFS12, PVZGW1, Tunguska, Venice, Warsaw.<br/>
		/// Default: 100 in Casablanca, Contact, Havana, NFS12, PVZGW1, Tunguska, Venice, Warsaw.<br/>
		/// </remarks>
		int AreaValue
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AreaValues: 'AreaValueTeam[]' in Casablanca, Contact, Havana, MOHW, NFS12, PVZGW1, Tunguska, Venice, Warsaw.<br/>
		/// Flags: none in Casablanca, Contact, Havana, MOHW, NFS12, PVZGW1, Tunguska, Venice, Warsaw.<br/>
		/// </remarks>
		IList<IAreaValueTeam> AreaValues
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TimeToGetControl: 'Int32' in Casablanca, Contact, Glacier, Havana, Kingston, MOHW, NFS12, PVZGW1, Tunguska, Venice, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Contact, Havana, Kingston, MOHW, NFS12, PVZGW1, Tunguska, Venice, Warsaw, Blittable in Glacier.<br/>
		/// Default: 10 in Casablanca, Contact, Glacier, Havana, Kingston, NFS12, PVZGW1, Tunguska, Venice, Warsaw.<br/>
		/// </remarks>
		int TimeToGetControl
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TimeToLoseControl: 'Int32' in Casablanca, Contact, Glacier, Havana, Kingston, MOHW, NFS12, PVZGW1, Tunguska, Venice, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Contact, Havana, Kingston, MOHW, NFS12, PVZGW1, Tunguska, Venice, Warsaw, Blittable in Glacier.<br/>
		/// Default: 10 in Casablanca, Contact, Glacier, Havana, Kingston, NFS12, PVZGW1, Tunguska, Venice, Warsaw.<br/>
		/// </remarks>
		int TimeToLoseControl
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FortificationEnabledForTeam: 'TeamId' in Casablanca, Tunguska.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Tunguska.<br/>
		/// Default: 0 in Casablanca, Tunguska.<br/>
		/// </remarks>
		TeamId FortificationEnabledForTeam
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TimeToGetFortification: 'Int32' in Casablanca, Tunguska.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Tunguska.<br/>
		/// Default: 10 in Casablanca, Tunguska.<br/>
		/// </remarks>
		int TimeToGetFortification
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TimeToLoseFortification: 'Int32' in Casablanca, Tunguska.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Tunguska.<br/>
		/// Default: 10 in Casablanca, Tunguska.<br/>
		/// </remarks>
		int TimeToLoseFortification
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ReturnMultiplier: 'Float32' in Casablanca, Contact, Havana, MOHW, NFS12, PVZGW1, Tunguska, Venice, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Contact, Havana, MOHW, NFS12, PVZGW1, Tunguska, Venice, Warsaw.<br/>
		/// Default: 1.0 in Casablanca, Contact, Havana, NFS12, PVZGW1, Tunguska, Venice, Warsaw.<br/>
		/// </remarks>
		float ReturnMultiplier
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaxPlayerDistanceWeight: 'Float32' in Casablanca.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca.<br/>
		/// Default: 0.0 in Casablanca.<br/>
		/// </remarks>
		float MaxPlayerDistanceWeight
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaxDistanceSteps: 'UInt32' in Casablanca.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca.<br/>
		/// Default: 3 in Casablanca.<br/>
		/// </remarks>
		uint MaxDistanceSteps
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OnlyTakeableByTeam: 'Int32' in Casablanca, Contact, Havana, MOHW, NFS12, PVZGW1, Tunguska, Venice, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Contact, Havana, MOHW, NFS12, PVZGW1, Tunguska, Venice, Warsaw.<br/>
		/// Default: 0 in Casablanca, Contact, Havana, NFS12, PVZGW1, Tunguska, Venice, Warsaw.<br/>
		/// </remarks>
		int OnlyTakeableByTeam
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MinNrToTakeControl: 'Int32' in Casablanca, Contact, Havana, MOHW, NFS12, PVZGW1, Tunguska, Venice, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Contact, Havana, MOHW, NFS12, PVZGW1, Tunguska, Venice, Warsaw.<br/>
		/// Default: 1 in Casablanca, Contact, Havana, NFS12, PVZGW1, Tunguska, Venice, Warsaw.<br/>
		/// </remarks>
		int MinNrToTakeControl
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaxCaptureMultiplier: 'Int32' in Casablanca, Contact, Glacier, Havana, Kingston, MOHW, NFS12, PVZGW1, Tunguska, Venice, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Contact, Havana, Kingston, MOHW, NFS12, PVZGW1, Tunguska, Venice, Warsaw, Blittable in Glacier.<br/>
		/// Default: 4 in Casablanca, Contact, Glacier, Havana, Kingston, NFS12, PVZGW1, Tunguska, Venice, Warsaw.<br/>
		/// </remarks>
		int MaxCaptureMultiplier
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CaptureSpeedMultiplierTable: 'CaptureSpeedMultiplierEntry[]' in Casablanca, Tunguska.<br/>
		/// Flags: none in Casablanca, Tunguska.<br/>
		/// </remarks>
		IList<ICaptureSpeedMultiplierEntry> CaptureSpeedMultiplierTable
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EnemyTicketLossWhenCaptured: 'Int32' in Casablanca, Contact, Havana, MOHW, NFS12, PVZGW1, Tunguska, Venice, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Contact, Havana, MOHW, NFS12, PVZGW1, Tunguska, Venice, Warsaw.<br/>
		/// Default: 0 in Casablanca, Contact, Havana, NFS12, PVZGW1, Tunguska, Venice, Warsaw.<br/>
		/// </remarks>
		int EnemyTicketLossWhenCaptured
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SpawnMenuListOrdinal: 'UInt32' in Casablanca, Contact, Havana, MOHW, NFS12, PVZGW1, Tunguska, Venice, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Contact, Havana, MOHW, NFS12, PVZGW1, Tunguska, Venice, Warsaw.<br/>
		/// Default: 0 in Casablanca, Contact, Havana, NFS12, PVZGW1, Tunguska, Venice, Warsaw.<br/>
		/// </remarks>
		uint SpawnMenuListOrdinal
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IntruderWarningSID: 'CString' in Casablanca, Contact, Havana, Kingston, MOHW, NFS12, PVZGW1, Tunguska, Venice, Warsaw.<br/>
		/// Flags: LayoutImmutable in Casablanca, Contact, Havana, Kingston, MOHW, NFS12, PVZGW1, Tunguska, Venice, Warsaw.<br/>
		/// Default: "Warning a base is under attack!" in Casablanca, Contact, Havana, Kingston, NFS12, PVZGW1, Tunguska, Venice, Warsaw, "" in MOHW.<br/>
		/// </remarks>
		string IntruderWarningSID
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IconAlpha: 'Float32' in Casablanca, Kingston.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Kingston.<br/>
		/// Default: 1.0 in Casablanca, Kingston.<br/>
		/// </remarks>
		float IconAlpha
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ShowRadius: 'Float32' in Casablanca, Contact, Havana, MOHW, PVZGW1, Tunguska, Venice, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Contact, Havana, MOHW, PVZGW1, Tunguska, Venice, Warsaw.<br/>
		/// Default: 0.0 in Casablanca, Contact, Havana, PVZGW1, Tunguska, Venice, Warsaw.<br/>
		/// </remarks>
		float ShowRadius
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HideRadius: 'Float32' in Casablanca, Contact, Havana, Kingston, MOHW, PVZGW1, Tunguska, Venice, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Contact, Havana, Kingston, MOHW, PVZGW1, Tunguska, Venice, Warsaw.<br/>
		/// Default: 0.0 in Casablanca, Contact, Havana, Kingston, PVZGW1, Tunguska, Venice, Warsaw.<br/>
		/// </remarks>
		float HideRadius
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Team1CaptureSpeedMultiplier: 'Float32' in Casablanca, Tunguska.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Tunguska.<br/>
		/// Default: 1.0 in Casablanca, Tunguska.<br/>
		/// </remarks>
		float Team1CaptureSpeedMultiplier
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Team2CaptureSpeedMultiplier: 'Float32' in Casablanca, Tunguska.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Tunguska.<br/>
		/// Default: 1.0 in Casablanca, Tunguska.<br/>
		/// </remarks>
		float Team2CaptureSpeedMultiplier
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UiType: 'CapturePointUIType' in Casablanca, Contact, Havana, Kingston, PVZGW1, Tunguska, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Contact, Havana, Kingston, PVZGW1, Tunguska, Warsaw.<br/>
		/// Default: 0 in Casablanca, Contact, Havana, Kingston, PVZGW1, Tunguska, Warsaw.<br/>
		/// </remarks>
		CapturePointUIType UiType
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IconType: 'CapturePointIconType' in Casablanca.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca.<br/>
		/// Default: 0 in Casablanca.<br/>
		/// </remarks>
		CapturePointIconType IconType
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// VerticalOffset: 'Float32' in Casablanca, Contact, Havana, Kingston, PVZGW1, Tunguska, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Contact, Havana, Kingston, PVZGW1, Tunguska, Warsaw.<br/>
		/// Default: 0.0 in Casablanca, Contact, Havana, Kingston, PVZGW1, Tunguska, Warsaw.<br/>
		/// </remarks>
		float VerticalOffset
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IconBehavior: 'UIWorldIconBehavior' in Casablanca, Contact, Havana, Kingston, PVZGW1, Tunguska, Warsaw.<br/>
		/// Flags: none in Casablanca, Contact, Havana, Kingston, PVZGW1, Tunguska, Warsaw.<br/>
		/// </remarks>
		IUIWorldIconBehavior? IconBehavior
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Team1IconName: 'CString' in Casablanca, Tunguska.<br/>
		/// Flags: LayoutImmutable in Casablanca, Tunguska.<br/>
		/// Default: "objectives.capturepoint" in Casablanca, Tunguska.<br/>
		/// </remarks>
		string Team1IconName
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Team2IconName: 'CString' in Casablanca, Tunguska.<br/>
		/// Flags: LayoutImmutable in Casablanca, Tunguska.<br/>
		/// Default: "objectives.capturepoint" in Casablanca, Tunguska.<br/>
		/// </remarks>
		string Team2IconName
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LockedIconName: 'CString' in Casablanca.<br/>
		/// Flags: LayoutImmutable in Casablanca.<br/>
		/// Default: "objectives.capturepointlocked" in Casablanca.<br/>
		/// </remarks>
		string LockedIconName
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LocationNameStringId: 'LocalizedStringId' in Casablanca, Glacier, Kingston.<br/>
		/// Flags: none in Casablanca, Glacier, Kingston.<br/>
		/// </remarks>
		ILocalizedStringId? LocationNameStringId
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LocationNameSid: 'CString' in Casablanca, Contact, Glacier, Havana, Kingston, PVZGW1, Tunguska, Warsaw.<br/>
		/// Flags: LayoutImmutable in Casablanca, Contact, Havana, Kingston, PVZGW1, Tunguska, Warsaw, none in Glacier.<br/>
		/// Default: "" in Casablanca, Contact, Glacier, Havana, Kingston, PVZGW1, Tunguska, Warsaw.<br/>
		/// </remarks>
		string LocationNameSid
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LocationTextStringId: 'LocalizedStringId' in Casablanca, Glacier, Kingston.<br/>
		/// Flags: none in Casablanca, Glacier, Kingston.<br/>
		/// </remarks>
		ILocalizedStringId? LocationTextStringId
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LocationTextSid: 'CString' in Casablanca, Contact, Glacier, Havana, Kingston, PVZGW1, Tunguska, Warsaw.<br/>
		/// Flags: LayoutImmutable in Casablanca, Contact, Havana, Kingston, PVZGW1, Tunguska, Warsaw, none in Glacier.<br/>
		/// Default: "" in Casablanca, Contact, Glacier, Havana, Kingston, PVZGW1, Tunguska, Warsaw.<br/>
		/// </remarks>
		string LocationTextSid
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FlagId: 'CString' in Casablanca, Glacier, Kingston.<br/>
		/// Flags: LayoutImmutable in Casablanca, Kingston, none in Glacier.<br/>
		/// Default: "" in Casablanca, Glacier, Kingston.<br/>
		/// </remarks>
		string FlagId
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FlagLocationOverride: 'Float32' in Casablanca.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca.<br/>
		/// Default: -1.0 in Casablanca.<br/>
		/// </remarks>
		float FlagLocationOverride
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FortificationTimeOverride: 'Float32' in Casablanca.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca.<br/>
		/// Default: 0.0 in Casablanca.<br/>
		/// </remarks>
		float FortificationTimeOverride
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Health: 'Float32' in Casablanca.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca.<br/>
		/// Default: -1.0 in Casablanca.<br/>
		/// </remarks>
		float Health
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaxHealth: 'Float32' in Casablanca.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca.<br/>
		/// Default: -1.0 in Casablanca.<br/>
		/// </remarks>
		float MaxHealth
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Enabled: 'Boolean' in Casablanca, Contact, Havana, PVZGW1, Tunguska, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Contact, Havana, PVZGW1, Tunguska, Warsaw.<br/>
		/// Default: true in Casablanca, Contact, Havana, PVZGW1, Tunguska, Warsaw.<br/>
		/// </remarks>
		new bool Enabled
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CaptureEnabled: 'Boolean' in Casablanca, Glacier, Kingston, Tunguska.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Kingston, Tunguska, Blittable in Glacier.<br/>
		/// Default: true in Casablanca, Glacier, Kingston, Tunguska.<br/>
		/// </remarks>
		bool CaptureEnabled
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// InitialSpawnersEnabled: 'Boolean' in Casablanca, Glacier, Kingston, Tunguska.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Kingston, Tunguska, Blittable in Glacier.<br/>
		/// Default: true in Casablanca, Glacier, Kingston, Tunguska.<br/>
		/// </remarks>
		bool InitialSpawnersEnabled
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EnableSpawnersOnCapture: 'Boolean' in Casablanca, Glacier, Kingston, Tunguska.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Kingston, Tunguska, Blittable in Glacier.<br/>
		/// Default: true in Casablanca, Glacier, Kingston, Tunguska.<br/>
		/// </remarks>
		bool EnableSpawnersOnCapture
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TrackPlatoonContribution: 'Boolean' in Casablanca, Tunguska.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Tunguska.<br/>
		/// Default: false in Casablanca, Tunguska.<br/>
		/// </remarks>
		bool TrackPlatoonContribution
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AlwaysOutputLocalTeamFlagDirection: 'Boolean' in Casablanca, Tunguska.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Tunguska.<br/>
		/// Default: false in Casablanca, Tunguska.<br/>
		/// </remarks>
		bool AlwaysOutputLocalTeamFlagDirection
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IsCapturedInUpperSphere: 'Boolean' in Casablanca, Contact, Havana, MOHW, NFS12, PVZGW1, Tunguska, Venice, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Contact, Havana, MOHW, NFS12, PVZGW1, Tunguska, Venice, Warsaw.<br/>
		/// Default: false in Casablanca, Contact, Havana, NFS12, PVZGW1, Tunguska, Venice, Warsaw.<br/>
		/// </remarks>
		bool IsCapturedInUpperSphere
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UseAreaValuesPerTeam: 'Boolean' in Casablanca, Contact, Havana, MOHW, NFS12, PVZGW1, Tunguska, Venice, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Contact, Havana, MOHW, NFS12, PVZGW1, Tunguska, Venice, Warsaw.<br/>
		/// Default: false in Casablanca, Contact, Havana, NFS12, PVZGW1, Tunguska, Venice, Warsaw.<br/>
		/// </remarks>
		bool UseAreaValuesPerTeam
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FortificationEnabled: 'Boolean' in Casablanca, Tunguska.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Tunguska.<br/>
		/// Default: false in Casablanca, Tunguska.<br/>
		/// </remarks>
		bool FortificationEnabled
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FrontLineSpawnEnabled: 'Boolean' in Casablanca, Tunguska.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Tunguska.<br/>
		/// Default: true in Casablanca, Tunguska.<br/>
		/// </remarks>
		bool FrontLineSpawnEnabled
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IntruderWarning: 'Boolean' in Casablanca, Contact, Havana, Kingston, MOHW, NFS12, PVZGW1, Tunguska, Venice, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Contact, Havana, Kingston, MOHW, NFS12, PVZGW1, Tunguska, Venice, Warsaw.<br/>
		/// Default: true in Casablanca, Contact, Havana, Kingston, NFS12, PVZGW1, Tunguska, Venice, Warsaw.<br/>
		/// </remarks>
		bool IntruderWarning
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DisableIfEnemyInside: 'Boolean' in Casablanca, Contact, Havana, MOHW, NFS12, PVZGW1, Tunguska, Venice, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Contact, Havana, MOHW, NFS12, PVZGW1, Tunguska, Venice, Warsaw.<br/>
		/// Default: false in Casablanca, Contact, Havana, NFS12, PVZGW1, Tunguska, Venice, Warsaw.<br/>
		/// </remarks>
		bool DisableIfEnemyInside
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DisableWhenLosingControl: 'Boolean' in Casablanca, Contact, Havana, MOHW, NFS12, PVZGW1, Tunguska, Venice, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Contact, Havana, MOHW, NFS12, PVZGW1, Tunguska, Venice, Warsaw.<br/>
		/// Default: false in Casablanca, Contact, Havana, NFS12, PVZGW1, Tunguska, Venice, Warsaw.<br/>
		/// </remarks>
		bool DisableWhenLosingControl
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ResetTeamIdOnFlagReachingBottom: 'Boolean' in Casablanca.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca.<br/>
		/// Default: false in Casablanca.<br/>
		/// </remarks>
		bool ResetTeamIdOnFlagReachingBottom
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LoseControlWhenNotClose: 'Boolean' in Casablanca, Contact, Havana, MOHW, NFS12, PVZGW1, Tunguska, Venice, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Contact, Havana, MOHW, NFS12, PVZGW1, Tunguska, Venice, Warsaw.<br/>
		/// Default: false in Casablanca, Contact, Havana, NFS12, PVZGW1, Tunguska, Venice, Warsaw.<br/>
		/// </remarks>
		bool LoseControlWhenNotClose
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CanSpawnForAllTeams: 'Boolean' in Casablanca.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca.<br/>
		/// Default: false in Casablanca.<br/>
		/// </remarks>
		bool CanSpawnForAllTeams
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ShowOnMinimap: 'Boolean' in Casablanca, Contact, Havana, MOHW, NFS12, PVZGW1, Tunguska, Venice, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Contact, Havana, MOHW, NFS12, PVZGW1, Tunguska, Venice, Warsaw.<br/>
		/// Default: false in Casablanca, Contact, Havana, NFS12, PVZGW1, Tunguska, Venice, Warsaw.<br/>
		/// </remarks>
		bool ShowOnMinimap
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AlwaysVisibleToSpectators: 'Boolean' in Casablanca, Tunguska.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Tunguska.<br/>
		/// Default: false in Casablanca, Tunguska.<br/>
		/// </remarks>
		bool AlwaysVisibleToSpectators
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TreatCaptureDisabledAsBase: 'Boolean' in Casablanca, Glacier, Kingston, Tunguska.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Kingston, Tunguska, Blittable in Glacier.<br/>
		/// Default: true in Casablanca, Glacier, Kingston, Tunguska.<br/>
		/// </remarks>
		bool TreatCaptureDisabledAsBase
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DrawBaseAsForwardBase: 'Boolean' in Casablanca, Contact, Havana, Kingston, PVZGW1, Tunguska, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Contact, Havana, Kingston, PVZGW1, Tunguska, Warsaw.<br/>
		/// Default: false in Casablanca, Contact, Havana, Kingston, PVZGW1, Tunguska, Warsaw.<br/>
		/// </remarks>
		bool DrawBaseAsForwardBase
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HoistFlag: 'Boolean' in Casablanca, Contact, Havana, MOHW, NFS12, PVZGW1, Tunguska, Venice, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Contact, Havana, MOHW, NFS12, PVZGW1, Tunguska, Venice, Warsaw.<br/>
		/// Default: true in Casablanca, Contact, Havana, NFS12, PVZGW1, Tunguska, Venice, Warsaw.<br/>
		/// </remarks>
		bool HoistFlag
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// StartAtBottom: 'Boolean' in Casablanca, Contact, Havana, MOHW, NFS12, PVZGW1, Tunguska, Venice, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Contact, Havana, MOHW, NFS12, PVZGW1, Tunguska, Venice, Warsaw.<br/>
		/// Default: false in Casablanca, Contact, Havana, NFS12, PVZGW1, Tunguska, Venice, Warsaw.<br/>
		/// </remarks>
		bool StartAtBottom
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RemoveWhenCaptured: 'Boolean' in Casablanca, Contact, Havana, MOHW, NFS12, PVZGW1, Tunguska, Venice, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Contact, Havana, MOHW, NFS12, PVZGW1, Tunguska, Venice, Warsaw.<br/>
		/// Default: false in Casablanca, Contact, Havana, NFS12, PVZGW1, Tunguska, Venice, Warsaw.<br/>
		/// </remarks>
		bool RemoveWhenCaptured
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SeesawCapturing: 'Boolean' in Casablanca, Contact, Glacier, Havana, Kingston, MOHW, NFS12, PVZGW1, Tunguska, Venice, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Contact, Havana, Kingston, MOHW, NFS12, PVZGW1, Tunguska, Venice, Warsaw, Blittable in Glacier.<br/>
		/// Default: false in Casablanca, Contact, Glacier, Havana, Kingston, NFS12, PVZGW1, Tunguska, Venice, Warsaw.<br/>
		/// </remarks>
		bool SeesawCapturing
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PreventCaptureWhenContested: 'Boolean' in Casablanca.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca.<br/>
		/// Default: false in Casablanca.<br/>
		/// </remarks>
		bool PreventCaptureWhenContested
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ForceSpawnAtVehicle: 'Boolean' in Casablanca, Contact, Havana, PVZGW1, Tunguska, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Contact, Havana, PVZGW1, Tunguska, Warsaw.<br/>
		/// Default: false in Casablanca, Contact, Havana, PVZGW1, Tunguska, Warsaw.<br/>
		/// </remarks>
		bool ForceSpawnAtVehicle
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UseMirroredVehicleLayout: 'Boolean' in Casablanca, Contact, Havana, PVZGW1, Tunguska, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Contact, Havana, PVZGW1, Tunguska, Warsaw.<br/>
		/// Default: false in Casablanca, Contact, Havana, PVZGW1, Tunguska, Warsaw.<br/>
		/// </remarks>
		bool UseMirroredVehicleLayout
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ForcedBlink: 'Boolean' in Casablanca, Contact, Havana, Kingston, Tunguska, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Contact, Havana, Kingston, Tunguska, Warsaw.<br/>
		/// Default: false in Casablanca, Contact, Havana, Kingston, Tunguska, Warsaw.<br/>
		/// </remarks>
		bool ForcedBlink
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CTFBase: 'Boolean' in Casablanca, Contact, Havana, PVZGW1, Tunguska, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Contact, Havana, PVZGW1, Tunguska, Warsaw.<br/>
		/// Default: false in Casablanca, Contact, Havana, PVZGW1, Tunguska, Warsaw.<br/>
		/// </remarks>
		bool CTFBase
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SetOwnerTeamTriggerCapture: 'Boolean' in Casablanca, Glacier, Kingston, Tunguska.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Kingston, Tunguska, Blittable in Glacier.<br/>
		/// Default: false in Casablanca, Glacier, Kingston, Tunguska.<br/>
		/// </remarks>
		bool SetOwnerTeamTriggerCapture
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UseCheckpoints: 'Boolean' in Casablanca.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca.<br/>
		/// Default: false in Casablanca.<br/>
		/// </remarks>
		bool UseCheckpoints
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IsLocked: 'Boolean' in Casablanca.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca.<br/>
		/// Default: false in Casablanca.<br/>
		/// </remarks>
		bool IsLocked
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AddedMultiplierPerPlayer: 'Float32' in Contact, Havana, MOHW, NFS12, PVZGW1, Venice, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact, Havana, MOHW, NFS12, PVZGW1, Venice, Warsaw.<br/>
		/// Default: 1.0 in Contact, Havana, NFS12, PVZGW1, Venice, Warsaw.<br/>
		/// </remarks>
		float AddedMultiplierPerPlayer
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CapturableType: 'CapturableType' in Contact, Havana, MOHW, NFS12, PVZGW1, Venice, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact, Havana, PVZGW1, Warsaw, none in MOHW, NFS12, Venice.<br/>
		/// Default: 0 in Contact, Havana, NFS12, PVZGW1, Venice, Warsaw.<br/>
		/// </remarks>
		CapturableType CapturableType
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CTFSoldierCarriedFlag: 'ObjectBlueprint' in Contact, Havana, PVZGW1, Warsaw.<br/>
		/// Flags: none in Contact, Havana, PVZGW1, Warsaw.<br/>
		/// </remarks>
		IObjectBlueprint? CTFSoldierCarriedFlag
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CTFVehicleCarriedFlag: 'ObjectBlueprint' in Contact, Havana, PVZGW1, Warsaw.<br/>
		/// Flags: none in Contact, Havana, PVZGW1, Warsaw.<br/>
		/// </remarks>
		IObjectBlueprint? CTFVehicleCarriedFlag
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IsVisible: 'Boolean' in Contact, Havana, MOHW, NFS12, PVZGW1, Tunguska, Venice, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact, Havana, MOHW, NFS12, PVZGW1, Tunguska, Venice, Warsaw.<br/>
		/// Default: false in Contact, Havana, NFS12, PVZGW1, Tunguska, Venice, Warsaw.<br/>
		/// </remarks>
		bool IsVisible
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SectorId: 'Int32' in Glacier, Kingston.<br/>
		/// Flags: Blittable in Glacier, Blittable | LayoutImmutable in Kingston.<br/>
		/// Default: 27 in Glacier, Kingston.<br/>
		/// </remarks>
		int SectorId
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SpawnSliceAngle: 'Float32' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: 0.0 in Glacier.<br/>
		/// </remarks>
		float SpawnSliceAngle
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// WindVectorFieldsToSample: 'UInt32' in Glacier, Kingston.<br/>
		/// Flags: Blittable in Glacier, Blittable | LayoutImmutable in Kingston.<br/>
		/// Default: 0 in Glacier, Kingston.<br/>
		/// </remarks>
		uint WindVectorFieldsToSample
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaxWindAllowedForSpawn: 'Float32' in Glacier, Kingston.<br/>
		/// Flags: Blittable in Glacier, Blittable | LayoutImmutable in Kingston.<br/>
		/// Default: 0.0 in Glacier, Kingston.<br/>
		/// </remarks>
		float MaxWindAllowedForSpawn
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ObjectiveId: 'Int32' in Glacier, Kingston.<br/>
		/// Flags: Blittable in Glacier, Blittable | LayoutImmutable in Kingston.<br/>
		/// Default: 27 in Glacier, Kingston.<br/>
		/// </remarks>
		int ObjectiveId
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ContestedSpawnSliceAngle: 'Float32' in Glacier, Kingston.<br/>
		/// Flags: Blittable in Glacier, Blittable | LayoutImmutable in Kingston.<br/>
		/// Default: 0.0 in Glacier, Kingston.<br/>
		/// </remarks>
		float ContestedSpawnSliceAngle
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ContestedSpawnMinDistance: 'Float32' in Glacier, Kingston.<br/>
		/// Flags: Blittable in Glacier, Blittable | LayoutImmutable in Kingston.<br/>
		/// Default: 0.0 in Glacier, Kingston.<br/>
		/// </remarks>
		float ContestedSpawnMinDistance
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Active: 'Boolean' in Glacier, Kingston.<br/>
		/// Flags: Blittable in Glacier, Blittable | LayoutImmutable in Kingston.<br/>
		/// Default: true in Glacier, Kingston.<br/>
		/// </remarks>
		bool Active
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IsGoal: 'Boolean' in Glacier, Kingston.<br/>
		/// Flags: Blittable in Glacier, Blittable | LayoutImmutable in Kingston.<br/>
		/// Default: true in Glacier, Kingston.<br/>
		/// </remarks>
		bool IsGoal
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UseGoalOrientedSpawnSliceAngleForNonContestedSpawns: 'Boolean' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: false in Glacier.<br/>
		/// </remarks>
		bool UseGoalOrientedSpawnSliceAngleForNonContestedSpawns
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ContestedSpawnFilterByMetersFromObjective: 'Boolean' in Glacier, Kingston.<br/>
		/// Flags: Blittable in Glacier, Blittable | LayoutImmutable in Kingston.<br/>
		/// Default: false in Glacier, Kingston.<br/>
		/// </remarks>
		bool ContestedSpawnFilterByMetersFromObjective
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UseSpawnsFromSpawnPointAssignmentEntity: 'Boolean' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: false in Glacier.<br/>
		/// </remarks>
		bool UseSpawnsFromSpawnPointAssignmentEntity
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UseSpawnSliceAngle: 'Boolean' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: true in Glacier.<br/>
		/// </remarks>
		bool UseSpawnSliceAngle
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CTFSoldier1PCarriedFlag: 'ObjectBlueprint' in Havana.<br/>
		/// Flags: none in Havana.<br/>
		/// </remarks>
		IObjectBlueprint? CTFSoldier1PCarriedFlag
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AttachDataIndex: 'Int32' in Havana.<br/>
		/// Flags: Blittable | LayoutImmutable in Havana.<br/>
		/// Default: 0 in Havana.<br/>
		/// </remarks>
		int AttachDataIndex
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SpeedupUnlockAsset: 'ValueUnlockAsset' in Havana.<br/>
		/// Flags: none in Havana.<br/>
		/// </remarks>
		IValueUnlockAsset? SpeedupUnlockAsset
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UseAlternateGeometry: 'Boolean' in Havana.<br/>
		/// Flags: Blittable | LayoutImmutable in Havana.<br/>
		/// Default: false in Havana.<br/>
		/// </remarks>
		bool UseAlternateGeometry
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// InitialOwnerTeamResetOnChanged: 'Boolean' in Havana.<br/>
		/// Flags: Blittable | LayoutImmutable in Havana.<br/>
		/// Default: false in Havana.<br/>
		/// </remarks>
		bool InitialOwnerTeamResetOnChanged
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IsVIPSpawn: 'Boolean' in Havana.<br/>
		/// Flags: Blittable | LayoutImmutable in Havana.<br/>
		/// Default: false in Havana.<br/>
		/// </remarks>
		bool IsVIPSpawn
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DefaultSpawnEnabled: 'Boolean' in Havana.<br/>
		/// Flags: Blittable | LayoutImmutable in Havana.<br/>
		/// Default: true in Havana.<br/>
		/// </remarks>
		bool DefaultSpawnEnabled
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UsesRelativeGeometry: 'Boolean' in Havana.<br/>
		/// Flags: Blittable | LayoutImmutable in Havana.<br/>
		/// Default: false in Havana.<br/>
		/// </remarks>
		bool UsesRelativeGeometry
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ForceSnap: 'Boolean' in Havana, Venice.<br/>
		/// Flags: Blittable | LayoutImmutable in Havana, Venice.<br/>
		/// Default: false in Havana, Venice.<br/>
		/// </remarks>
		bool ForceSnap
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CallTeamIndexListenersInitial: 'Boolean' in Havana.<br/>
		/// Flags: Blittable | LayoutImmutable in Havana.<br/>
		/// Default: false in Havana.<br/>
		/// </remarks>
		bool CallTeamIndexListenersInitial
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0xcc3232d7: 'Float32' in Kingston.<br/>
		/// Flags: Blittable | LayoutImmutable in Kingston.<br/>
		/// Default: 0.0 in Kingston.<br/>
		/// </remarks>
		float _field_0xcc3232d7
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FriendlyColorFlag: 'DataContainer' in MOHW.<br/>
		/// Flags: none in MOHW.<br/>
		/// </remarks>
		IDataContainer? FriendlyColorFlag
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EnemyColorFlag: 'DataContainer' in MOHW.<br/>
		/// Flags: none in MOHW.<br/>
		/// </remarks>
		IDataContainer? EnemyColorFlag
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DominatedCaptureMultiplier: 'Float32' in MOHW.<br/>
		/// Flags: Blittable | LayoutImmutable in MOHW.<br/>
		/// </remarks>
		float DominatedCaptureMultiplier
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EnemyTicketLossPerKillWhenCaptured: 'Int32' in MOHW.<br/>
		/// Flags: Blittable | LayoutImmutable in MOHW.<br/>
		/// </remarks>
		int EnemyTicketLossPerKillWhenCaptured
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MinFriendZoneValue: 'Int32' in MOHW.<br/>
		/// Flags: Blittable | LayoutImmutable in MOHW.<br/>
		/// </remarks>
		int MinFriendZoneValue
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaxFriendZoneValue: 'Int32' in MOHW.<br/>
		/// Flags: Blittable | LayoutImmutable in MOHW.<br/>
		/// </remarks>
		int MaxFriendZoneValue
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaxFriendZoneValueTime: 'Int32' in MOHW.<br/>
		/// Flags: Blittable | LayoutImmutable in MOHW.<br/>
		/// </remarks>
		int MaxFriendZoneValueTime
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FlagID: 'SCFlagID' in MOHW.<br/>
		/// Flags: none in MOHW.<br/>
		/// </remarks>
		SCFlagID FlagID
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MinTimeBetweenCaptureWarning: 'Float32' in MOHW.<br/>
		/// Flags: Blittable | LayoutImmutable in MOHW.<br/>
		/// </remarks>
		float MinTimeBetweenCaptureWarning
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FlagPoleTopBuffer: 'Float32' in MOHW.<br/>
		/// Flags: Blittable | LayoutImmutable in MOHW.<br/>
		/// </remarks>
		float FlagPoleTopBuffer
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FlagPoleBottomBuffer: 'Float32' in MOHW.<br/>
		/// Flags: Blittable | LayoutImmutable in MOHW.<br/>
		/// </remarks>
		float FlagPoleBottomBuffer
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FlagSpacing: 'Float32' in MOHW.<br/>
		/// Flags: Blittable | LayoutImmutable in MOHW.<br/>
		/// </remarks>
		float FlagSpacing
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Team1Text: 'CString' in MOHW.<br/>
		/// Flags: LayoutImmutable in MOHW.<br/>
		/// Default: "" in MOHW.<br/>
		/// </remarks>
		string Team1Text
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Team2Text: 'CString' in MOHW.<br/>
		/// Flags: LayoutImmutable in MOHW.<br/>
		/// Default: "" in MOHW.<br/>
		/// </remarks>
		string Team2Text
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Letter: 'CString' in MOHW.<br/>
		/// Flags: LayoutImmutable in MOHW.<br/>
		/// Default: "" in MOHW.<br/>
		/// </remarks>
		string Letter
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FlagIndex: 'Int32' in PVZGW1.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW1.<br/>
		/// Default: 0 in PVZGW1.<br/>
		/// </remarks>
		int FlagIndex
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EnabledByDefault: 'Boolean' in PVZGW1.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW1.<br/>
		/// Default: true in PVZGW1.<br/>
		/// </remarks>
		bool EnabledByDefault
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UseSpawners: 'Boolean' in PVZGW1.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW1.<br/>
		/// Default: true in PVZGW1.<br/>
		/// </remarks>
		bool UseSpawners
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Modify3DIconVerticalOffset: 'Float32' in Venice.<br/>
		/// Flags: Blittable | LayoutImmutable in Venice.<br/>
		/// Default: 0.0 in Venice.<br/>
		/// </remarks>
		float Modify3DIconVerticalOffset
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ChainlinkOrderIndex: 'Int32' in Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Warsaw.<br/>
		/// Default: 0 in Warsaw.<br/>
		/// </remarks>
		int ChainlinkOrderIndex
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
