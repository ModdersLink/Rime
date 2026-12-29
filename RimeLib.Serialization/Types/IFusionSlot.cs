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
	/// FusionSlot, declared in Beyond, Talladega.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, Talladega.<br/>
	/// </remarks>
	public interface IFusionSlot :
		IDataContainerPolicyAsset
	{
		/// <remarks>
		/// Parameters: 'FusionSlotParameter[]' in Beyond, Talladega.<br/>
		/// Flags: none in Beyond, Talladega.<br/>
		/// </remarks>
		IList<IFusionSlotParameter?> Parameters
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Children: 'FusionSlot[]' in Beyond, Talladega.<br/>
		/// Flags: none in Beyond, Talladega.<br/>
		/// </remarks>
		IList<IFusionSlot?> Children
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Role: 'FusionSlotRole' in Beyond, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Talladega.<br/>
		/// Default: 0 in Beyond, Talladega.<br/>
		/// </remarks>
		FusionSlotRole Role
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
