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
	/// WrapperToStringDictionary, declared in Madden25, Madden26.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Madden25, Madden26.<br/>
	/// </remarks>
	public interface IWrapperToStringDictionary :
		IDataContainerPolicyAsset
	{
		/// <remarks>
		/// PrefabItems: 'WrapperTuple[]' in Madden25, Madden26.<br/>
		/// Flags: none in Madden25, Madden26.<br/>
		/// </remarks>
		IList<IWrapperTuple> PrefabItems
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
