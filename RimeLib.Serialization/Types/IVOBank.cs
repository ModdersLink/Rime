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
	/// VOBank, declared in Incom.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Incom.<br/>
	/// </remarks>
	public interface IVOBank :
		IDataContainerPolicyAsset
	{
		/// <remarks>
		/// GameEventVOStructs: 'GameEventVOStruct[]' in Incom.<br/>
		/// Flags: none in Incom.<br/>
		/// </remarks>
		IList<IGameEventVOStruct> GameEventVOStructs
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
