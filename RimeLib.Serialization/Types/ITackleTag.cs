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
	/// TackleTag, declared in FC25, FC26, Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: Class in FC25, FC26, Morrison.<br/>
	/// </remarks>
	public interface ITackleTag :
		IIKTag
	{
		/// <remarks>
		/// TacklePoints: 'TacklePoint[]' in FC25, FC26, Morrison.<br/>
		/// Flags: none in FC25, FC26, Morrison.<br/>
		/// </remarks>
		IList<ITacklePoint> TacklePoints
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FootPath: 'TackleFootPath' in FC25, FC26.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Blittable in FC26.<br/>
		/// Default: 0 in FC25, FC26.<br/>
		/// </remarks>
		TackleFootPath FootPath
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EaseIn: 'Float32' in FC25, FC26, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Morrison, Blittable in FC26.<br/>
		/// Default: 0.0 in FC25, FC26, Morrison.<br/>
		/// </remarks>
		float EaseIn
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EaseOut: 'Float32' in FC25, FC26, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Morrison, Blittable in FC26.<br/>
		/// Default: 0.0 in FC25, FC26, Morrison.<br/>
		/// </remarks>
		float EaseOut
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
