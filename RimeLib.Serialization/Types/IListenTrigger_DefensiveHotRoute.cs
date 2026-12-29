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
	/// ListenTrigger_DefensiveHotRoute, declared in Madden25, Madden26.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Madden25, Madden26.<br/>
	/// Default of ListenTrigger.ListenTriggerType: 27 in Madden25, 32 in Madden26.<br/>
	/// Default of ListenTrigger.PlayerOwner: 0 in Madden26.<br/>
	/// Default of ListenTrigger.PlayerSide: 1 in Madden26.<br/>
	/// Default of ListenTrigger.PlayerIndex: -1 in Madden26.<br/>
	/// </remarks>
	public interface IListenTrigger_DefensiveHotRoute :
		IListenTrigger
	{
		/// <remarks>
		/// Player: 'PlayerIndexEnum' in Madden25.<br/>
		/// Flags: Blittable | LayoutImmutable in Madden25.<br/>
		/// Default: -1 in Madden25.<br/>
		/// </remarks>
		PlayerIndexEnum Player
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HotRoute: 'DefHotRouteEnum' in Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in Madden25, Blittable in Madden26.<br/>
		/// Default: -1 in Madden25, Madden26.<br/>
		/// </remarks>
		DefHotRouteEnum HotRoute
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HotRoutePosition: 'DefHotRoutePositionEnum' in Madden26.<br/>
		/// Flags: Blittable in Madden26.<br/>
		/// Default: -1 in Madden26.<br/>
		/// </remarks>
		DefHotRoutePositionEnum HotRoutePosition
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// WasIndividualAdjustment: 'Boolean' in Madden26.<br/>
		/// Flags: Blittable in Madden26.<br/>
		/// Default: false in Madden26.<br/>
		/// </remarks>
		bool WasIndividualAdjustment
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// WasQuickAdjustment: 'Boolean' in Madden26.<br/>
		/// Flags: Blittable in Madden26.<br/>
		/// Default: false in Madden26.<br/>
		/// </remarks>
		bool WasQuickAdjustment
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
