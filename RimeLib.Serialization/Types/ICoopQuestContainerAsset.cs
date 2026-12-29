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
	/// CoopQuestContainerAsset, declared in Roboto.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Roboto.<br/>
	/// </remarks>
	public interface ICoopQuestContainerAsset :
		IDataContainerPolicyAsset
	{
		/// <remarks>
		/// CoopQuests: 'CoopQuestAsset[]' in Roboto.<br/>
		/// Flags: none in Roboto.<br/>
		/// </remarks>
		IList<ICoopQuestAsset?> CoopQuests
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
