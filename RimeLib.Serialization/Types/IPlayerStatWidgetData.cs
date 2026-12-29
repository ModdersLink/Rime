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
	/// PlayerStatWidgetData, declared in FC25, FC26.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in FC25, FC26.<br/>
	/// </remarks>
	public interface IPlayerStatWidgetData
	{
		/// <remarks>
		/// PlayerStatInfoPanelData: 'PlayerStatInfoPanelData' in FC25, FC26.<br/>
		/// Flags: none in FC25, FC26.<br/>
		/// Default: { StatName: "", Title: "", CrestID: 0 } in FC25, FC26.<br/>
		/// </remarks>
		IPlayerStatInfoPanelData PlayerStatInfoPanelData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PlayerStatPlayerInfoData: 'PlayerStatPlayerInfoData[]' in FC25, FC26.<br/>
		/// Flags: none in FC25, FC26.<br/>
		/// </remarks>
		IList<IPlayerStatPlayerInfoData> PlayerStatPlayerInfoData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CommonWidgetData: 'CommonWidgetData' in FC25, FC26.<br/>
		/// Flags: Blittable in FC25, FC26.<br/>
		/// Default: { PlayerId: 0, ShotFromFoot: 0, ShotPosX: 0.0, ReplayType: 0, ShotPosZ: 0.0, IsEnabled: false } in FC25, FC26.<br/>
		/// </remarks>
		ICommonWidgetData CommonWidgetData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// StatType: 'PlayerStatType' in FC25, FC26.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Blittable in FC26.<br/>
		/// Default: -1 in FC25, FC26.<br/>
		/// </remarks>
		PlayerStatType StatType
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
