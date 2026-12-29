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
	/// TimeOfDayQueryEntityData, declared in FC25, FC26, Jupiter, Pamplona, Tunguska.
	/// </summary>
	/// <remarks>
	/// Flags: Class in FC25, FC26, Jupiter, Pamplona, Tunguska.<br/>
	/// </remarks>
	public interface ITimeOfDayQueryEntityData :
		IEntityData
	{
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
		/// MinDelta: 'Float32' in Pamplona, Tunguska.<br/>
		/// Flags: Blittable | LayoutImmutable in Pamplona, Tunguska.<br/>
		/// Default: 0.0 in Pamplona, Tunguska.<br/>
		/// </remarks>
		float MinDelta
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EnabledOnLoad: 'Boolean' in Pamplona, Tunguska.<br/>
		/// Flags: Blittable | LayoutImmutable in Pamplona, Tunguska.<br/>
		/// Default: true in Pamplona, Tunguska.<br/>
		/// </remarks>
		bool EnabledOnLoad
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
