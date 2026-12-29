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
	/// SpeedAutomationData, declared in Genesis, Jupiter.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Genesis, Jupiter.<br/>
	/// </remarks>
	public interface ISpeedAutomationData :
		IDataContainer
	{
		/// <remarks>
		/// SpeedAttenuationRange: 'AttenuationRange' in Genesis, Jupiter.<br/>
		/// Flags: Blittable in Genesis, Jupiter.<br/>
		/// Default: { MaximumAttenuation: 0.0, MinimumAttenuation: 0.0 } in Genesis, Jupiter.<br/>
		/// </remarks>
		IAttenuationRange SpeedAttenuationRange
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SpeedCeiling: 'Float32' in Genesis, Jupiter.<br/>
		/// Flags: Blittable | LayoutImmutable in Genesis, Jupiter.<br/>
		/// Default: 160.0 in Genesis, Jupiter.<br/>
		/// </remarks>
		float SpeedCeiling
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SpeedFloor: 'Float32' in Genesis, Jupiter.<br/>
		/// Flags: Blittable | LayoutImmutable in Genesis, Jupiter.<br/>
		/// Default: 0.0 in Genesis, Jupiter.<br/>
		/// </remarks>
		float SpeedFloor
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
