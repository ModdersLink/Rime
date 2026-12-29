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
	/// FusionLayout, declared in Beyond, Talladega.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, Talladega.<br/>
	/// </remarks>
	public interface IFusionLayout :
		IDataContainerPolicyAsset
	{
		/// <remarks>
		/// AllowedTags: 'FusionTagHint[]' in Beyond, Talladega.<br/>
		/// Flags: none in Beyond, Talladega.<br/>
		/// </remarks>
		IList<IFusionTagHint?> AllowedTags
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RootSlot: 'FusionSlot' in Beyond, Talladega.<br/>
		/// Flags: none in Beyond, Talladega.<br/>
		/// </remarks>
		IFusionSlot? RootSlot
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SolveFunction: 'FusionSolveFunction' in Beyond, Talladega.<br/>
		/// Flags: none in Beyond, Talladega.<br/>
		/// </remarks>
		FusionSolveFunction SolveFunction
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// NameHash: 'UInt32' in Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Talladega.<br/>
		/// Default: 0 in Talladega.<br/>
		/// </remarks>
		uint NameHash
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
