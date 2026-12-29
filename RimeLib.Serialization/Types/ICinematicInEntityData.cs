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
	/// CinematicInEntityData, declared in FC25, FC26, Havana.
	/// </summary>
	/// <remarks>
	/// Flags: Class in FC25, FC26, Havana.<br/>
	/// </remarks>
	public interface ICinematicInEntityData :
		ICinematicCommonEntityData
	{
		/// <remarks>
		/// InstanceName: 'CString' in FC25, FC26, Havana.<br/>
		/// Flags: LayoutImmutable in FC25, Havana, none in FC26.<br/>
		/// Default: "" in FC25, FC26, Havana.<br/>
		/// </remarks>
		string InstanceName
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SkipRequestTimerOverride: 'Float32' in FC25, FC26.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Blittable in FC26.<br/>
		/// Default: -1.0 in FC25, FC26.<br/>
		/// </remarks>
		float SkipRequestTimerOverride
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// InstantFadeIfCinematicNotLoaded: 'Boolean' in FC25, FC26, Havana.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Havana, Blittable in FC26.<br/>
		/// Default: true in FC25, FC26, Havana.<br/>
		/// </remarks>
		bool InstantFadeIfCinematicNotLoaded
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IsDeferredRenderModeOverride: 'Boolean' in FC25, FC26.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Blittable in FC26.<br/>
		/// Default: false in FC25, FC26.<br/>
		/// </remarks>
		bool IsDeferredRenderModeOverride
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
