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
	/// BFUIHudShakeSettings, declared in Casablanca, Glacier, Kingston.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Casablanca, Glacier, Kingston.<br/>
	/// </remarks>
	public interface IBFUIHudShakeSettings
	{
		/// <remarks>
		/// CameraShakeSettings: 'BFUICameraShakeSettings' in Casablanca, Glacier, Kingston.<br/>
		/// Flags: none in Casablanca, Glacier, Kingston.<br/>
		/// Default: { XAngleThreshold: 0.0, XAngleMax: 10.0, XAngleCurve: null, YAngleThreshold: 0.0, YAngleMax: 10.0, YAngleCurve: null, XScale: 100.0, YScale: 100.0 } in Casablanca, { XAngleCurve: null, YAngleCurve: null, XScale: 100.0, XAngleThreshold: 0.0, YAngleMax: 10.0, YScale: 100.0, XAngleMax: 10.0, YAngleThreshold: 0.0 } in Glacier, { YAngleCurve: null, XAngleCurve: null, XScale: 100.0, XAngleThreshold: 0.0, YAngleThreshold: 0.0, YScale: 100.0, XAngleMax: 10.0, YAngleMax: 10.0 } in Kingston.<br/>
		/// </remarks>
		IBFUICameraShakeSettings CameraShakeSettings
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ViewSwaySettings: 'BFUIViewSwaySettings' in Casablanca, Glacier, Kingston.<br/>
		/// Flags: none in Casablanca, Glacier, Kingston.<br/>
		/// Default: { XSwayThreshold: 0.0, XSwayMax: 1.0, XSwayCurve: null, YSwayThreshold: 0.0, YSwayMax: 1.0, YSwayCurve: null, FilterSize: 1, XScale: 10.0, YScale: 10.0 } in Casablanca, { YSwayCurve: null, XSwayCurve: null, FilterSize: 1, XSwayThreshold: 0.0, XSwayMax: 1.0, YSwayThreshold: 0.0, YScale: 10.0, XScale: 10.0, YSwayMax: 1.0 } in Glacier, { XSwayCurve: null, YSwayCurve: null, XScale: 10.0, YSwayThreshold: 0.0, XSwayThreshold: 0.0, FilterSize: 1, YSwayMax: 1.0, YScale: 10.0, XSwayMax: 1.0 } in Kingston.<br/>
		/// </remarks>
		IBFUIViewSwaySettings ViewSwaySettings
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AimTrackingSettings: 'BFUIAimTrackingSettings' in Casablanca, Glacier, Kingston.<br/>
		/// Flags: none in Casablanca, Glacier, Kingston.<br/>
		/// Default: { DampeningFactorX: 0.3, DampeningFactorY: 0.7, YDisplacementFactor: 0.4, XAngleThreshold: 0.0, XAngleMax: 90.0, XAngleCurve: null, YAngleThreshold: 0.0, YAngleMax: 90.0, YAngleCurve: null, FilterSize: 3, XScale: 80.0, YScale: 50.0 } in Casablanca, { YAngleCurve: null, XAngleCurve: null, YScale: 50.0, FilterSize: 3, XScale: 80.0, DampeningFactorX: 0.3, DampeningFactorY: 0.7, YDisplacementFactor: 0.4, YAngleMax: 90.0, YAngleThreshold: 0.0, XAngleMax: 90.0, XAngleThreshold: 0.0 } in Glacier, { XAngleCurve: null, YAngleCurve: null, DampeningFactorX: 0.3, YAngleThreshold: 0.0, XScale: 80.0, XAngleThreshold: 0.0, DampeningFactorY: 0.7, FilterSize: 3, YScale: 50.0, YDisplacementFactor: 0.4, XAngleMax: 90.0, YAngleMax: 90.0 } in Kingston.<br/>
		/// </remarks>
		IBFUIAimTrackingSettings AimTrackingSettings
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Enabled: 'Boolean' in Casablanca, Glacier, Kingston.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Kingston, Blittable in Glacier.<br/>
		/// Default: true in Casablanca, Glacier, Kingston.<br/>
		/// </remarks>
		bool Enabled
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
