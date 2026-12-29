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
	/// ListenTrigger_CoverageIndividualMatchup, declared in Madden26.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Madden26.<br/>
	/// Default of ListenTrigger.ListenTriggerType: 23 in Madden26.<br/>
	/// </remarks>
	public interface IListenTrigger_CoverageIndividualMatchup :
		IListenTrigger
	{
		/// <remarks>
		/// ReceiverIndex: 'ReceiverIndexEnum' in Madden26.<br/>
		/// Flags: Blittable in Madden26.<br/>
		/// Default: -1 in Madden26.<br/>
		/// </remarks>
		ReceiverIndexEnum ReceiverIndex
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MatchupAdjustment: 'CoverageIndividualMatchupEnum' in Madden26.<br/>
		/// Flags: Blittable in Madden26.<br/>
		/// Default: -1 in Madden26.<br/>
		/// </remarks>
		CoverageIndividualMatchupEnum MatchupAdjustment
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
