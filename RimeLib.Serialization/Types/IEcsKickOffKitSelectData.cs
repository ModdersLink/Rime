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
	/// EcsKickOffKitSelectData, declared in FC26.
	/// </summary>
	/// <remarks>
	/// Flags: Class in FC26.<br/>
	/// </remarks>
	public interface IEcsKickOffKitSelectData :
		IEcsBaseData
	{
		/// <remarks>
		/// HomeKitCycleButtonData: 'EcsKitCycleButtonData' in FC26.<br/>
		/// Flags: none in FC26.<br/>
		/// Default: { KitCycleItems: null, SelectedKitCycleItemIndex: -1, IsReady: false } in FC26.<br/>
		/// </remarks>
		IEcsKitCycleButtonData HomeKitCycleButtonData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AwayKitCycleButtonData: 'EcsKitCycleButtonData' in FC26.<br/>
		/// Flags: none in FC26.<br/>
		/// Default: { KitCycleItems: null, SelectedKitCycleItemIndex: -1, IsReady: false } in FC26.<br/>
		/// </remarks>
		IEcsKitCycleButtonData AwayKitCycleButtonData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LocalPlayerID: 'LocalPlayerId' in FC26.<br/>
		/// Flags: Blittable in FC26.<br/>
		/// Default: 0 in FC26.<br/>
		/// </remarks>
		LocalPlayerId LocalPlayerID
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ActionBack: 'CommandBindingWrapper' in FC26.<br/>
		/// Flags: none in FC26.<br/>
		/// </remarks>
		ICommandBindingWrapper ActionBack
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ActionAdvance: 'CommandBindingWrapper' in FC26.<br/>
		/// Flags: none in FC26.<br/>
		/// </remarks>
		ICommandBindingWrapper ActionAdvance
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
