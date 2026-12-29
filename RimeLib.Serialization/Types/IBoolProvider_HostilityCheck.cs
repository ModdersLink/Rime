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
	/// BoolProvider_HostilityCheck, declared in Beyond, FC25, FC26, Morrison, PVZGW3.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, FC25, FC26, Morrison, PVZGW3.<br/>
	/// </remarks>
	public interface IBoolProvider_HostilityCheck :
		IBoolProvider
	{
		/// <remarks>
		/// SourceEntityProvider: 'EntityProvider' in Beyond, FC25, FC26, Morrison, PVZGW3.<br/>
		/// Flags: none in Beyond, FC25, FC26, Morrison, PVZGW3.<br/>
		/// </remarks>
		IEntityProvider? SourceEntityProvider
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TargetEntityProvider: 'EntityProvider' in Beyond, FC25, FC26, Morrison, PVZGW3.<br/>
		/// Flags: none in Beyond, FC25, FC26, Morrison, PVZGW3.<br/>
		/// </remarks>
		IEntityProvider? TargetEntityProvider
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IncludedHostilityTypes: 'HostilityType[]' in Beyond, Morrison.<br/>
		/// Flags: none in Beyond, Morrison.<br/>
		/// </remarks>
		IList<HostilityType> IncludedHostilityTypes
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ReturnIfInvalid: 'Boolean' in Beyond, FC25, FC26, Morrison, PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, FC25, Morrison, PVZGW3, Blittable in FC26.<br/>
		/// Default: false in Beyond, FC26, Morrison, PVZGW3.<br/>
		/// </remarks>
		bool ReturnIfInvalid
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ReturnIfMissingHostility: 'Boolean' in Beyond, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Morrison.<br/>
		/// Default: false in Beyond, Morrison.<br/>
		/// </remarks>
		bool ReturnIfMissingHostility
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IncludeNonControllable: 'Boolean' in FC25, FC26, PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, PVZGW3, Blittable in FC26.<br/>
		/// Default: false in FC26, PVZGW3.<br/>
		/// </remarks>
		bool IncludeNonControllable
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IncludeFriendly: 'Boolean' in FC25, FC26, PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, PVZGW3, Blittable in FC26.<br/>
		/// Default: false in FC26, PVZGW3.<br/>
		/// </remarks>
		bool IncludeFriendly
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IncludeHostile: 'Boolean' in FC25, FC26, PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, PVZGW3, Blittable in FC26.<br/>
		/// Default: false in FC26, PVZGW3.<br/>
		/// </remarks>
		bool IncludeHostile
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IncludeNeutral: 'Boolean' in FC25, FC26, PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, PVZGW3, Blittable in FC26.<br/>
		/// Default: false in FC26, PVZGW3.<br/>
		/// </remarks>
		bool IncludeNeutral
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
