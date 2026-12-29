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
	/// BWProjectileDetonationBehaviorData_Periodic, declared in Beyond, Contact, Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, Contact, Morrison.<br/>
	/// </remarks>
	public interface IBWProjectileDetonationBehaviorData_Periodic :
		IBWProjectileDetonationBehaviorDataBase
	{
		/// <summary>
		/// The type of BWProjectileDetonationBehaviorData_Periodic.Duration, which differs between games.
		/// </summary>
		/// <remarks>
		/// float: 'Float32' from Beyond, Contact.<br/>
		/// IFloatProvider?: 'FloatProvider' from Morrison.<br/>
		/// </remarks>
		public union DurationUnion(float, IFloatProvider?);

		/// <summary>
		/// The type of BWProjectileDetonationBehaviorData_Periodic.Period, which differs between games.
		/// </summary>
		/// <remarks>
		/// float: 'Float32' from Beyond, Contact.<br/>
		/// IFloatProvider?: 'FloatProvider' from Morrison.<br/>
		/// </remarks>
		public union PeriodUnion(float, IFloatProvider?);

		/// <remarks>
		/// Duration: 'Float32' in Beyond, Contact, 'FloatProvider' in Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Contact, none in Morrison.<br/>
		/// Default: 0.0 in Beyond, Contact.<br/>
		/// </remarks>
		DurationUnion Duration
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Period: 'Float32' in Beyond, Contact, 'FloatProvider' in Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Contact, none in Morrison.<br/>
		/// Default: 1.0 in Beyond, Contact.<br/>
		/// </remarks>
		PeriodUnion Period
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TimeToStart: 'Float32' in Beyond, Contact, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Contact, Morrison.<br/>
		/// Default: 0.0 in Beyond, Contact, Morrison.<br/>
		/// </remarks>
		float TimeToStart
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TriggerOnSpawn: 'Boolean' in Beyond, Contact, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Contact, Morrison.<br/>
		/// Default: false in Beyond, Contact, Morrison.<br/>
		/// </remarks>
		bool TriggerOnSpawn
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
