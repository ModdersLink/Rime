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
	/// ProjectedDistanceScoreData, declared in Casablanca, Incom, Walrus.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Casablanca, Incom, Walrus.<br/>
	/// </remarks>
	public interface IProjectedDistanceScoreData :
		ICoverScoreDataWithRefPos
	{
		/// <remarks>
		/// RefDirection: 'CoverScoreDirection' in Casablanca, Incom, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Incom, Walrus.<br/>
		/// Default: 0 in Casablanca, Incom, Walrus.<br/>
		/// </remarks>
		CoverScoreDirection RefDirection
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FlipRefDirection: 'Boolean' in Casablanca, Incom, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Incom, Walrus.<br/>
		/// Default: false in Casablanca, Incom, Walrus.<br/>
		/// </remarks>
		bool FlipRefDirection
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
