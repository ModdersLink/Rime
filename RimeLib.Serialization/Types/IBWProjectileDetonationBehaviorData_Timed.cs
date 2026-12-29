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
	/// BWProjectileDetonationBehaviorData_Timed, declared in Beyond, Contact, Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, Contact, Morrison.<br/>
	/// </remarks>
	public interface IBWProjectileDetonationBehaviorData_Timed :
		IBWProjectileDetonationBehaviorDataBase
	{
		/// <summary>
		/// The type of BWProjectileDetonationBehaviorData_Timed.FuseTime, which differs between games.
		/// </summary>
		/// <remarks>
		/// float: 'Float32' from Beyond, Contact.<br/>
		/// IFloatProvider?: 'FloatProvider' from Morrison.<br/>
		/// </remarks>
		public union FuseTimeUnion(float, IFloatProvider?);

		/// <remarks>
		/// FuseTime: 'Float32' in Beyond, Contact, 'FloatProvider' in Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Contact, none in Morrison.<br/>
		/// Default: 1.0 in Beyond, Contact.<br/>
		/// </remarks>
		FuseTimeUnion FuseTime
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
