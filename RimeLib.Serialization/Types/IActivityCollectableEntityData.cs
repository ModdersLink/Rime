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
	/// ActivityCollectableEntityData, declared in Excalibur.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Excalibur.<br/>
	/// Default of CollectableEntityData.HideOnCollected: false in Excalibur.<br/>
	/// Default of CollectableEntityData.OnDiscoverStopUpdate: false in Excalibur.<br/>
	/// </remarks>
	public interface IActivityCollectableEntityData :
		ICollectableEntityData
	{
		/// <remarks>
		/// Rival: 'RivalDefinition' in Excalibur.<br/>
		/// Flags: none in Excalibur.<br/>
		/// </remarks>
		IRivalDefinition? Rival
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
