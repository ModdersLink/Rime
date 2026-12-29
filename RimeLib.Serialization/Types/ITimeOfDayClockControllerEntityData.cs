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
	/// TimeOfDayClockControllerEntityData, declared in FC25, FC26, Pamplona, Tunguska.
	/// </summary>
	/// <remarks>
	/// Flags: Class in FC25, FC26, Pamplona, Tunguska.<br/>
	/// </remarks>
	public interface ITimeOfDayClockControllerEntityData :
		IEntityData
	{
		/// <remarks>
		/// ControllerId: 'CString' in FC25, FC26, Pamplona, Tunguska.<br/>
		/// Flags: LayoutImmutable in FC25, Pamplona, Tunguska, none in FC26.<br/>
		/// Default: "UnnamedController" in Pamplona, Tunguska.<br/>
		/// </remarks>
		string ControllerId
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TimeToSet: 'Float32' in FC25, FC26, Pamplona, Tunguska.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Pamplona, Tunguska, Blittable in FC26.<br/>
		/// Default: 0.0 in FC26, Pamplona, Tunguska.<br/>
		/// </remarks>
		float TimeToSet
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ClockId: 'Int32' in FC25, FC26.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Blittable in FC26.<br/>
		/// Default: 0 in FC26.<br/>
		/// </remarks>
		int ClockId
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TimeScaleMultiplier: 'Float32' in Pamplona, Tunguska.<br/>
		/// Flags: Blittable | LayoutImmutable in Pamplona, Tunguska.<br/>
		/// Default: 1.0 in Pamplona, Tunguska.<br/>
		/// </remarks>
		float TimeScaleMultiplier
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
