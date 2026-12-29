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
	/// AngleFromFollowObjectAimDirectionData, declared in Incom, Walrus.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Incom, Walrus.<br/>
	/// </remarks>
	public interface IAngleFromFollowObjectAimDirectionData :
		ICoverScoreDataWithScoreCurve
	{
		/// <remarks>
		/// MaxFollowObjectSpeed: 'Float32' in Incom, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom, Walrus.<br/>
		/// Default: 999.9 in Incom, Walrus.<br/>
		/// </remarks>
		float MaxFollowObjectSpeed
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ApplyOnlyIfAimDirectionStable: 'Boolean' in Incom, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom, Walrus.<br/>
		/// Default: false in Incom, Walrus.<br/>
		/// </remarks>
		bool ApplyOnlyIfAimDirectionStable
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
