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
	/// ListenTrigger_PenaltyOccurred, declared in Madden25, Madden26.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Madden25, Madden26.<br/>
	/// Default of ListenTrigger.ListenTriggerType: 90 in Madden25, 87 in Madden26.<br/>
	/// Default of ListenTrigger.PlayerOwner: 0 in Madden26.<br/>
	/// Default of ListenTrigger.PlayerSide: 3 in Madden26.<br/>
	/// Default of ListenTrigger.PlayerIndex: -1 in Madden26.<br/>
	/// </remarks>
	public interface IListenTrigger_PenaltyOccurred :
		IListenTrigger
	{
		/// <remarks>
		/// PenaltyTypes: 'PenaltyTypeEnum[]' in Madden25, Madden26.<br/>
		/// Flags: none in Madden25, Madden26.<br/>
		/// </remarks>
		IList<PenaltyTypeEnum> PenaltyTypes
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PerformedBy: 'TeamControlEnum' in Madden25.<br/>
		/// Flags: Blittable | LayoutImmutable in Madden25.<br/>
		/// Default: 0 in Madden25.<br/>
		/// </remarks>
		TeamControlEnum PerformedBy
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ByPlayer: 'PlayerIndexEnum' in Madden25.<br/>
		/// Flags: Blittable | LayoutImmutable in Madden25.<br/>
		/// Default: -1 in Madden25.<br/>
		/// </remarks>
		PlayerIndexEnum ByPlayer
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
