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
	/// BWCSMAction_DamageCone, declared in Beyond, Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, Morrison.<br/>
	/// </remarks>
	public interface IBWCSMAction_DamageCone :
		IBWCSMAction
	{
		/// <summary>
		/// The type of BWCSMAction_DamageCone.DamageInfo, which differs between games.
		/// </summary>
		/// <remarks>
		/// IBeyondDamageData?: 'BeyondDamageData' from Beyond.<br/>
		/// IDylanDamageData?: 'DylanDamageData' from Morrison.<br/>
		/// </remarks>
		public union DamageInfoUnion(IBeyondDamageData?, IDylanDamageData?);

		/// <remarks>
		/// DamageInfo: 'BeyondDamageData' in Beyond, 'DylanDamageData' in Morrison.<br/>
		/// Flags: none in Beyond, Morrison.<br/>
		/// </remarks>
		DamageInfoUnion DamageInfo
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ConeHalfAngle: 'Float32' in Beyond, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Morrison.<br/>
		/// Default: 45.0 in Beyond, Morrison.<br/>
		/// </remarks>
		float ConeHalfAngle
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ConeRadius: 'Float32' in Beyond, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Morrison.<br/>
		/// Default: 2.0 in Beyond, Morrison.<br/>
		/// </remarks>
		float ConeRadius
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
