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
	/// ThrottleAutomationData, declared in Genesis, Jupiter.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Genesis, Jupiter.<br/>
	/// </remarks>
	public interface IThrottleAutomationData :
		IDataContainer
	{
		/// <remarks>
		/// ThrottleDeltaAttenuationRange: 'AttenuationRange' in Genesis, Jupiter.<br/>
		/// Flags: Blittable in Genesis, Jupiter.<br/>
		/// Default: { MaximumAttenuation: 0.0, MinimumAttenuation: 0.0 } in Genesis, Jupiter.<br/>
		/// </remarks>
		IAttenuationRange ThrottleDeltaAttenuationRange
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ThrottleInfluenceTime: 'Float32' in Genesis, Jupiter.<br/>
		/// Flags: Blittable | LayoutImmutable in Genesis, Jupiter.<br/>
		/// Default: 1.0 in Genesis, Jupiter.<br/>
		/// </remarks>
		float ThrottleInfluenceTime
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ThrottleDeltaThreshold: 'Float32' in Genesis, Jupiter.<br/>
		/// Flags: Blittable | LayoutImmutable in Genesis, Jupiter.<br/>
		/// Default: 0.5 in Genesis, Jupiter.<br/>
		/// </remarks>
		float ThrottleDeltaThreshold
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
