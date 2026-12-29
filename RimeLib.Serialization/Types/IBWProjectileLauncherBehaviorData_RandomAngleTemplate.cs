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
	/// BWProjectileLauncherBehaviorData_RandomAngleTemplate, declared in Beyond, Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, Morrison.<br/>
	/// </remarks>
	public interface IBWProjectileLauncherBehaviorData_RandomAngleTemplate :
		IBWProjectileLauncherBehaviorDataBaseTemplate
	{
		/// <summary>
		/// The type of BWProjectileLauncherBehaviorData_RandomAngleTemplate.MaxConeAngle, which differs between games.
		/// </summary>
		/// <remarks>
		/// float: 'Float32' from Beyond.<br/>
		/// IFloatProvider?: 'FloatProvider' from Morrison.<br/>
		/// </remarks>
		public union MaxConeAngleUnion(float, IFloatProvider?);

		/// <summary>
		/// The type of BWProjectileLauncherBehaviorData_RandomAngleTemplate.MinConeAngle, which differs between games.
		/// </summary>
		/// <remarks>
		/// float: 'Float32' from Beyond.<br/>
		/// IFloatProvider?: 'FloatProvider' from Morrison.<br/>
		/// </remarks>
		public union MinConeAngleUnion(float, IFloatProvider?);

		/// <remarks>
		/// MaxConeAngle: 'Float32' in Beyond, 'FloatProvider' in Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, none in Morrison.<br/>
		/// Default: 0.0 in Beyond.<br/>
		/// </remarks>
		MaxConeAngleUnion MaxConeAngle
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MinConeAngle: 'Float32' in Beyond, 'FloatProvider' in Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, none in Morrison.<br/>
		/// Default: 0.0 in Beyond.<br/>
		/// </remarks>
		MinConeAngleUnion MinConeAngle
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HasMinConeAngle: 'Boolean' in Beyond, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Morrison.<br/>
		/// Default: false in Beyond, Morrison.<br/>
		/// </remarks>
		bool HasMinConeAngle
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HasMaxConeAngle: 'Boolean' in Beyond, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Morrison.<br/>
		/// Default: false in Beyond, Morrison.<br/>
		/// </remarks>
		bool HasMaxConeAngle
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
