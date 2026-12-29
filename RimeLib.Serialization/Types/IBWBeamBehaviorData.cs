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
	/// BWBeamBehaviorData, declared in Beyond, Contact, Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, Contact, Morrison.<br/>
	/// </remarks>
	public interface IBWBeamBehaviorData :
		IDataContainer
	{
		/// <summary>
		/// The type of BWBeamBehaviorData.StraightBeamRange, which differs between games.
		/// </summary>
		/// <remarks>
		/// float: 'Float32' from Beyond, Contact.<br/>
		/// IFloatProvider?: 'FloatProvider' from Morrison.<br/>
		/// </remarks>
		public union StraightBeamRangeUnion(float, IFloatProvider?);

		/// <remarks>
		/// StraightBeamRange: 'Float32' in Beyond, Contact, 'FloatProvider' in Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Contact, none in Morrison.<br/>
		/// Default: 50.0 in Beyond, Contact.<br/>
		/// </remarks>
		StraightBeamRangeUnion StraightBeamRange
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaximumRayCasts: 'UInt8' in Beyond, Contact, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Contact, Morrison.<br/>
		/// Default: 8 in Beyond, Morrison, 100 in Contact.<br/>
		/// </remarks>
		byte MaximumRayCasts
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
