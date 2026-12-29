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
	/// BT_SetTimer, declared in Contact, PVZGW2, PVZGW3.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Contact, PVZGW2, PVZGW3.<br/>
	/// </remarks>
	public interface IBT_SetTimer :
		IBTTaskFunc
	{
		/// <summary>
		/// The type of BT_SetTimer.Target, which differs between games.
		/// </summary>
		/// <remarks>
		/// TimerTarget: 'TimerTarget' from Contact.<br/>
		/// ConditionTarget: 'ConditionTarget' from PVZGW2, PVZGW3.<br/>
		/// </remarks>
		public union TargetUnion(TimerTarget, ConditionTarget);

		/// <remarks>
		/// TimerType: 'Int32' in Contact, PVZGW2, PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact, PVZGW2, PVZGW3.<br/>
		/// Default: 0 in Contact, -1 in PVZGW2, PVZGW3.<br/>
		/// </remarks>
		int TimerType
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Target: 'TimerTarget' in Contact, 'ConditionTarget' in PVZGW2, PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact, PVZGW2, PVZGW3.<br/>
		/// Default: 0 in Contact, PVZGW2, PVZGW3.<br/>
		/// </remarks>
		TargetUnion Target
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ClearTimer: 'Boolean' in PVZGW2, PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW2, PVZGW3.<br/>
		/// Default: false in PVZGW2, PVZGW3.<br/>
		/// </remarks>
		bool ClearTimer
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
