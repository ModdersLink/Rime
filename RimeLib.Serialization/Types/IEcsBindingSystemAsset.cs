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
	/// EcsBindingSystemAsset, declared in FC25, FC26, Glacier.
	/// </summary>
	/// <remarks>
	/// Flags: Class in FC25, FC26, Glacier.<br/>
	/// </remarks>
	public interface IEcsBindingSystemAsset :
		IEcsSystemAsset
	{
		/// <remarks>
		/// CommandBindingTriggerSchedulableDescriptor: 'SchedulableExecutionDescriptorAsset' in FC25, FC26, Glacier.<br/>
		/// Flags: none in FC25, FC26, Glacier.<br/>
		/// </remarks>
		ISchedulableExecutionDescriptorAsset? CommandBindingTriggerSchedulableDescriptor
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ProcessBindingsSchedulableDescriptor: 'SchedulableExecutionDescriptorAsset' in FC25, FC26, Glacier.<br/>
		/// Flags: none in FC25, FC26, Glacier.<br/>
		/// </remarks>
		ISchedulableExecutionDescriptorAsset? ProcessBindingsSchedulableDescriptor
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
