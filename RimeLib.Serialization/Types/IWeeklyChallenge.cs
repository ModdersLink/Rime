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
	/// WeeklyChallenge, declared in Genesis.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Genesis.<br/>
	/// </remarks>
	public interface IWeeklyChallenge :
		IDataContainerPolicyAsset
	{
		/// <remarks>
		/// challengeData: 'Challenge' in Genesis.<br/>
		/// Flags: none in Genesis.<br/>
		/// Default: { challengeType: 0, eventId: null, carId: null, countOne: 0, countTwo: 0, awardsForCompletion: null, challengeTypeOverride: 0 } in Genesis.<br/>
		/// </remarks>
		IChallenge challengeData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
