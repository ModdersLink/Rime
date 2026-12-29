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
	/// FlairCustomizationAsset, declared in Incom.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Incom.<br/>
	/// </remarks>
	public interface IFlairCustomizationAsset :
		IDataContainerPolicyAsset
	{
		/// <remarks>
		/// DefaultConfigs: 'FlairSlot[]' in Incom.<br/>
		/// Flags: none in Incom.<br/>
		/// </remarks>
		IList<IFlairSlot?> DefaultConfigs
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AdditionalConfigs: 'FlairSlot[]' in Incom.<br/>
		/// Flags: none in Incom.<br/>
		/// </remarks>
		IList<IFlairSlot?> AdditionalConfigs
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
