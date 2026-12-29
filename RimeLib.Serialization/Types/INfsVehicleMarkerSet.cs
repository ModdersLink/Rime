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
	/// NfsVehicleMarkerSet, declared in NFS12.
	/// </summary>
	/// <remarks>
	/// Flags: Class in NFS12.<br/>
	/// </remarks>
	public interface INfsVehicleMarkerSet :
		IAsset
	{
		/// <remarks>
		/// ParentMarkerSets: 'NfsVehicleMarkerSet[]' in NFS12.<br/>
		/// Flags: none in NFS12.<br/>
		/// </remarks>
		IList<INfsVehicleMarkerSet?> ParentMarkerSets
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Markers: 'NfsVehicleMarker[]' in NFS12.<br/>
		/// Flags: none in NFS12.<br/>
		/// </remarks>
		IList<INfsVehicleMarker> Markers
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FXs: 'NfsPartFx[]' in NFS12.<br/>
		/// Flags: none in NFS12.<br/>
		/// </remarks>
		IList<INfsPartFx> FXs
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Animations: 'NfsPartAnimation[]' in NFS12.<br/>
		/// Flags: none in NFS12.<br/>
		/// </remarks>
		IList<INfsPartAnimation> Animations
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Lights: 'NfsPartLight[]' in NFS12.<br/>
		/// Flags: none in NFS12.<br/>
		/// </remarks>
		IList<INfsPartLight> Lights
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LensFlares: 'NfsPartLensFlare[]' in NFS12.<br/>
		/// Flags: none in NFS12.<br/>
		/// </remarks>
		IList<INfsPartLensFlare> LensFlares
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Physics: 'NfsPartPhysics[]' in NFS12.<br/>
		/// Flags: none in NFS12.<br/>
		/// </remarks>
		IList<INfsPartPhysics> Physics
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Damage: 'NfsPartDamage' in NFS12.<br/>
		/// Flags: none in NFS12.<br/>
		/// Default: { DamageTuning: null, DamageMultiplier: 1.0, SmackableMultiplier: 1.0, BulletMultiplier: 1.0, ScratchMultiplier: 1.0, MiddleHealthState: 75.0, TumbleMultiplier: 1.0, TumbleForcedDamage: 30.0, TotalForcedDamage: 80.0, TotalFrontForcedDamage: 50.0, ImpactDelay: 0.2, DisableBlending: false, Enabled: false } in NFS12.<br/>
		/// </remarks>
		INfsPartDamage Damage
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
