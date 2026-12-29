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
	/// CurveSteeringSettings, declared in Incom, Walrus.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Incom, Walrus.<br/>
	/// </remarks>
	public interface ICurveSteeringSettings :
		ILocomotionStateSettings
	{
		/// <remarks>
		/// BaseSettingsData: 'BasicSteeringSettingsData' in Incom, Walrus.<br/>
		/// Flags: Blittable | Homogeneous in Incom, Walrus.<br/>
		/// Default: { ResponseTime: 0.25, MaximumAngleDeflection: 520.0, ErrorDistance: 0.1 } in Incom, Walrus.<br/>
		/// </remarks>
		IBasicSteeringSettingsData BaseSettingsData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SettingsData: 'CurveSteeringSettingsData' in Incom, Walrus.<br/>
		/// Flags: Blittable | Homogeneous in Incom, Walrus.<br/>
		/// Default: { foo: false } in Incom, Walrus.<br/>
		/// </remarks>
		ICurveSteeringSettingsData SettingsData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
