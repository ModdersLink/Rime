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
	/// StringAndIconPairAsset, declared in Genesis.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Genesis.<br/>
	/// </remarks>
	public interface IStringAndIconPairAsset :
		IDataContainerPolicyAsset
	{
		/// <remarks>
		/// Pairs: 'StringAndIconPair[]' in Genesis.<br/>
		/// Flags: none in Genesis.<br/>
		/// </remarks>
		IList<IStringAndIconPair> Pairs
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
