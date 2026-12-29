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
	/// FireRateData_Auto, declared in Beyond.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond.<br/>
	/// Default of FireRateDataBase.UseRefireDelay: false in Beyond.<br/>
	/// </remarks>
	public interface IFireRateData_Auto :
		IFireRateDataBase
	{
		/// <remarks>
		/// FireDelay: 'StatFloat' in Beyond.<br/>
		/// Flags: none in Beyond.<br/>
		/// Default: { Provider: null, Formula: null, DefaultValue: 0.0 } in Beyond.<br/>
		/// </remarks>
		IStatFloat FireDelay
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// WeaponFiringOwnerTimeline: 'BWTimelineReference' in Beyond.<br/>
		/// Flags: none in Beyond.<br/>
		/// Default: { Timeline: null } in Beyond.<br/>
		/// </remarks>
		IBWTimelineReference WeaponFiringOwnerTimeline
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaxFireTime: 'Float32' in Beyond.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond.<br/>
		/// Default: 0.0 in Beyond.<br/>
		/// </remarks>
		float MaxFireTime
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UseMaxFireTime: 'Boolean' in Beyond.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond.<br/>
		/// Default: false in Beyond.<br/>
		/// </remarks>
		bool UseMaxFireTime
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
