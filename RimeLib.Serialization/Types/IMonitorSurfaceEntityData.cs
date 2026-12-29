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
	/// MonitorSurfaceEntityData, declared in Beyond, Contact, Glacier, Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, Contact, Glacier, Morrison.<br/>
	/// </remarks>
	public interface IMonitorSurfaceEntityData :
		IEntityData
	{
		/// <remarks>
		/// MonitorTransform: 'LinearTransform' in Beyond, Contact, Glacier, Morrison.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Beyond, Contact, Morrison, Blittable in Glacier.<br/>
		/// Default: { right: { x: 1.0, y: 0.0, z: 0.0 }, up: { x: 0.0, y: 1.0, z: 0.0 }, forward: { x: 0.0, y: 0.0, z: 1.0 }, trans: { x: 0.0, y: 0.0, z: 0.0 } } in Beyond, Contact, Morrison, { Right: { X: 1.0, Y: 0.0, Z: 0.0 }, Up: { X: 0.0, Y: 1.0, Z: 0.0 }, Forward: { X: 0.0, Y: 0.0, Z: 1.0 }, Trans: { X: 0.0, Y: 0.0, Z: 0.0 } } in Glacier.<br/>
		/// </remarks>
		ILinearTransform MonitorTransform
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RetryTimeout: 'Float32' in Beyond, Glacier, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Morrison, Blittable in Glacier.<br/>
		/// Default: 20.0 in Beyond, Glacier, Morrison.<br/>
		/// </remarks>
		float RetryTimeout
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UpdateInterval: 'UInt32' in Beyond, Contact, Glacier, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Contact, Morrison, Blittable in Glacier.<br/>
		/// Default: 15 in Beyond, Contact, Glacier, Morrison.<br/>
		/// </remarks>
		uint UpdateInterval
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Realm: 'Realm' in Beyond, Glacier, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Morrison, Blittable in Glacier.<br/>
		/// Default: 2 in Beyond, Glacier, Morrison.<br/>
		/// </remarks>
		Realm Realm
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RayCastVerticalOffsetEnd: 'Float32' in Beyond, Contact, Glacier, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Contact, Morrison, Blittable in Glacier.<br/>
		/// Default: -4.0 in Beyond, Contact, Glacier, Morrison.<br/>
		/// </remarks>
		float RayCastVerticalOffsetEnd
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TranslationToleranceThreshold: 'Float32' in Beyond, Contact, Glacier, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Contact, Morrison, Blittable in Glacier.<br/>
		/// Default: 0.01 in Beyond, Contact, Glacier, Morrison.<br/>
		/// </remarks>
		float TranslationToleranceThreshold
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RayCastVerticalOffsetBegin: 'Float32' in Beyond, Contact, Glacier, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Contact, Morrison, Blittable in Glacier.<br/>
		/// Default: 2.0 in Beyond, Contact, Glacier, Morrison.<br/>
		/// </remarks>
		float RayCastVerticalOffsetBegin
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AdditionalVerticaloffset: 'Float32' in Beyond, Contact, Glacier, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Contact, Morrison, Blittable in Glacier.<br/>
		/// Default: 0.0 in Beyond, Contact, Glacier, Morrison.<br/>
		/// </remarks>
		float AdditionalVerticaloffset
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EndMonitoringOnBestLODReached: 'Boolean' in Beyond, Contact, Glacier, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Contact, Morrison, Blittable in Glacier.<br/>
		/// Default: true in Beyond, Contact, Glacier, Morrison.<br/>
		/// </remarks>
		bool EndMonitoringOnBestLODReached
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IgnoreSimpleShapes: 'Boolean' in Beyond, Contact, Glacier, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Contact, Morrison, Blittable in Glacier.<br/>
		/// Default: true in Beyond, Contact, Glacier, Morrison.<br/>
		/// </remarks>
		bool IgnoreSimpleShapes
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IgnoreCharacters: 'Boolean' in Beyond, Contact, Glacier, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Contact, Morrison, Blittable in Glacier.<br/>
		/// Default: true in Beyond, Contact, Glacier, Morrison.<br/>
		/// </remarks>
		bool IgnoreCharacters
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AutoStartMonitoring: 'Boolean' in Beyond, Contact, Glacier, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Contact, Morrison, Blittable in Glacier.<br/>
		/// Default: false in Beyond, Contact, Glacier, Morrison.<br/>
		/// </remarks>
		bool AutoStartMonitoring
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IgnoreWater: 'Boolean' in Beyond, Contact, Glacier, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Contact, Morrison, Blittable in Glacier.<br/>
		/// Default: true in Beyond, Contact, Glacier, Morrison.<br/>
		/// </remarks>
		bool IgnoreWater
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UseOriginToTestTerrainReadiness: 'Boolean' in Beyond, Glacier, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Morrison, Blittable in Glacier.<br/>
		/// Default: false in Beyond, Glacier, Morrison.<br/>
		/// </remarks>
		bool UseOriginToTestTerrainReadiness
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IsTransition: 'Boolean' in Beyond, Glacier, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Morrison, Blittable in Glacier.<br/>
		/// Default: false in Beyond, Glacier, Morrison.<br/>
		/// </remarks>
		bool IsTransition
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Align: 'Boolean' in Beyond, Contact, Glacier, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Contact, Morrison, Blittable in Glacier.<br/>
		/// Default: false in Beyond, Contact, Glacier, Morrison.<br/>
		/// </remarks>
		bool Align
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Enabled: 'Boolean' in Beyond, Contact, Glacier, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Contact, Morrison, Blittable in Glacier.<br/>
		/// Default: true in Beyond, Contact, Glacier, Morrison.<br/>
		/// </remarks>
		bool Enabled
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IgnoreRagdolls: 'Boolean' in Beyond, Contact, Glacier, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Contact, Morrison, Blittable in Glacier.<br/>
		/// Default: true in Beyond, Contact, Glacier, Morrison.<br/>
		/// </remarks>
		bool IgnoreRagdolls
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ForceTerrainLODCheckMaxDistance: 'Float32' in Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Morrison.<br/>
		/// Default: 5.0 in Morrison.<br/>
		/// </remarks>
		float ForceTerrainLODCheckMaxDistance
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ForceTerrainLODCheckTimeout: 'Float32' in Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Morrison.<br/>
		/// Default: 5.0 in Morrison.<br/>
		/// </remarks>
		float ForceTerrainLODCheckTimeout
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ForceTerrainLODCheck: 'Boolean' in Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Morrison.<br/>
		/// Default: true in Morrison.<br/>
		/// </remarks>
		bool ForceTerrainLODCheck
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
