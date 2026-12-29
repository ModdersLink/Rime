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
	/// RechargeAbilitiesAffectorData, declared in Walrus.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Walrus.<br/>
	/// </remarks>
	public interface IRechargeAbilitiesAffectorData
	{
		/// <remarks>
		/// ExcludeDescriptorIds: 'UInt32[]' in Walrus.<br/>
		/// Flags: none in Walrus.<br/>
		/// </remarks>
		IList<uint> ExcludeDescriptorIds
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DescriptorToRechargeId: 'UInt32' in Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Walrus.<br/>
		/// Default: 0 in Walrus.<br/>
		/// </remarks>
		uint DescriptorToRechargeId
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
