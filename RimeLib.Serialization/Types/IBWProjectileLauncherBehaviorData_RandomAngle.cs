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
	/// BWProjectileLauncherBehaviorData_RandomAngle, declared in Beyond, Contact, Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, Contact, Morrison.<br/>
	/// </remarks>
	public interface IBWProjectileLauncherBehaviorData_RandomAngle :
		IBWProjectileLauncherBehaviorDataBase
	{
		/// <summary>
		/// The type of BWProjectileLauncherBehaviorData_RandomAngle.MaxConeAngle, which differs between games.
		/// </summary>
		/// <remarks>
		/// float: 'Float32' from Beyond, Contact.<br/>
		/// IFloatProvider?: 'FloatProvider' from Morrison.<br/>
		/// </remarks>
		public union MaxConeAngleUnion(float, IFloatProvider?);

		/// <summary>
		/// The type of BWProjectileLauncherBehaviorData_RandomAngle.MinConeAngle, which differs between games.
		/// </summary>
		/// <remarks>
		/// float: 'Float32' from Beyond, Contact.<br/>
		/// IFloatProvider?: 'FloatProvider' from Morrison.<br/>
		/// </remarks>
		public union MinConeAngleUnion(float, IFloatProvider?);

		/// <remarks>
		/// MaxConeAngle: 'Float32' in Beyond, Contact, 'FloatProvider' in Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Contact, none in Morrison.<br/>
		/// Default: 0.0 in Beyond, Contact.<br/>
		/// </remarks>
		MaxConeAngleUnion MaxConeAngle
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MinConeAngle: 'Float32' in Beyond, Contact, 'FloatProvider' in Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Contact, none in Morrison.<br/>
		/// Default: 0.0 in Beyond, Contact.<br/>
		/// </remarks>
		MinConeAngleUnion MinConeAngle
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
