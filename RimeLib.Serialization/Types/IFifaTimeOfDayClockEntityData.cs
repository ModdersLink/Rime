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
	/// FifaTimeOfDayClockEntityData, declared in FC25, FC26.
	/// </summary>
	/// <remarks>
	/// Flags: Class in FC25, FC26.<br/>
	/// </remarks>
	public interface IFifaTimeOfDayClockEntityData :
		IEntityData
	{
		/// <remarks>
		/// TimeProgressionRate: 'FloatCurve' in FC25, FC26.<br/>
		/// Flags: none in FC25, FC26.<br/>
		/// </remarks>
		IFloatCurve? TimeProgressionRate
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
		/// FullDayDuration: 'Float32' in FC25, FC26.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Blittable in FC26.<br/>
		/// Default: 2880.0 in FC25, FC26.<br/>
		/// </remarks>
		float FullDayDuration
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DefaultTime: 'Float32' in FC25, FC26.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Blittable in FC26.<br/>
		/// Default: 0.0 in FC25, FC26.<br/>
		/// </remarks>
		float DefaultTime
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PausedOnLoad: 'Boolean' in FC25, FC26.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Blittable in FC26.<br/>
		/// Default: true in FC25, FC26.<br/>
		/// </remarks>
		bool PausedOnLoad
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
