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
	/// OpponentRangeTag, declared in FC25, FC26, Madden25.
	/// </summary>
	/// <remarks>
	/// Flags: Class in FC25, FC26, Madden25.<br/>
	/// </remarks>
	public interface IOpponentRangeTag :
		IPieRangeTag
	{
		/// <remarks>
		/// DistanceMin: 'Float32' in FC25, FC26, Madden25.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Madden25, Blittable in FC26.<br/>
		/// Default: 0.0 in FC25, FC26, Madden25.<br/>
		/// </remarks>
		float DistanceMin
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DistanceMax: 'Float32' in FC25, FC26, Madden25.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Madden25, Blittable in FC26.<br/>
		/// Default: 10.0 in FC25, FC26, Madden25.<br/>
		/// </remarks>
		float DistanceMax
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
