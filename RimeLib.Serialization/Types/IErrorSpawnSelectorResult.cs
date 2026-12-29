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
	/// ErrorSpawnSelectorResult, declared in Glacier.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Glacier.<br/>
	/// </remarks>
	public interface IErrorSpawnSelectorResult :
		IScriptableSpawnSelectorResult
	{
		/// <remarks>
		/// errorReason: 'BFSpawnPlayerResponse' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: 10 in Glacier.<br/>
		/// </remarks>
		BFSpawnPlayerResponse errorReason
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
