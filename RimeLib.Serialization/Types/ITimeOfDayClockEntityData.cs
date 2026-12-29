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
	/// TimeOfDayClockEntityData, declared in FC25, FC26, Pamplona, Tunguska.
	/// </summary>
	/// <remarks>
	/// Flags: Class in FC25, FC26, Pamplona, Tunguska.<br/>
	/// </remarks>
	public interface ITimeOfDayClockEntityData :
		IEntityData
	{
		/// <summary>
		/// The type of TimeOfDayClockEntityData.TimeProgressionRate, which differs between games.
		/// </summary>
		/// <remarks>
		/// IFloatCurve?: 'FloatCurve' from FC25, FC26.<br/>
		/// IAudioCurve: 'AudioCurve' from Pamplona, Tunguska.<br/>
		/// </remarks>
		public union TimeProgressionRateUnion(IFloatCurve?, IAudioCurve);

		/// <remarks>
		/// TimeProgressionRate: 'FloatCurve' in FC25, FC26, 'AudioCurve' in Pamplona, Tunguska.<br/>
		/// Flags: none in FC25, FC26, Pamplona, Tunguska.<br/>
		/// Default: { Points: null, CurveType: 0 } in Pamplona, Tunguska.<br/>
		/// </remarks>
		TimeProgressionRateUnion TimeProgressionRate
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ClockId: 'Int32' in FC25, FC26.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Blittable in FC26.<br/>
		/// Default: 0 in FC25, FC26.<br/>
		/// </remarks>
		int ClockId
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FullDayDuration: 'Float32' in FC25, FC26, Pamplona, Tunguska.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Pamplona, Tunguska, Blittable in FC26.<br/>
		/// Default: 2880.0 in FC25, FC26, Pamplona, Tunguska.<br/>
		/// </remarks>
		float FullDayDuration
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DefaultTime: 'Float32' in FC25, FC26, Pamplona, Tunguska.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Pamplona, Tunguska, Blittable in FC26.<br/>
		/// Default: 0.0 in FC25, FC26, Pamplona, Tunguska.<br/>
		/// </remarks>
		float DefaultTime
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PausedOnLoad: 'Boolean' in FC25, FC26, Pamplona, Tunguska.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Pamplona, Tunguska, Blittable in FC26.<br/>
		/// Default: true in FC25, FC26, Pamplona, Tunguska.<br/>
		/// </remarks>
		bool PausedOnLoad
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
