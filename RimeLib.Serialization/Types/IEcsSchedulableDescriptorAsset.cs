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
	/// EcsSchedulableDescriptorAsset, declared in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26.<br/>
	/// Default of SchedulableDescriptorAsset.FamilyHash: 193439312 in Dingo, FC26, Glacier.<br/>
	/// </remarks>
	public interface IEcsSchedulableDescriptorAsset :
		ISchedulableDescriptorAsset
	{
		/// <remarks>
		/// Access: 'EcsSchedulableAccess[]' in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// Flags: none in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// </remarks>
		IList<IEcsSchedulableAccess> Access
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
