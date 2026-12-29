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
	/// ActionFunction_PlayVFX, declared in Beyond, Glacier.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, Glacier.<br/>
	/// </remarks>
	public interface IActionFunction_PlayVFX :
		IActionFunction
	{
		/// <remarks>
		/// PlayVFXData: 'PlayVFXData' in Beyond, Glacier.<br/>
		/// Flags: none in Beyond, Glacier.<br/>
		/// Default: { LocationA: null, VisualEffectData: null, EffectParameters: null, LocationB: null, TransformSpace: null, Location: null, LocationC: null, Scale: 1.0, StayAttached: true } in Beyond, { EffectParameters: null, VisualEffectData: null, TransformSpace: null, LocationA: null, LocationC: null, Location: null, LocationB: null, Scale: 1.0, StayAttached: true } in Glacier.<br/>
		/// </remarks>
		IPlayVFXData PlayVFXData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FadeOutTime: 'Float32' in Beyond, Glacier.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Blittable in Glacier.<br/>
		/// Default: 0.5 in Beyond, Glacier.<br/>
		/// </remarks>
		float FadeOutTime
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TerminateWithAction: 'Boolean' in Beyond, Glacier.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Blittable in Glacier.<br/>
		/// Default: true in Beyond, Glacier.<br/>
		/// </remarks>
		bool TerminateWithAction
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ClearVFXOnTerminate: 'Boolean' in Beyond, Glacier.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Blittable in Glacier.<br/>
		/// Default: false in Beyond, Glacier.<br/>
		/// </remarks>
		bool ClearVFXOnTerminate
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
