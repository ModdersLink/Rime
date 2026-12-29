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
	/// TimerFloatProvider, declared in Contact, PVZGW2, PVZGW3.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Contact, PVZGW2, PVZGW3.<br/>
	/// </remarks>
	public interface ITimerFloatProvider :
		IFloatProvider,
		IPVZBTreeFloatProvider
	{
		/// <summary>
		/// The type of TimerFloatProvider.Target, which differs between games.
		/// </summary>
		/// <remarks>
		/// IEntityProvider?: 'EntityProvider' from Contact, PVZGW2.<br/>
		/// ConditionTarget: 'ConditionTarget' from PVZGW3.<br/>
		/// </remarks>
		public union TargetUnion(IEntityProvider?, ConditionTarget);

		/// <remarks>
		/// TimerType: 'Int32' in Contact, PVZGW2, PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact, PVZGW2, PVZGW3.<br/>
		/// Default: -1 in Contact, PVZGW2, PVZGW3.<br/>
		/// </remarks>
		int TimerType
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Target: 'EntityProvider' in Contact, PVZGW2, 'ConditionTarget' in PVZGW3.<br/>
		/// Flags: none in Contact, PVZGW2, Blittable | LayoutImmutable in PVZGW3.<br/>
		/// Default: 0 in PVZGW3.<br/>
		/// </remarks>
		TargetUnion Target
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
