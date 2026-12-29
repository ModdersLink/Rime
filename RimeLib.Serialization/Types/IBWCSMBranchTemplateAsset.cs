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
	/// BWCSMBranchTemplateAsset, declared in Contact, DAI.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Contact, DAI.<br/>
	/// </remarks>
	public interface IBWCSMBranchTemplateAsset :
		ITimelineEventContainerAsset,
		IDataContainerPolicyAsset
	{
		/// <remarks>
		/// Branches: 'BWCSMBranch[]' in Contact, DAI.<br/>
		/// Flags: none in Contact, DAI.<br/>
		/// </remarks>
		IList<IBWCSMBranch?> Branches
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
