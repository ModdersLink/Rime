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
	/// TimeOfDayInterval, declared in FC25, FC26, Pamplona, Tunguska.
	/// </summary>
	/// <remarks>
	/// Flags: Class in FC25, FC26, Pamplona, Tunguska.<br/>
	/// </remarks>
	public interface ITimeOfDayInterval :
		IDataContainer
	{
		/// <remarks>
		/// Name: 'CString' in FC25, FC26, Pamplona, Tunguska.<br/>
		/// Flags: LayoutImmutable in FC25, Pamplona, Tunguska, none in FC26.<br/>
		/// Default: "" in FC25, FC26, Pamplona, Tunguska.<br/>
		/// </remarks>
		string Name
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ActivateTime: 'Float32' in FC25, FC26, Pamplona, Tunguska.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Pamplona, Tunguska, Blittable in FC26.<br/>
		/// Default: 0.0 in FC25, FC26, Pamplona, Tunguska.<br/>
		/// </remarks>
		float ActivateTime
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BlendTime: 'Float32' in FC25, FC26, Pamplona, Tunguska.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Pamplona, Tunguska, Blittable in FC26.<br/>
		/// Default: 0.0 in FC25, FC26, Pamplona, Tunguska.<br/>
		/// </remarks>
		float BlendTime
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FadeOutMode: 'TimeOfDayIntervalBlendType' in FC25, FC26, Pamplona, Tunguska.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Pamplona, Tunguska, Blittable in FC26.<br/>
		/// Default: 1 in FC25, FC26, Pamplona, Tunguska.<br/>
		/// </remarks>
		TimeOfDayIntervalBlendType FadeOutMode
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
