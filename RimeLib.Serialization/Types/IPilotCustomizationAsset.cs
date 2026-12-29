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
	/// PilotCustomizationAsset, declared in Incom.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Incom.<br/>
	/// </remarks>
	public interface IPilotCustomizationAsset :
		IDataContainerPolicyAsset
	{
		/// <remarks>
		/// AdditionalConfigs: 'BodyPartBaseConfig[]' in Incom.<br/>
		/// Flags: none in Incom.<br/>
		/// </remarks>
		IList<IBodyPartBaseConfig?> AdditionalConfigs
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DefaultConfigs: 'BodyPartBaseConfig[]' in Incom.<br/>
		/// Flags: none in Incom.<br/>
		/// </remarks>
		IList<IBodyPartBaseConfig?> DefaultConfigs
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
