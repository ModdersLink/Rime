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
	/// TimeOfDayBlendEntityData, declared in FC25, FC26, Pamplona, Tunguska.
	/// </summary>
	/// <remarks>
	/// Flags: Class in FC25, FC26, Pamplona, Tunguska.<br/>
	/// </remarks>
	public interface ITimeOfDayBlendEntityData :
		IEntityData
	{
		/// <remarks>
		/// TimeOfDayIntervals: 'TimeOfDayInterval[]' in FC25, FC26, Pamplona, Tunguska.<br/>
		/// Flags: none in FC25, FC26, Pamplona, Tunguska.<br/>
		/// </remarks>
		IList<ITimeOfDayInterval?> TimeOfDayIntervals
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Time: 'Float32' in FC25, FC26, Pamplona, Tunguska.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Pamplona, Tunguska, Blittable in FC26.<br/>
		/// Default: 0.0 in FC25, FC26, Pamplona, Tunguska.<br/>
		/// </remarks>
		float Time
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
